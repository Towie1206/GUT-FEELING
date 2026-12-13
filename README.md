# 👁️ Gut Feeling *(In Development)*

<div align="center">

![Unity](https://img.shields.io/badge/Unity-6000.5.6f1-black?style=for-the-badge&logo=unity)
![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)
![Pipeline](https://img.shields.io/badge/Render%20Pipeline-URP%203D-blue?style=for-the-badge)
![Role](https://img.shields.io/badge/Role-Solo%20Developer%20(100%25%20Hand--Coded)-orange?style=for-the-badge)

**A 3D first-person psychological horror game built solo in Unity 6 (URP), focused on clean SOLID architecture, decoupled event-driven narrative, multi-step physical/UI puzzles, and an embedded 2D-in-3D meta-horror minigame.**

</div>

<!-- Replace with a 30–60s gameplay GIF or YouTube showcase link -->
> 🎬 **Gameplay Demo:** *In active development — demo clip coming soon.*

---

## 🌧️ Overview

Set in an old Vietnamese apartment during a stormy night power outage, **Gut Feeling** follows **Nam** on his first night moving in. Rather than relying on supernatural tropes, the horror builds around grounded human paranoia, gaslighting, and escalating environmental clues — progressing from mundane evening routines into power outages, hidden surveillance, a 2D PC minigame (`RoomEscape.exe`), and multiple planned endings.

This is my flagship **100% hand-coded C#** solo project (~87 custom scripts under `Assets/_Project/Scripts/`) built to practice production-grade Unity architecture.

---

## ✨ Engineering Highlights

* **6-State Player FSM (`EntityState` / `StateMachine`):** Cleanly separates movement, camera, and input handling across `PlayerFreeState`, `PlayerInspectState`, `PlayerPhoneState`, `PlayerPuzzleState`, `PlayerSofaState`, and `PlayerCutsceneState`.
* **Dual-Hand System & 6-Interface Interaction Architecture (SOLID / DIP):** `PlayerHand` manages independent left/right hand slots (equip, use, alt-use, throw physics, procedural hand sway) built around `HoldableItemBase`, tag-matched `ItemSocket`, and 6 interfaces: `IInteractable`, `IHoldable`, `IHoldInteractable`, `IInspectable`, `IPlaceable`, and `IAltUsable`.
* **Event-Driven Narrative & World Systems (`StoryEventBus` / `IStoryEventService`):** Decouples story progression (`StoryFlag`), conditional `StoryTrigger` sequences, idle `StoryHintReminder`, reactive `TodoListUI`, multi-contact `PhoneSMSUI` (dynamic chat bubbles, sliding `NotificationBannerUI`, URP Blur `Volume`), typewriter `DialogueUI`, `PowerOutageManager`, and `ThunderEffect` (Cinemachine impulse shake, lightning flash, URP exposure burst, and rain audio ducking).
* **Abstract `BasePuzzle` / `IPuzzle` Framework (Logic–UI Separation):**
  * **`RoomEscape.exe` (`RoomEscapeMinigame`):** Embedded 2D-in-3D PC minigame blending Cinemachine virtual cameras from 3D FPS into a `RenderTexture` CRT monitor, running a dedicated 2D Physics/Animator player (`Minigame2DPlayer`), `Minigame2DTaskItem` chain, and `PCMonitorEffects` URP Volume.
  * **`FuseBoxPuzzle` & `FuseBoxMinigameUI`:** Physical fuse placement via `ItemSocket` paired with `BreakerLeverUI` spring-loaded hold levers (`IPointerDownHandler`/`IPointerUpHandler`, shake & punch-scale Coroutines).
  * **`SafeKeypadPuzzle` & `SafeKeypadUI`:** Decoupled keypad logic/UI with LED/LCD feedback behind the collision-gated `BathroomMirrorSafe`.
* **Custom `UI EventSystems`, 3D Cinemachine Menu & Settings:** Custom `UISwipeDetector` (`IBeginDrag`/`IDrag`/`IEndDrag`) driving page-flipping `BookUI`, draggable `IDCard_Draggable`, 3D Cinemachine camera-driven `MenuManager`, runtime graphics `SettingMenu` (FPS counter, VSync, Window/Fullscreen, Quality/Texture), ProBuilder level blockout, `AudioMixer`, and `Timeline` cutscenes (`CutsceneController` / `ICutsceneService`).

---

## 🛠️ Tech Stack

| Category | Technologies |
| :--- | :--- |
| **Engine & Language** | Unity 6 (`6000.5.6f1`), C#, URP 3D |
| **Camera, Cutscenes & Level** | Cinemachine 3 (`CinemachineCamera`, FOV zoom, `CinemachineImpulseSource`), Unity Timeline (`PlayableDirector`), `RenderTexture`, URP Post-Processing Volume, ProBuilder |
| **Input & Physics** | Unity New Input System (`InputSystem_Actions`), Physics 3D (`Raycast`, `Rigidbody`, `LayerMask`) & Physics 2D (embedded `RoomEscape.exe` minigame) |
| **UI, Animation & Audio** | uGUI, TextMeshPro, `UI EventSystems` (Drag, Swipe, Pointer), `ScrollRect`, `CanvasGroup`, Animator, Particle System (VFX), `AudioMixer` |
| **Architecture** | Finite State Machine (FSM), SOLID (Interface Decoupling, DIP), Event Bus (`IStoryEventService`), Abstract Base Frameworks (`BasePuzzle`, `HoldableItemBase`), `ScriptableObjects` (`DialogueData`, `SMSData`), Coroutines |

---

## 🏗️ Core Architecture Overview

### Player FSM & Interaction Flow
```text
                      ┌──► [PlayerInspectState]  (3D Coroutine item pickup & mouse rotation)
                      ├──► [PlayerPhoneState]    (Multi-contact SMS UI + URP Blur Volume)
[PlayerFreeState] ────┼──► [PlayerSofaState]     (Sit/stand toggle + free look)
  (FPS + Dual-Hand)   ├──► [PlayerPuzzleState]   (FuseBox / SafeKeypad / 2D-in-3D PC Minigame)
                      └──► [PlayerCutsceneState] (Timeline PlayableDirector lock via ICutsceneService)
```

### Multi-Step World & Puzzle Systems
* **Tactile Everyday Interactions:** `FireExtinguisherItem` (hold-to-pull safety pin → CO2 particle spray), `SuitcaseInteractable` (hold-to-unzip with `ProgressBarUI`), `NoodleBowlController` + `CookingPotItem` + `WaterSinkInteractable` + `ElectricStoveController` (chained multi-state cooking/pouring/eating Coroutines), `SodaCanItem`, `BalconyDoor`, `WardrobeDoorInteractable`.
* **Data-Driven Dialogue & SMS:** `DialogueData` and `SMSData` `ScriptableObjects` drive typewriter subtitles (`DialogueUI`) and threaded phone conversations (`PhoneSMSUI`) without hardcoding scripts into gameplay props.

---

## 📁 Project Structure

```text
Assets/
├── Scenes/
│   ├── MainMenu.unity                    # 3D Cinemachine camera-driven main menu & graphics settings
│   └── SampleScene.unity                 # Main apartment gameplay scene (Act 1 & Act 2 systems)
└── _Project/
    ├── TL_BalconyScare.playable          # Timeline cutscene asset
    ├── Textures/                         # RenderTextures (RT_PCMonitor, RT_TVScreen, RT_BathroomMirror)
    └── Scripts/
        ├── Core/FSM/                     # EntityState, StateMachine
        ├── Player/                       # Player, PlayerMovement, PlayerLook, HeadBob, PlayerHand,
        │   │                             # PlayerInteraction, PlayerInspect, Flashlight/
        │   └── PlayerState/              # 6 PlayerStates (Free, Inspect, Phone, Puzzle, Sofa, Cutscene)
        ├── Interaction/                  # 6 Interfaces, HoldableItemBase, ItemSocket, Doors, Kitchen props,
        │                                 # FireExtinguisherItem, NoodleBowlController, Suitcase, BookInteract
        ├── Story/                        # StoryEventBus, IStoryEventService, StoryFlag, StoryTrigger, StoryHintReminder
        ├── Data/                         # DialogueData, SMSData (ScriptableObjects)
        ├── Cutscenes/                    # CutsceneController, ICutsceneService, BalconyCutsceneTrigger
        ├── Environment/                  # PowerOutageManager, ThunderEffect, TVController, MenuTVFlicker
        ├── Puzzles/                      # BasePuzzle, IPuzzle, FuseBoxPuzzle/UI, BreakerLeverUI,
        │   │                             # SafeKeypadPuzzle/UI, BathroomMirrorSafe, SafeContents
        │   └── Minigame2D/               # RoomEscapeMinigame, Minigame2DPlayer, Minigame2DTaskItem, TodoUI, PCMonitorEffects
        ├── Menu/                         # MenuManager, SettingMenu, UIMenuMover
        └── UI/                           # BookUI, UISwipeDetector, IDCard_Draggable, PhoneSMSUI,
                                          # NotificationBannerUI, DialogueUI, TodoListUI, ProgressBarUI, InteractionPromptUI
```

---

## 🚀 Getting Started

1. Clone this repository:
   ```bash
   git clone https://github.com/Towie1206/GUT-FEELING.git
   ```
2. Open the project in **Unity Hub** using **Unity 6 (`6000.5.6f1`)** or newer.
3. Open `Assets/Scenes/MainMenu.unity` (or `Assets/Scenes/SampleScene.unity`) and press **Play**.

---

## 👤 Author

**Nguyen Cong Bang** — Unity / C# Gameplay Developer  
GitHub: [@Towie1206](https://github.com/Towie1206) • Itch.io: [towie1206.itch.io](https://towie1206.itch.io)
