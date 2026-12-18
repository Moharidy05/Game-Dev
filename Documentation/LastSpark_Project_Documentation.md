# LAST SPARK — Project Documentation

| Field | Details |
| :--- | :--- |
| **Game Title** | **Last Spark** |
| **Course / Term** | Game Design & Development — Fall 2026 |
| **Theme** | *"Less Is More"* |
| **Engine & Pipeline** | Unity 6 (`6000.6.9f1`) — Built-in Render Pipeline (C#) |
| **Genre** | 3D Third-Person Stealth & Resource-Management Puzzle Platformer |
| **Target Platform** | Windows PC (Standalone `.exe`) |

### Team Members

| Member Name | Primary Role / Contribution |
| :--- | :--- |
| *[Add Team Member 1]* | Player Controller, Camera & Collision Systems (`PlayerController.cs`, `PlayerCollisionHandler.cs`, `InteractableZone.cs`) |
| *[Add Team Member 2]* | Enemy AI, Sensory Detection & Energy Management (`EnemyAI.cs`, `EnemySensors.cs`, `GameManager.cs`) |
| *[Add Team Member 3]* | Main Menu, HUD, Prefab UI & Game State Flow (`MainMenuManager.cs`, `UIManager.cs`, `GameUICanvas.prefab`) |
| *[Add Team Member 4]* | Scene Lighting, Keyframe Animations & World Motion (`LanternLight.cs`, `Rotate.cs`, `WayPointFollower.cs`, Animators) |

---

## 1. Project Description

**Last Spark** is a third-person stealth and resource-management puzzle platformer in which the player controls a lone explorer equipped with a single energy-powered lantern. Trapped deep inside a dark, mechanical subterranean vault, the player must navigate three interconnected chambers—the **Outer Crypt**, the **Gearworks**, and the **Core Sanctum**—to activate the final exit lift and escape with their remaining spark intact. Every action carries a deliberate cost: jumping across chasms, unleashing an emergency flare pulse, and powering ancient gate consoles all draw directly from the same finite **Lantern Energy** pool.

Because the player has no traditional weapons or combat abilities, survival depends on restraint, observation, and timing rather than brute force. In the **Outer Crypt**, the player learns to read Sentinel sightlines and unlock the first sealed gate; in the **Gearworks**, they must traverse rotating gears and moving pistons suspended over a lethal abyss while evading patrolling guards; and in the **Core Sanctum**, they must preserve at least 30% energy to power the **Exit Lift** and ascend to freedom. By holding **Shift**, the player dims their lantern—shrinking both their illumination radius and their movement speed in exchange for a **60% reduction** in enemy detection range—while collecting glowing cyan **Energy Crystals** along the route to replenish lost power.

Designed around a brooding midnight-blue and warm amber-gold palette, **Last Spark** evokes claustrophobic tension, quiet vulnerability, and calculated relief. Dim ambient moonlight leaves the vault shrouded in shadow, forcing the player to choose between seeing clearly at the risk of being spotted or embracing near-darkness to slip past mechanical and mutated Sentinels undetected. The experience rewards patience and economy of motion, turning every flicker of light and every percentage point of energy into a meaningful survival choice.

---

## 2. Theme Integration — "Less Is More"

**Last Spark** embeds the *"Less Is More"* theme across its core mechanics, level design, interface, and visual atmosphere:

- **Less Light = More Stealth:** Brightening the surroundings with the lantern makes navigation comfortable, yet it broadcasts the player's position to Sentinels up to `12 m` away. Holding `Shift` reduces the lantern's range (`10 → 4.5`) and intensity (`3 → 0.8`), sacrificing visibility and speed to cut enemy vision range by **60%** (`VisibilityMultiplier = 0.4`). Giving up light directly grants safety.
- **Fewer Actions = More Survival Power:** Instead of separate stamina, mana, and ammo bars, every survival tool—jumping (`5` energy), triggering an emergency flare (`20` energy), and unlocking progression gates (`15`–`30` energy)—consumes one shared **Lantern Energy** meter (`0–100%`). Making fewer unnecessary jumps and flares ensures enough energy remains to activate the `Z3_ExitLiftConsole` (`30` energy) at the end of the level.
- **Minimalist HUD & Focused World:** The in-game interface displays only a single gold **Lantern Energy** bar and a contextual `[E]` interaction prompt that remains completely hidden until the player steps near an interactive console. With fog disabled and global directional light dimmed (`0.4` intensity), color-coded local lights (cyan crystals, amber consoles, cool overhead vents) naturally guide the player through a compact, purposeful three-zone vault without minimaps or waypoint clutter.

---

## 3. Screenshots

> **Capture Instructions:** Place the 6 captured `.png` screenshots inside `Documentation/Screenshots/` using the exact filenames below before final submission.

### 3.1 The Environment

| Figure 1 — Main Menu & Controls Interface | Figure 2 — Zone 2: The Gearworks & Moving Pistons |
| :---: | :---: |
| ![Main Menu and Controls Screen](Screenshots/01_MainMenu.png) | ![Zone 2 Gearworks Environment](Screenshots/02_Gearworks_Environment.png) |
| *Scene: `MainMenu.unity` — Minimalist dark-navy (`#121620`) and lantern-gold (`#FFB84D`) menu with full controls and energy-cost reference.* | *Scene: `MainLevel.unity` — Rotating brass/stone gears, reciprocating moving pistons (`WayPointFollower`), overhead vent spotlights, and lethal pit below.* |

### 3.2 Characters & Animated Objects

| Figure 3 — Player Lantern & Energy Crystal Pickup | Figure 4 — Enemy Sentinel AI & Gate Mechanism |
| :---: | :---: |
| ![Player Stealth Lantern and Crystal](Screenshots/03_Player_Lantern_Crystal.png) | ![Enemy Sentinel AI and Gate](Screenshots/04_Enemy_Sentinel_Gate.png) |
| *Animated player character (`PlayerAnimator`: Idle, Run, Crouched Stealth Walk, Jump) illuminated by `PlayerLantern` beside a rotating cyan Energy Crystal.* | *`Enemy_Sentinel` running `EnemyAI` 5-state FSM (`Patrol` → `Alert` → `Chase` → `Investigate` → `Stunned`) and `EnemyAnimator` near `Z1_EnergyGate`.* |

### 3.3 Important Gameplay Moments

| Figure 5 — Stealth Dimming & Emergency Flare Pulse | Figure 6 — Core Sanctum Exit Lift & End Screens |
| :---: | :---: |
| ![Stealth Mode and Flare Stun](Screenshots/05_Stealth_And_Flare.png) | ![Exit Lift Win and Lose Screens](Screenshots/06_ExitLift_WinLose.png) |
| *Player holding `Shift` to dim the lantern past a Sentinel or pressing `F` to unleash a `10 m` Flare Pulse that stuns guards for `3 s`.* | *Activating `Z3_ExitLiftConsole` (`30` energy) to ascend `Z3_ExitLift` into `Z3_WinZone`, triggering the `ESCAPED THE VAULT` overlay with remaining energy.* |

---

## 4. User Manual

### 4.1 Launching the Game
1. Run the standalone executable (`LastSpark.exe`) or open `Assets/_Scenes/MainMenu.unity` in Unity `6000.6.9f1` and press **Play**.
2. From the **Main Menu**:
   - Click **PLAY** to enter the vault (`MainLevel.unity`).
   - Click **CONTROLS** to review key bindings and energy costs.
   - Click **QUIT** to close the application.

### 4.2 Controls & Energy Costs

| Input | Action | Energy Cost | Tactical Effect |
| :--- | :--- | :---: | :--- |
| **`W` `A` `S` `D`** | Move | `0` | Camera-relative movement (`5.5` walk speed). |
| **`Mouse`** | Orbit Camera | `0` | Rotates third-person view with automatic wall collision avoidance. |
| **`Space`** | Jump | **`5`** | Cross gaps and hop onto moving pistons; emits noise audible to Sentinels within **`8 m`**. |
| **`Left / Right Shift`** *(Hold)* | Dim Lantern (Stealth) | `0` | Slows speed (`2.8`), dims lantern light, and cuts Sentinel sight range by **60%**. |
| **`E`** | Interact | **`15`–`30`** | Activates gate consoles (`15` Energy) and the Exit Lift console (`30` Energy) when in range. |
| **`F`** | Emergency Flare Pulse | **`20`** | Emits an intense `1.5 s` light burst (`Range 18`) that stuns Sentinels within **`10 m`** (line-of-sight) for **`3 s`** (`5 s` cooldown). |
| **`ESC`** | Pause / Resume | `0` | Opens the Pause Menu (**Resume**, **Restart**, **Main Menu**). |

### 4.3 Reading the HUD & Lighting Cues
- **Top-Left Lantern Energy Bar:** Tracks your remaining energy from **`100%`** down to **`0%`**. If it hits **`0%`**, your light goes out and the run ends.
- **Bottom-Center Prompt (`[E]`):** Appears automatically when standing near an interactive console, showing the exact action and energy cost.
- **World Lighting Color Guide:**
  - **Warm Gold (`#FFE0A3`)**: Your `PlayerLantern` aura.
  - **Cyan (`#00E5FF`)**: Collectible **Energy Crystals** (designed to restore **`+20%`** energy each).
  - **Amber (`#FFB300`)**: Interactive **Gate & Lift Consoles**.
  - **Cool Moonlight / Vents (`#DCEEFF`)**: Overhead navigation landmarks marking corridors and platforms.

### 4.4 Tips for Survival
1. **Conserve Energy Early:** Do not spam Jumps (`5` energy) or Flares (`20` energy)—you need **`15`** for Gate 1, **`15`** for Gate 2, and **`30`** for the Exit Lift (`60` total across consoles).
2. **Respect Sentinel Hearing:** Jumping near a Sentinel (`≤ 8 m`) alerts it to investigate your landing spot even if you are behind cover.
3. **Time Moving Pistons:** In Zone 2 (Gearworks), ride `Z2_MovingPiston_1` and `Z2_MovingPiston_2` across the chasm; falling into the pit below is instantly fatal.
4. **Watch Alert Cascades:** Once a Sentinel enters `Chase` state, it alerts other Sentinels within **`12 m`** after `0.6 s`.

### 4.5 Win & Lose Conditions
- **Victory (`ESCAPED THE VAULT`):** Unlock Zones 1 and 2, activate `Z3_ExitLiftConsole` in the Core Sanctum (`30` energy), and ride `Z3_ExitLift` into the upper exit zone. Your final score displays your **Remaining Energy %**.
- **Defeat (`LIGHT EXTINGUISHED`):** Triggered immediately if your Lantern Energy reaches **`0%`**, a Sentinel catches you, or you fall into the Zone 2 pit (`Z2_LethalFallZone`). Click **RETRY** to restart instantaneously.

---

## 5. Innovation & Creativity

### What Makes *Last Spark* Unique
Unlike typical stealth games where sneaking is free and light is purely cosmetic, **Last Spark** fuses **illumination, stealth, mobility, defense, and level progression into a single shared resource**. Every jump and stun flare directly reduces both the player's survivability and their ability to pay the energy toll required to unlock gates and power the final Exit Lift.

### Inspirations
- ***Little Nightmares* & *INSIDE*:** Minimalist HUD design, atmospheric shadow-heavy 3D environments, environmental storytelling through scale and industrial machinery, and vulnerability against larger pursuers.
- ***Amnesia: The Dark Descent* & *Thief*:** The core tension between needing light to navigate dark spaces and needing darkness to remain hidden from patrolling enemies.

### Creative Mechanics, Visuals & Technical Highlights
1. **Inverse Light-to-Stealth Mechanic:** Holding `Shift` dynamically lerps `LanternLight` intensity and range while updating `PlayerController.VisibilityMultiplier` (`0.4`), which `EnemySensors` multiplies directly into the Sentinel's detection distance—turning a visual lighting effect into a real-time AI perception mechanic.
2. **Multi-Modal Sensory FSM AI with Guard Communication:** Sentinels run a 5-state Finite State Machine (`Patrol`, `Alert`, `Chase`, `Investigate`, `Stunned`) over a baked Unity `NavMeshSurface`, combining vision-cone + `Physics.Raycast` occlusion checks, jump-noise hearing (`8 m`), flare-stun line-of-sight checks (`10 m`), and inter-agent radio alerts (`12 m` radius with `0.6 s` delay).
3. **Color-Coded Environmental Storytelling:** With scene fog disabled and global moonlight dimmed, the player reads the entire vault intuitively through light color temperature—warm amber for interactive consoles, cool cyan for energy pickups, and overhead grate/vent spotlights framing safe traversal paths.
4. **Decoupled Event-Driven Architecture:** `PlayerController` and `PlayerCollisionHandler` broadcast C# events (`OnJumpExecuted`, `OnFlarePressed`, `OnInteractPressed`, `OnEnergyCrystalCollected`, `OnPlayerCaughtByEnemy`, `OnLevelGoalReached`) to `GameManager`, `EnemySensors`, and `UIManager`, keeping mechanics, AI, and UI cleanly separated in a reusable `GameUICanvas` prefab.

---

## 6. Technical Implementation & Requirements Summary

| Project Requirement | Implementation in *Last Spark* |
| :--- | :--- |
| **Scene Building** | 3-zone level in `Assets/_Scenes/MainLevel.unity` (`Zone1_OuterCrypt`, `Zone2_Gearworks`, `Zone3_CoreSanctum`) + `MainMenu.unity` (`437` objects in `MainLevel`). |
| **User Interface (UI)** | `MainMenuManager.cs` (`MainMenuPanel`, `ControlsPanel`) and `GameUICanvas.prefab` + `UIManager.cs` (HUD Energy Slider, `[E]` Interact Prompt, Pause, Win, Lose overlays; `1920x1080` Scale With Screen Size). |
| **Input Handling** | `PlayerController.cs` + `UIManager.cs`: `WASD` movement, `Mouse` orbit camera, `Space` jump, `Left/Right Shift` stealth dim, `E` interact, `F` flare pulse, `ESC` pause (`Active Input Handling: Both`). |
| **Collision Detection** | `CharacterController` + `PlayerCollisionHandler.cs` (`OnControllerColliderHit` for `MovingPlatform` riding; `OnTriggerEnter/Exit` for `InteractableZone`, `KillZoneTrigger`, `WinZoneTrigger`, `Enemy`, `ShadowZone`, `EnergyCrystal`), plus `Physics.Linecast` camera occlusion. |
| **Lighting** | 15 lights in `MainLevel.unity`: dim cool Directional Light (`#C8DCF0`), dynamic `PlayerLantern` (`LanternLight.cs`), 5 cyan Crystal Point Lights, 3 amber Console Point Lights, and 5 overhead Spot Lights. |
| **Animation** | `PlayerAnimator.controller` (4 states), `EnemyAnimator.controller` (4 states), 3 keyframe environment Animator controllers (`Z1_EnergyGate`, `Z2_EnergyGate`, `Z3_ExitLift` — 6 clips), `Rotate.cs` (8 gears, 5 crystals), `WayPointFollower.cs` (2 moving pistons). |
| **Artificial Intelligence (AI)** | `EnemyAI.cs` (5-state FSM + ally alert propagation) + `EnemySensors.cs` (vision cone, raycast LOS, hearing, flare stun) + `NavMeshAgent` on baked `NavMeshSurface`. |
| **Theme ("Less Is More")** | Unified Lantern Energy economy, stealth dimming trade-off (less light = more stealth), minimalist context-only HUD, and compact 3-zone atmospheric vault. |
