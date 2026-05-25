import socket, time

sock = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
sock.connect(("127.0.0.1", 5050))
print("Baglandi.")

test = '{"face_detected":false,"pitch":0.0,"yaw":0.0,"roll":0.0,"landmarks":[]}\n'

for i in range(5):
    sock.sendall(test.encode("utf-8"))
    print(f"Gonderildi {i+1}")
    time.sleep(1)

sock.close()
print("Bitti.")