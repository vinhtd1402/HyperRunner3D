# HyperRunner 3D – Endless Runner (Unity C#)

A 3D Hyper-Casual Endless Runner prototype built in **Unity (C#)** demonstrating clean OOP architecture, **Object Pooling**, **Observer Pattern (C# Events)**, progressive difficulty scaling, and a complete game loop.

---

## Core Mechanics & Technical Highlights

- **3-Lane Movement & Mobile Swipe:** Smooth lane switching (`A/D`, `Left/Right`, or Touch Swipe), jump physics (`Space`/`W`/`Swipe Up`), and procedural tilt feedback.
- **Object Pooling (`ObjectPool.cs`):** Queue-based pooling for infinite ground tiles, obstacles, and coins to prevent runtime `Instantiate`/`Destroy` GC spikes.
- **Decoupled Architecture (`GameManager.cs` & `UIManager.cs`):** Uses Singleton + C# `event Action` (Observer pattern) to decouple UI updates from gameplay state (`Ready`, `Playing`, `Paused`, `GameOver`).
- **Persistence:** Saves High Score locally using `PlayerPrefs`.

---

## Quick Setup in Unity Editor (10–15 mins)

1. Create a new **3D (Built-in or URP)** project in Unity Hub and copy the `Assets/Scripts/` folder from this directory into your Unity project's `Assets/`.
2. **Create Tags:** Go to `Edit > Project Settings > Tags and Layers` and add two Tags: `Obstacle` and `Coin`. Also add a Layer named `Ground`.
3. **Create 3 Prefabs:**
   - **GroundTile:** Create a `Cube` (`Scale: 10, 1, 20`), set Layer to `Ground`, position `(0, -0.5, 10)` inside an empty parent `GroundTile` (pivot at `Z = 0`), then drag to `Assets/Prefabs/`.
   - **Obstacle:** Create a `Cube` (`Scale: 2, 1.5, 1`), set Tag to `Obstacle`, color it Red, drag to `Assets/Prefabs/`.
   - **Coin:** Create a `Cylinder` (`Scale: 0.8, 0.1, 0.8`, `Rotation X: 90`), set Tag to `Coin`, check **Is Trigger** on its Collider, attach `CoinRotator.cs`, color it Yellow, drag to `Assets/Prefabs/`.
4. **Setup Player:**
   - Create a `Cube` or `Capsule` named `Player` at `(0, 1, 2)`.
   - Attach `Rigidbody` and `PlayerController.cs` (set `Ground Layer` to `Ground`).
   - Create an empty child `GroundCheck` at `(0, -0.5, 0)` and assign it to `Ground Check` on `PlayerController`.
5. **Setup Managers & Pools:**
   - Create empty GameObject `GameManager` → attach `GameManager.cs`.
   - Create 3 child GameObjects (`TilePool`, `ObstaclePool`, `CoinPool`), attach `ObjectPool.cs` to each and assign their corresponding Prefabs.
   - Create empty GameObject `TrackManager` → attach `TrackManager.cs` and wire `Player` + the 3 pools.
   - Attach `CameraFollow.cs` to `Main Camera` and assign `Player` to `Target`.
6. **Setup UI (`Canvas`):**
   - Add `MenuPanel` (with Play button → `UIManager.OnPlayButtonClicked`), `HudPanel` (`ScoreText`, `CoinsText`, Pause button), `PausePanel`, and `GameOverPanel` (with `FinalScoreText`, `HighScoreText`, Restart button).
   - Attach `UIManager.cs` to `Canvas` and wire the panels/texts.
7. Press **Play** and test!
