# FPS-CS464

Follow the arrows through a first-person obstacle course, shoot the 14 zombie targets, and reach the **Finish** marker.

## Play the game (no Unity needed)

**Download:** [Platformer-CS464 for Windows](https://github.com/xsrichmond/Platformer-CS464/releases/latest)

1. Download and unzip the file. Don't run it from inside the zip.
2. Double-click `My project.exe`.
3. If Windows shows "Windows protected your PC", click **More info**, then **Run anyway**.

Requires Windows 10 or 11 (64-bit). Controls are listed below. A short README is also included inside the zip.

## Gameplay

- Move and jump to navigate the course.
- Aim with the center crosshair and fire the handgun. Each zombie target disappears after one hit.

## Controls

| Action | Keyboard and mouse | Xbox controller |
| --- | --- | --- |
| Move | WASD or arrow keys | Left stick |
| Look and aim | Move mouse | Right stick |
| Jump | Space | A button |
| Fire | Left mouse button | Right trigger (RT) |

## Scripts

| Script | Purpose |
| --- | --- |
| [HandgunFire.cs](Assets/Scripts/Weapons/HandgunFire.cs) | Handles firing input, shot effects, and hit detection. |
| [ShootableTarget.cs](Assets/Scripts/Targets/ShootableTarget.cs) | Tracks target health and handles hit feedback and removal. |
