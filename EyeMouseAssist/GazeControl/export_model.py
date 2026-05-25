import urllib.request
import os
import mediapipe as mp

url = "https://storage.googleapis.com/mediapipe-models/face_landmarker/face_landmarker/float16/1/face_landmarker.task"

if not os.path.exists("face_landmarker.task"):
    print("Indiriliyor...")
    urllib.request.urlretrieve(url, "face_landmarker.task")
    print("Indirildi!")
else:
    print("Model zaten var.")

opts = mp.tasks.vision.FaceLandmarkerOptions(
    base_options=mp.tasks.BaseOptions(model_asset_path="face_landmarker.task"),
    running_mode=mp.tasks.vision.RunningMode.IMAGE,
    num_faces=1,
    output_facial_transformation_matrixes=True
)

with mp.tasks.vision.FaceLandmarker.create_from_options(opts) as lm:
    print("Basarili! 468 landmark hazir.")