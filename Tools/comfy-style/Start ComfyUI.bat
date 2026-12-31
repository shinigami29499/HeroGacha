@echo off
cd /d E:\Tool\ComfyUI\ComfyUI\ComfyUI
start "" /b cmd /c "timeout /t 25 >nul & start http://127.0.0.1:8188"
.venv\Scripts\python.exe main.py --listen 127.0.0.1 --port 8188 --extra-model-paths-config D:\AnimeArt\comfy-style\models.yaml --output-directory D:\AnimeArt\comfy-style\out
pause
