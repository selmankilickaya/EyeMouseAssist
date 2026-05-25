import cv2
import mediapipe as mp
import numpy as np
import socket
import json
import math

def rotation_matrix_to_euler(R):
    sy = math.sqrt(R[0,0]**2 + R[1,0]**2)
    if sy > 1e-6:
        pitch = math.atan2(R[2,1], R[2,2])
        yaw   = math.atan2(-R[2,0], sy)
        roll  = math.atan2(R[1,0], R[0,0])
    else:
        pitch = math.atan2(-R[1,2], R[1,1])
        yaw   = math.atan2(-R[2,0], sy)
        roll  = 0

    pitch_deg = math.degrees(pitch)
    yaw_deg   = math.degrees(yaw)
    roll_deg  = math.degrees(roll)

    if pitch_deg > 90:
        pitch_deg = pitch_deg - 180
    elif pitch_deg < -90:
        pitch_deg = pitch_deg + 180

    return pitch_deg, yaw_deg, roll_deg

def get_head_pose(landmarks, w, h):
    model_points = np.array([
        [0.0,   0.0,   0.0],
        [0.0, -63.6, -12.5],
        [-43.3, 32.7, -26.0],
        [ 43.3, 32.7, -26.0],
        [-28.9,-28.9, -24.1],
        [ 28.9,-28.9, -24.1]
    ], dtype=np.float64)

    idx = [1, 152, 33, 263, 61, 291]
    image_points = np.array([
        [landmarks[i].x * w, landmarks[i].y * h] for i in idx
    ], dtype=np.float64)

    focal = float(w)
    cam   = np.array([[focal,0,w/2],[0,focal,h/2],[0,0,1]], dtype=np.float64)
    dist  = np.zeros((4,1))

    ok, rvec, tvec = cv2.solvePnP(
        model_points, image_points, cam, dist,
        flags=cv2.SOLVEPNP_ITERATIVE
    )
    if not ok:
        return 0.0, 0.0, 0.0

    R, _ = cv2.Rodrigues(rvec)
    return rotation_matrix_to_euler(R)

def compute_ear(landmarks, w, h):
    def pt(i):
        return landmarks[i].x * w, landmarks[i].y * h

    def dist(a, b):
        return math.sqrt((a[0]-b[0])**2 + (a[1]-b[1])**2)

    # Sol göz EAR
    left_a  = dist(pt(159), pt(145))
    left_b  = dist(pt(158), pt(153))
    left_c  = dist(pt(33),  pt(133))
    left_ear = (left_a + left_b) / (2.0 * left_c) if left_c > 0 else 0.3

    # Sağ göz EAR
    right_a  = dist(pt(386), pt(374))
    right_b  = dist(pt(385), pt(380))
    right_c  = dist(pt(362), pt(263))
    right_ear = (right_a + right_b) / (2.0 * right_c) if right_c > 0 else 0.3

    return round((left_ear + right_ear) / 2.0, 3)

def main():
    cap = cv2.VideoCapture(0)
    cap.set(cv2.CAP_PROP_FRAME_WIDTH, 640)
    cap.set(cv2.CAP_PROP_FRAME_HEIGHT, 480)
    cap.set(cv2.CAP_PROP_FPS, 30)

    sock = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
    sock.connect(("127.0.0.1", 5050))
    print("C# bridge baglantisi kuruldu.")

    face_mesh = mp.solutions.face_mesh.FaceMesh(
        max_num_faces=1,
        refine_landmarks=True,
        min_detection_confidence=0.5,
        min_tracking_confidence=0.5
    )

    while True:
        ret, frame = cap.read()
        if not ret:
            print("Kamera okunamadi.")
            break

        h, w = frame.shape[:2]
        rgb    = cv2.cvtColor(frame, cv2.COLOR_BGR2RGB)
        result = face_mesh.process(rgb)

        try:
            if result.multi_face_landmarks:
                lms = result.multi_face_landmarks[0].landmark
                pitch, yaw, roll = get_head_pose(lms, w, h)
                ear = compute_ear(lms, w, h)
                points = [{"x": lm.x * w, "y": lm.y * h} for lm in lms]

                for lm in lms:
                    cx, cy = int(lm.x * w), int(lm.y * h)
                    cv2.circle(frame, (cx, cy), 1, (0, 0, 255), -1)

                for idx in [468, 469, 470, 471, 472, 473, 474, 475, 476, 477]:
                    if idx < len(lms):
                        cx = int(lms[idx].x * w)
                        cy = int(lms[idx].y * h)
                        cv2.circle(frame, (cx, cy), 3, (255, 0, 0), -1)

                blink_text = "BLINK!" if ear < 0.21 else ""
                ear_color  = (0, 0, 255) if ear < 0.21 else (0, 255, 0)

                cv2.putText(frame, f"Pitch: {pitch:.1f}", (10, 30),
                            cv2.FONT_HERSHEY_SIMPLEX, 0.6, (0,255,0), 2)
                cv2.putText(frame, f"Yaw:   {yaw:.1f}",  (10, 55),
                            cv2.FONT_HERSHEY_SIMPLEX, 0.6, (0,255,0), 2)
                cv2.putText(frame, f"Roll:  {roll:.1f}", (10, 80),
                            cv2.FONT_HERSHEY_SIMPLEX, 0.6, (0,255,0), 2)
                cv2.putText(frame, f"EAR:   {ear:.3f}",  (10, 105),
                            cv2.FONT_HERSHEY_SIMPLEX, 0.6, ear_color, 2)
                if blink_text:
                    cv2.putText(frame, blink_text, (10, 135),
                                cv2.FONT_HERSHEY_SIMPLEX, 1.0, (0,0,255), 3)

                payload = json.dumps({
                    "face_detected": True,
                    "pitch": round(float(pitch), 2),
                    "yaw":   round(float(yaw),   2),
                    "roll":  round(float(roll),  2),
                    "ear":   ear,
                    "landmarks": points
                }) + "\n"

            else:
                cv2.putText(frame, "Yuz tespit edilemedi", (10, 30),
                            cv2.FONT_HERSHEY_SIMPLEX, 0.7, (0,0,255), 2)
                payload = json.dumps({
                    "face_detected": False,
                    "pitch": 0.0,
                    "yaw":   0.0,
                    "roll":  0.0,
                    "ear":   0.3,
                    "landmarks": []
                }) + "\n"

            sock.sendall(payload.encode("utf-8"))

        except Exception as e:
            print(f"Hata: {e}")
            break

        cv2.imshow("EyeMouseAssist - Kamera", frame)

        if cv2.waitKey(1) & 0xFF == ord("q"):
            break

    cap.release()
    face_mesh.close()
    sock.close()
    cv2.destroyAllWindows()
    print("Bridge kapatildi.")

if __name__ == "__main__":
    main()