# import os
# import json
# import time
# import traceback
# import redis
# from ultralytics import YOLO

# REDIS_HOST = os.getenv("REDIS_HOST", "redis")
# REDIS_PORT = int(os.getenv("REDIS_PORT", "6379"))
# r = redis.Redis(host=REDIS_HOST, port=REDIS_PORT, db=0, decode_responses=True)

# UPLOADS_DIR = "/app/uploads"
# OUTPUTS_DIR = "/app/outputs"
# MODEL_PATH = "/app/models/car_damage.pt"


# def process_message(msg):
#     try:
#         data = json.loads(msg)
#         guid = data.get("Guid") or data.get("guid")
#         input_path = data.get("InputPath") or data.get("inputPath")
#         output_dir = data.get("OutputDir") or data.get("outputDir")

#         if not guid or not input_path or not output_dir:
#             return

#         print(f"[worker] job {guid} -> {input_path} -> {output_dir}")

#         if not os.path.exists(input_path):
#             r.set(f"status:{guid}", "failed")
#             r.set(f"error:{guid}", f"Input image not found: {input_path}")
#             return

#         os.makedirs(output_dir, exist_ok=True)

#         if not os.path.exists(MODEL_PATH):
#             r.set(f"status:{guid}", "failed")
#             r.set(f"error:{guid}", f"Model not found: {MODEL_PATH}")
#             return

#         try:
#             model = YOLO(MODEL_PATH)
#         except Exception as e:
#             r.set(f"status:{guid}", "failed")
#             r.set(f"error:{guid}", f"Failed to load model: {e}")
#             return

#         try:
#             model.predict(
#                 source=input_path,
#                 conf=0.1,
#                 save=True,
#                 show=False,
#                 project=output_dir,
#                 name="detected",
#             )
#         except Exception as e:
#             r.set(f"status:{guid}", "failed")
#             r.set(f"error:{guid}", f"Error during prediction: {e}")
#             return

#         detected_dir = os.path.join(output_dir, "detected")
#         if not os.path.isdir(detected_dir):
#             r.set(f"status:{guid}", "failed")
#             r.set(f"error:{guid}", f"Detected directory not created: {detected_dir}")
#             return

#         found_file = None
#         for fname in os.listdir(detected_dir):
#             if fname.lower().endswith((".jpg", ".jpeg", ".png")):
#                 found_file = os.path.join(detected_dir, fname)
#                 break

#         if found_file:
#             dst = os.path.join(detected_dir, "input.jpg")
#             if found_file != dst:
#                 os.replace(found_file, dst)
#             r.set(f"status:{guid}", "completed")
#             r.set(f"download:{guid}", f"/downloads/{guid}/detected.jpg")
#             r.delete(f"error:{guid}")
#             print(f"[worker] completed {guid}")
#         else:
#             r.set(f"status:{guid}", "failed")
#             r.set(f"error:{guid}", f"No output image found in {detected_dir}")

#     except Exception as ex:
#         print("[worker] exception:", traceback.format_exc())
#         try:
#             if "guid" in locals() and guid:
#                 r.set(f"status:{guid}", "failed")
#                 r.set(f"error:{guid}", str(ex))
#         except:
#             pass


# def main():
#     print("[worker] started, waiting for jobs...")
#     while True:
#         try:
#             item = r.blpop(["image_queue"], timeout=0)
#             if item:
#                 _, msg = item
#                 process_message(msg)
#         except Exception as e:
#             print("[worker] redis error:", e)
#             time.sleep(5)


# if __name__ == "__main__":
#     main()

import os
import json
import time
import traceback
import redis
import cv2
from ultralytics import YOLO

# ------------------ Config ------------------
REDIS_HOST = os.getenv("REDIS_HOST", "scratchcatch.redis")  # Hostname سرویس Redis
REDIS_PORT = int(os.getenv("REDIS_PORT", "6379"))
UPLOADS_DIR = "/app/uploads"
OUTPUTS_DIR = "/app/outputs"
MODEL_PATH = "/app/models/car_damage.pt"

# Redis connection
r = redis.Redis(host=REDIS_HOST, port=REDIS_PORT, db=0, decode_responses=True)


# ------------------ Functions ------------------
def set_status(guid, status, error=None, download_path=None):
    """Update status in Redis"""
    r.set(f"status:{guid}", status)
    if error:
        r.set(f"error:{guid}", error)
    else:
        r.delete(f"error:{guid}")
    if download_path:
        r.set(f"download:{guid}", download_path)


def draw_boxes_only(result, save_path):
    """Draw only bounding boxes (no labels or scores) and save image"""
    img = result.orig_img.copy()
    for box in result.boxes.xyxy:  # Coordinates: [x1, y1, x2, y2]
        x1, y1, x2, y2 = map(int, box)
        cv2.rectangle(img, (x1, y1), (x2, y2), (0, 255, 0), 2)  # Green box
    cv2.imwrite(save_path, img)


def process_message(msg):
    try:
        data = json.loads(msg)
        guid = data.get("Guid") or data.get("guid")
        input_path = data.get("InputPath") or data.get("inputPath")
        output_dir = data.get("OutputDir") or data.get("outputDir")

        if not guid or not input_path or not output_dir:
            return

        print(f"[worker] job {guid} -> {input_path} -> {output_dir}")

        # Check input exists
        if not os.path.exists(input_path):
            set_status(guid, "failed", f"Input image not found: {input_path}")
            return

        os.makedirs(output_dir, exist_ok=True)

        # Check model exists
        if not os.path.exists(MODEL_PATH):
            set_status(guid, "failed", f"Model not found: {MODEL_PATH}")
            return

        # Load model
        try:
            model = YOLO(MODEL_PATH)
        except Exception as e:
            set_status(guid, "failed", f"Failed to load model: {e}")
            return

        # Predict
        try:
            results = model.predict(
                source=input_path,
                conf=0.1,
                save=False,  # We handle saving manually
                show=False,
                verbose=False,
            )
        except Exception as e:
            set_status(guid, "failed", f"Error during prediction: {e}")
            return

        detected_path = os.path.join(output_dir, "detected.jpg")

        if results and results[0].boxes.xyxy.shape[0] > 0:
            # Draw only boxes
            draw_boxes_only(results[0], detected_path)
        else:
            # No boxes → save original
            cv2.imwrite(detected_path, results[0].orig_img)

        set_status(guid, "completed", download_path=f"/downloads/{guid}/detected.jpg")
        print(f"[worker] completed {guid}")

    except Exception as ex:
        print("[worker] exception:", traceback.format_exc())
        if "guid" in locals() and guid:
            set_status(guid, "failed", str(ex))


def main():
    print("[worker] started, waiting for jobs...")
    while True:
        try:
            item = r.blpop(["image_queue"], timeout=0)
            if item:
                _, msg = item
                process_message(msg)
        except Exception as e:
            print("[worker] redis error:", e)
            time.sleep(5)


if __name__ == "__main__":
    main()
