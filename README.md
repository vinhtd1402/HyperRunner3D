# HyperRunner 3D – Endless Runner (Unity C#)

A 3D Hyper-Casual Endless Runner built in **Unity 6.7 LTS (URP)** demonstrating clean OOP architecture, **Object Pooling**, **Observer Pattern (C# Events)**, the **Unity Input System**, power-ups, and a complete game loop.

---

## Core Mechanics & Technical Highlights

- **3-Lane Movement, Jump & Slide / Fast-Fall:** Smooth lane switching (`A/D`, `Left/Right`, or Touch/Mouse Swipe), Jump (`W`/`Up`/`Space`/Swipe Up), and Slide / Fast-Fall (`S`/`Down`/Swipe Down) using **Unity Input System**.
- **Power-Ups:**
  - **Magnet:** Automatically pulls nearby coins toward the player for 6 seconds.
  - **Shield:** Absorbs one obstacle collision with screen shake feedback.
- **Object Pooling (`ObjectPool.cs`):** Queue-based pooling for infinite ground tiles, low/high obstacles, coins, and power-ups to prevent runtime `Instantiate`/`Destroy` GC spikes.
- **Decoupled Architecture (`GameManager.cs`, `UIManager.cs`, `AudioManager.cs`):** Uses Singleton + C# `event Action` (Observer pattern) so UI and audio stay decoupled from gameplay logic.
- **Persistence & Difficulty Scaling:** Progressive speed ramp-up (`1.0x → 2.4x`) and High Score persistence via `PlayerPrefs`.

---

## Quick Setup in Unity Editor (1 Click!)

1. Open `D:\Unity project\HyperRunner3D` in **Unity 6.7 LTS**.
2. Wait for scripts to compile, then click **`HyperRunner3D > Auto Setup Playable Scene`** in the top menu bar.
   - This automatically creates all Tags (`Obstacle`, `Coin`, `Magnet`, `Shield`), Layer (`Ground`), Materials, Prefabs, `TrackManager` + `ObjectPool`s, `Player`, `CameraFollow`, and the full `Canvas` UI (`Menu`, `HUD`, `Pause`, `Game Over`).
3. Press **Play** and test!
   - **Move:** `A / D` or `Left / Right` or Swipe
   - **Jump:** `W / Up / Space` or Swipe Up
   - **Slide / Fast-Fall:** `S / Down` or Swipe Down
   - **Pause:** `Esc` or `P`
