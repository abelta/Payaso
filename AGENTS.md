# AGENTS.md - Project Context & Guidelines

## 1. Project Overview
* **Engine:** Unity 6.6 (C#)
* **Dependencies:** Pure C# and built-in Unity packages only. **Do not** suggest or introduce third-party libraries (e.g., no DOTween, UniTask, Zenject, or external state libraries). Use standard C# async/coroutines and Unity built-ins.
* **Genre:** Vertical Shoot 'Em Up (Shmup) simulating a continuous free fall.
* **Visual Style:** 16-bit pixel art (enforce pixel-perfect rendering, Point filtering, and no anti-aliasing on sprites).
* **Core Premise:** The player controls a clown falling vertically through a shaft/level. Objects and enemies approach from below (simulating downward fall) or drop from above at faster terminal velocities.

---

## 2. Core Gameplay Mechanics
* **Input & Movement:**
  * Uses the **Unity Input System package** (`UnityEngine.InputSystem`). Do not use legacy `UnityEngine.Input` calls (`Input.GetAxis`, `Input.GetKeyDown`).
  * 8-directional movement (`Vector2` quantized/clamped to 8 discrete directions) constrained within horizontal level boundaries (walls).
* **Free-Fall Simulation:**
  * Parallax backgrounds and environmental walls scroll upward to create the illusion of falling.
  * **Falling Items:** Pickups spawn from the top of the screen and fall downward faster than the player's terminal velocity.
* **Combat & Enemy Ricochet Physics:**
  * **Hybrid Combat:** The clown uses both **ranged projectiles** and **close-range melee attacks**.
  * **Wall-Only Ricochet:** When hit by player attacks (melee or projectile), enemies enter a knocked-back/stunned state and **ricochet exclusively off the left and right level walls** (using 2D physics materials or custom reflection math).
  * Ricocheting enemies **do not** collide with or damage other enemies (use Unity Physics 2D Layer Collision Matrix to ignore enemy-on-enemy collisions during ricochet).

---

## 3. Architecture & Coding Standards
* **Redux-Style Animation State Machine:**
  * The main character's animations MUST NOT be driven by messy boolean flags or complex transition webs in `Animator` controllers.
  * All player animation transitions are managed via a deterministic **Reducer pattern** (`State + Action -> NewState`) written in pure C#.
  * Keep the reducer pure, testable, and decoupled from `MonoBehaviour` update loops. The `View`/`Animator` layer simply subscribes to state changes and triggers the corresponding 16-bit sprite animation clip.
* **Unity 6.6 Best Practices:**
  * Use `[SerializeField] private` instead of `public` fields for Inspector exposure.
  * Prefer `Rigidbody2D.linearVelocity` (Unity 6 standard) over deprecated `Rigidbody2D.velocity`.
  * Use `FixedUpdate()` for physics-based movement and wall ricochet calculations, and `Update()` or Input System callbacks for input polling and visual state dispatch.
  * Use Unity's built-in `UnityEngine.Pool.ObjectPool<T>` for projectiles, falling items, and enemies to prevent garbage collection spikes.

---

## 4. Rules for AI Agents
1. **No External Packages:** Write all tweening, state management, and async logic using native Unity 6.6 APIs (`UnityEngine.Pool`, `Awaitable`, Coroutines, standard C# events).
2. **Respect the Reducer:** Never bypass the player's Redux state store to trigger animations directly from input, combat, or collision scripts. Always dispatch an `Action` (e.g., `MoveAction`, `MeleeAttackAction`, `ShootAction`).
3. **Modern Unity 6 APIs:** Use the New Input System (`InputAction`) and Unity 6 `Rigidbody2D` properties (`linearVelocity`, `linearDamping`). Avoid deprecated Unity 5/2022 APIs.
4. **Pixel Art Integrity:** When creating or modifying prefabs/materials, ensure sprite Pixels Per Unit (PPU) remain consistent and positions snap cleanly if pixel-perfect camera settings are active.
5. **Physics Isolation:** Ensure enemy ricochet velocity is preserved on wall impacts, and keep enemy-to-enemy collisions disabled on the physics layer matrix.
