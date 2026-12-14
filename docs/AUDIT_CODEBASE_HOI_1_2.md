# BÁO CÁO AUDIT CODEBASE TOÀN DIỆN HỒI 1 & HỒI 2 (`GUT FEELING`)

> **Phạm vi kiểm định:** **100% mã nguồn dự án** (88 file C# trong `Assets/_Project/Scripts/` + `VHSPostProcessFeature.cs`) đối chiếu chéo với `SampleScene.unity`, `MainMenu.unity`, URP `17.5.0` / Unity `6000.5.6f1`, `ProjectSettings`, Prefabs UI và ScriptableObject `.asset`.  
> **Nguyên tắc Mentor (`GEMINI.md`):** Chỉ chỉ rõ **file + dòng code + nguyên nhân gốc rễ (root cause) + hướng sửa kiến trúc (hints)** để bạn tự tay refactor 100% — **KHÔNG** viết sẵn code triển khai hộ.

---

## 0. TỔNG QUAN CHẨN ĐOÁN — TOP 10 LỖI HỆ THỐNG (P0) BẮT BUỘC SỬA TRƯỚC KHI CODE HỒI 3

Nếu bước vào Hồi 3 (Stalker AI, Stealth, 3 Endings, Restart Game) mà chưa vá 10 lỗi hệ thống dưới đây, dự án sẽ gãy dây chuyền ở cấp độ kiến trúc và Scene:

| # | Mức | Vấn đề cốt lõi | File & Dòng code chính | Hậu quả thực tế |
| :-: | :-: | :--- | :--- | :--- |
| **1** | **P0** | **Interface-Typed Static Singleton "Zombie" khi Reload Scene** | `StoryEventBus.cs:7, 17-25`<br>`CutsceneController.cs:8, 21-27`<br>`SampleScene.unity:202142, 116270` | Vì `Instance` mang kiểu C# `interface` (`IStoryEventService`/`ICutsceneService`) và không xóa trong `OnDestroy()`, `Instance == null` bỏ qua `UnityEngine.Object.operator ==`. Khi Restart Game / reload Scene, `Awake()` tưởng `Instance` còn sống nên **`Destroy(gameObject)` thẳng `GameManager` mới** (giết luôn `PowerOutageManager` + `StoryHintReminder`) và **`CutsceneController` mới** (giết luôn con `TL_BalconyScare`). `DialogueUI`/`PhoneSMSUI` câm vĩnh viễn! |
| **2** | **P0** | **Hold `[E]` thế giới (World Hold) bị kẹt 0% vĩnh viễn + Bleed cùng 1 frame** | `PlayerFreeState.cs:29-61`<br>`PlayerSofaState.cs:23-50`<br>`SuitcaseInteractable.cs:24-28` | `UpdateHold()` **chỉ** chạy khi giữ `AltUse` (`[R]`), KHÔNG chạy khi giữ `Interact` (`[E]`) → giữ `[E]` mở vali treo ở 0% mãi mãi. Đồng thời gọi `StartHoldWorld()` ngay sau `TryToInteract()` cùng 1 frame khiến nhặt `FireExtinguisherItem` tự bật kéo chốt 1 frame. |
| **3** | **P0** | **`PlayerInteraction` Raycast xuyên tường & xuyên tủ kín (3m)** | `PlayerInteraction.cs:61` | `Physics.Raycast(..., interactableLayer)` chỉ lọc layer đồ tương tác, bỏ qua tường/cửa → người chơi đứng ngoài nhặt/soi đồ xuyên vách tường & phá vỡ bí mật hốc tường tủ áo Hồi 3. |
| **4** | **P0** | **Bẫy `StoryFlag` không có `None = 0` + `SetFlag(flag, false)` bắn nhầm sự kiện + NRE `TVController` chặt đứt Event Bus** | `StoryFlag.cs:1-5`<br>`StoryEventBus.cs:32-41`<br>`TVController.cs:124, 127`<br>`SampleScene.unity:31564, 243938` | (a) `SafeKeypadPuzzle` trong `SampleScene` đang có `flagToTriggerOnSolve = 0` (`GameStarted`!) thay vì `BathroomSafeOpened`.<br>(b) `SetFlag(flag, false)` vẫn bắn `OnStoryFlagChanged(flag)` không kèm `bool` → xóa cờ lại kích hoạt cúp điện/TV.<br>(c) `TVController` gọi `hiddenWallCamera.enabled` & `tvStaticAudio.Play()` khi cả 2 đang `null` trong Scene → nổ NRE giữa `PowerRestored`, chặt đứt toàn bộ subscriber xếp sau trên `StoryEventBus`. |
| **5** | **P0** | **`ItemSocket` không bao giờ giải phóng `currentItem` → Cheat 1 cầu chì & mất Prompt bếp** | `ItemSocket.cs:10-33`<br>`HoldableItemBase.cs:46-74`<br>`FuseBoxPuzzle.cs:123, 235-244` | Nhấc nồi/cầu chì ra khỏi `ItemSocket` không xóa `currentItem` (`OnItemRemoved` là code chết): `HasItem` kẹt `true` mãi mãi → Prompt bếp biến mất, vẫn đặt chồng được đồ mới vì thiếu `if (HasItem) return;`, và người chơi chỉ cần **1 cầu chì** cắm-rút-cắm qua 2 khe là giải xong `FuseBoxPuzzle`! Ngoài ra `FuseBoxMinigameUI` không có nút thoát giữa chừng. |
| **6** | **P0** | **Rớt đồ khi đang ăn/uống dịch chuyển ra gốc `(0,0,0)` + Ném đồ xuyên tường** | `NoodleBowlController.cs:229-337`<br>`SodaCanItem.cs:43-95`<br>`FireExtinguisherItem.cs:142-144`<br>`HoldableItemBase.cs:76-85` | Bấm `[G]` thả mì/lon nước lúc coroutine ăn đang chạy làm `parent = null`, `transform.localPosition` biến thành tọa độ World `(0.05, -0.04, -0.12)` → mất vật phẩm cốt truyện. `FireExtinguisherItem.OnDrop` cộng thẳng `throwDirection * 0.5f` không kiểm tra tường → ném bình cứu hỏa xuyên tường toilet (soft-lock True Ending). |
| **7** | **P0** | **Đa trạng thái FSM chết cứng (Sofa/Puzzle/Inspect/Cutscene + `blurVolume` NRE + Input Bleed 2D/3D)** | `Player.cs:64-91`<br>`PlayerPuzzleState.cs:9-28`<br>`RoomEscapeMinigame.cs:71-135`<br>`BookInteract.cs:30-46`<br>`UIPanelInteractable.cs:35-49` | (a) Đang ngồi Sofa mà vào Cutscene → kết thúc về `freeState` nhưng `rb.isKinematic` vẫn `true` → đóng băng di chuyển vĩnh viễn.<br>(b) Cutscene xen ngang lúc đang chơi `RoomEscape.exe` → `pcMonitorVCam.Priority` kẹt ở 20 và cả 3D Player lẫn 2D Player cùng nhận WASD/[E].<br>(c) `UIPanelInteractable`/`BookInteract` chuyển sang `puzzleState` trước khi truy cập `blurVolume.weight` không null-check → kẹt cứng `puzzleState`.<br>(d) `Player.OnEnable` rò rỉ 4 lambda không hủy đăng ký + thiếu `input.Dispose()`. |
| **8** | **P0** | **`VHSPostProcessFeature.cs` (Unity 6 URP 17.5 RenderGraph) Crash + Leak + MSAA 4x + Double-VHS** | `VHSPostProcessFeature.cs:15-105`<br>`PC_Renderer.asset`<br>`High_RPAsset.asset` | Hiện đang tắt (`m_Active: 0`), hễ bật lên là: (a) thiếu `requiresIntermediateTexture = true` & check `isActiveTargetBackBuffer` → RenderGraph crash; (b) `Shader.Find("Hidden/...")` bị strip ở bản Build + `s_CopyMaterial` rò rỉ native memory không `Dispose`; (c) kế thừa `4x MSAA` vào `tempTex` gây lỗi sample `TEXTURE2D`; (d) không lọc `CameraType`/RT camera → áp VHS 2 lần lên camera quay lén TV! |
| **9** | **P0** | **`CutsceneController` kẹt `PlayerCutsceneState` vĩnh viễn + mất callback khi nối chuỗi Cutscene** | `CutsceneController.cs:29-53`<br>`BalconyCutsceneTrigger.cs:84-89` | Nếu Timeline để mặc định `WrapMode.Hold` (mặc định Unity!) hoặc thiếu asset, `director.stopped` không bao giờ nổ → kẹt `PlayerCutsceneState` mãi mãi. Trong `OnDirectorStopped`, gán `currentOnComplete = null` **SAU** `Invoke()` sẽ xóa trắng callback của Cutscene B nếu Cutscene A gọi nối tiếp (rất hay xảy ra ở chuỗi 3 Endings Hồi 3). |
| **10** | **P0** | **Lỗi Pause `Time.timeScale = 0` toàn cục + Scene/Setting Desync + `StoryHintReminder` chết sau gợi ý đầu tiên** | `MenuManager.cs:26-53`<br>`SettingMenu.cs:32-69`<br>`MainMenu.unity:7608`<br>`StoryHintReminder.cs:21,42,63`<br>`DialogueUI.cs:67-108` | (a) Mọi UI/Menu Coroutine đều dùng `WaitForSeconds`/`Time.deltaTime` → thêm Pause Menu (`timeScale = 0`) là chết cứng `MenuManager.isTransitioning` và `BookUI.isTurningPage`.<br>(b) Slider Texture trong `MainMenu.unity` khóa `maxValue = 2` → không bao giờ chọn được Full Res.<br>(c) `StoryHintReminder` dùng 1 biến `currentCount` chung không reset → sau gợi ý đầu tiên, mọi gợi ý còn lại của cả game chết sạch.<br>(d) `DialogueUI` nháy tắt box & hạ `IsDisplaying = false` giữa từng dòng của hội thoại đa dòng. |

---

## 1. PHÂN HỆ CORE FSM & PLAYER (`Core/FSM/` & `Player/` — 18 Files)

### P0 — Nghiêm trọng
1. **World Hold `[E]` bị khóa chết ở 0% & xung đột kênh Hold** (`PlayerFreeState.cs:29-61`, `PlayerSofaState.cs:23-50`):
   - `StartHoldWorld()` chạy theo `Interact` (`[E]`), nhưng `UpdateHold(player)` chỉ chạy trong nhánh `AltUse.IsPressed()` (`[R]`). Nhả `[E]` lại hủy luôn hold `[R]` và ngược lại.
   - *Hướng sửa:* Tách rõ 2 kênh `WorldHold` và `HandHold` (hoặc truyền trạng thái giữ phím tương ứng với kênh đang active vào `PlayerInteraction`), kiểm tra xem `"interactions": "Hold"` trong `InputSystem_Actions.inputactions:45` có đang thừa không.
2. **Same-Frame Execution Bleed sau `TryToInteract()`** (`PlayerFreeState.cs:29-72`, `PlayerSofaState.cs:23-62`):
   - Nếu `TryToInteract()` chuyển state (ví dụ sang `inspectState`/`sofaState`/`puzzleState`), code phía dưới trong cùng frame vẫn chạy tiếp (`StartHoldWorld()`, `[Tab]`, `[G]`). Với vật phẩm dual-interface như `FireExtinguisherItem`, bấm `[E]` nhặt lập tức kích hoạt 1 frame kéo chốt ngay dòng kế tiếp.
   - *Hướng sửa:* Cho `TryToInteract()` trả về `bool` đã tiêu thụ input, đồng thời `return;` ngay nếu `stateMachine.currentState != this`.
3. **Chết cứng khi xen ngang Sofa / Inspect / Puzzle bằng Cutscene** (`Player.cs:28-34, 84-91`, `PlayerMovement.cs:18, 69-82`, `PlayerInspectState.cs:29-42`, `PlayerPuzzleState.cs:19-28`):
   - `HandleCutsceneEnded()` luôn ép về `freeState` dù trước đó đang ngồi Sofa (`rb.isKinematic == true` → bất động vĩnh viễn vì `FixedUpdate` return sớm ở dòng 51).
   - `PlayerInspectState.Exit()` không gọi `StopInspect()` → vật phẩm lơ lửng giữa không trung và tắt Collider vĩnh viễn nếu Cutscene nhảy vào.
   - `IsSitting => rb.isKinematic` gộp cờ vật lý thành trạng thái gameplay → rất nguy hiểm khi Hồi 3 có thêm trạng thái nấp tủ/gầm giường.
   - *Hướng sửa:* Dùng biến trạng thái logic tách biệt (`isSitting`, `returnState` hoặc pushdown stack), và bắt buộc mọi state phải dọn sạch side-effect của mình trong `Exit()` (kể cả gọi callback `onForceExit` của puzzle đang mở).
4. **Coroutine Race Condition trong `PlayerInspect` làm mất Collider vật phẩm mãi mãi** (`PlayerInspect.cs:16-81`):
   - Thoát soi Item A rồi bấm soi ngay Item B khi `ReturnItem()` chưa chạy xong sẽ `StopCoroutine(moveCo)` và ghi đè `currentItemInspect`, khiến Item A không bao giờ gọi `OnEndInspect()` (treo giữa trời + tắt collider vĩnh viễn). Thiếu null-check ở `RotateCurrentItem`/`StopInspect`.
   - *Hướng sửa:* Trước khi nhận item mới, nếu đang có item cũ chưa trả xong thì snap nó về vị trí cũ + gọi `OnEndInspect()` đồng bộ ngay lập tức; chặn xoay khi đang bay tới `inspectPoint`.
5. **Memory Leak 4 Anonymous Lambda + thiếu `input.Dispose()` + thứ tự `Awake()` nguy hiểm** (`Player.cs:36-77`):
   - `OnEnable()` đăng ký 4 lambda `ctx => ...` không hủy được trong `OnDisable()`, `new PlayerInput()` không gọi `Dispose()` trong `OnDestroy()`.
   - `Awake()` gọi `stateMachine.Initialize(freeState)` (L53) **trước** khi `GetComponent<...>()` lấy `movement/look/interaction/hand/inspect` (L54-58).
   - Đăng ký `CutsceneController.Instance` trong `Start()` (không null-check) nhưng hủy trong `OnDisable()` → disable/enable lại `Player` là mất luôn listener cutscene.
   - *Hướng sửa:* Dùng named methods đăng ký/hủy đối xứng trong `OnEnable`/`OnDisable`, reset `moveInput`/`mousePosition` khi disable, gọi `input?.Dispose()` trong `OnDestroy`, cache component **trước** `stateMachine.Initialize`.
6. **`StateMachine` thiếu null-check, self-transition guard & chống Re-entrancy** (`StateMachine.cs:5-22`):
   - Nếu `currentState.Exit()` kích hoạt event gọi lồng `ChangeState(C)`, hàm ngoài tiếp tục ghi đè `currentState = B` gây hỏng FSM.
   - *Hướng sửa:* Chặn `newState == null || newState == currentState`, đóng gói `canChangeState`, bảo vệ chống chuyển trạng thái lồng nhau.
7. **Sở hữu Cursor rời rạc, `PlayerInteraction` vẫn chạy dưới UI/Inspect & Zoom bị kẹt** (`PlayerPhoneState.cs:9-13`, `PlayerInspectState.cs:36-42`, `PlayerPuzzleState.cs:9-27`, `PlayerFreeState.cs:73-81`, `PlayerCutsceneState.cs:15-26`):
   - `PlayerPhoneState.Enter()` không tự unlock Cursor; `Phone`/`Inspect`/`Puzzle` không tắt `player.interaction` (vẫn bắn raycast & hiện crosshair đè lên UI); chuyển state lúc đang giữ RMB làm kẹt `zoomFOV = 45f`.
   - *Hướng sửa:* Mỗi State phải tự chủ 100% trong `Enter()` (cursor lock, `SetZoom(false)`, `interaction.enabled`).
8. **`PlayerSofaState` gán nhầm nút `[F]` ăn mì thay vì bật đèn pin** (`PlayerSofaState.cs:29-32, 55-59`):
   - Gọi `UseCurrentItem()` (tay phải) thay vì `UseLeftHandItem()` (đèn pin tay trái), thiếu luôn `Attack` (chuột trái), và gọi `StandUpFromSofa()` trước khi kiểm tra `stateMachine.canChangeState`.
   - *Hướng sửa:* Gom logic input dùng chung giữa `Free` và `Sofa` vào lớp nền hoặc helper chung để không bao giờ lệch nút.
9. **`PlayerInteraction` Raycast xuyên tường + NRE Edit-Mode + chia cho 0 + Pseudo-Null trên Interface** (`PlayerInteraction.cs:22-23, 38, 59-94, 141-178, 195`):
   - Raycast chỉ dùng `interactableLayer` → nhặt/soi đồ xuyên tường/tủ kín.
   - `OnDrawGizmos()` không null-check `playerCamera`; `Start()` không null-check `activeCrosshair`; `HoldDuration <= 0` gây chia cho 0 (`NaN`); giữ tham chiếu `interface` (`IInteractable`, `IHoldable`, `IInspectable`) không bắt được destroyed Unity Object (`MissingReferenceException`).
   - *Hướng sửa:* Raycast với mask `(occlusionLayer | interactableLayer)` rồi kiểm tra object trúng đầu tiên có thuộc `interactableLayer` không; tách riêng `worldHoldTarget` với `activeHandHold`; kiểm tra `item is UnityEngine.Object obj && obj != null`.
10. **Xung đột Physics/Transform & Cinemachine ở `PlayerMovement` / `PlayerLook`** (`PlayerMovement.cs:49-82`, `PlayerLook.cs:36-47, 59-79`, `PlayerCutsceneState.cs:40`):
    - `PlayerMovement.Stop()` không xóa ngang `rb.linearVelocity`; `SitToSofa()` đổi `transform.position` trước khi bật `rb.isKinematic = true`.
    - `PlayerLook` gọi `transform.Rotate()` trong `Update()` lên thân có `Rigidbody` động → giật hình với PhysX interpolation; `ResetCameraTransform()` ghi đè trực tiếp `playerCamera.transform` đánh nhau với `CinemachineBrain`; `HandleZoom()` return sớm nếu `playerCamera == null` dù đang dùng `playerVirtualCamera`.
    - *Hướng sửa:* Đồng bộ xoay thân qua `Rigidbody.MoveRotation` (hoặc xoay visual pivot), bỏ reset thẳng `playerCamera.transform` mà chỉ đồng bộ `pitch`/`camPivot` và VCam Priority.
11. **Thiếu null-check & `[RequireComponent]` trong `PlayerHand` và `FlashlightItem`** (`PlayerHand.cs:17-35`, `FlashlightItem.cs:25-75`):
    - `FlashlightItem` không check null cho `StoryEventBus.Instance`, `swayComponent`, `clickSound`; `PlayerHand` chưa chặn equip trùng 1 item vào 2 tay.

### P1 — Kiến trúc & Hiệu năng
- **`ClearInteraction()` spam event mỗi frame** (`PlayerInteraction.cs:102, 106-121`): Khi nhìn vào khoảng không, `OnInteractableLost?.Invoke()` bắn 60–144 lần/giây khiến `InteractionPromptUI.Hide()` chạy thừa mỗi frame. Cần early-return nếu đã clear rồi.
- **Redundant `GetComponent` lookup** (`PlayerInteraction.cs:67-68`): `GetComponent<T>() ?? GetComponentInParent<T>()` bị thừa vì `GetComponentInParent<T>()` đã kiểm tra chính GameObject đó trước.
- **Lộ nội bộ FSM & vi phạm DIP** (`Player.cs:7-13`, `PlayerInspect.cs:16`, `FlashlightItem.cs:40`, `HeadBob.cs:12`): `Player` để `public` toàn bộ `stateMachine` và 6 state con; `StartInspect` nhận concrete `InspectableItem` thay vì `IInspectable`; `FlashlightItem` gọi thẳng `StoryEventBus.Instance`.
- **`FlashlightSway` không trả về tâm & clamp sai tay** (`FlashlightSway.cs:7-8, 19-29`): Tích lũy `currentYaw` không damping hồi tâm (quay phải xong đèn pin lệch luôn 50°), và clamp `[-10°, +50°]` cho tay phải trong khi đèn pin cầm ở **tay trái**.
- **`HeadBob` & Gamepad Look phụ thuộc FPS** (`HeadBob.cs:31-55`, `PlayerLook.cs:38, 43`): `HeadBob` kiểm tra `moveInput` thay vì vận tốc thực + grounded (đâm đầu vào tường vẫn lắc đầu); stick gamepad chưa nhân `Time.deltaTime`; Lerp chưa dùng exponential damping `1 - Mathf.Exp(-k * dt)`.

### P2 — Clean Code
- Code chết: `EntityState.stateTimer`, `PlayerMovement.groundCheckPoint/OnFootstepTaken`, `PlayerHand.AltUseCurrentItem()`, `using System.Net/Xml.Serialization`, `PlayerInteraction.Awake()` rỗng.
- Đặt tên gây hiểu nhầm: `Player.mousePosition` thực chất lưu pointer delta; `PlayerState` nên là `abstract`; `FlashlightItem.OnDrop` đẩy `+0.2f` cố định dễ xuyên tường.

---

## 2. PHÂN HỆ TƯƠNG TÁC (`Interaction/` — 25 Files)

### P0 — Nghiêm trọng
1. **Thả đồ giữa lúc đang ăn/uống dịch chuyển ra gốc `(0,0,0)`** (`NoodleBowlController.cs:266-337`, `SodaCanItem.cs:43-95`, `HoldableItemBase.cs:76-85`):
   - Cả 2 không override `OnDrop()`. Bấm `[G]` hoặc nhặt đồ khác trong lúc `EatBiteRoutine`/`SipRoutine` đang lerp `localPosition` làm `parent = null` → vật phẩm bay về `(0.05, -0.04, -0.12)` ngoài bản đồ.
   - *Hướng sửa:* Chặn drop/swap khi đang ăn (contract `CanDrop`), hoặc override `OnDrop`/`OnPlace`/`OnDisable` để dừng coroutine, tắt audio loop và reset cờ trạng thái.
2. **Race condition khóa cứng `StoryFlag.NoodleCooked` (Soft-lock Hồi 1)** (`NoodleBowlController.cs:73-85, 153-155, 229-236, 299-314`):
   - `NoodleCooked` **chỉ** bật trong `OnPlace` khi đã là `HalfEaten`: thả bằng `[G]` thay vì đặt lên `ItemSocket` sẽ không bao giờ mở được `BalconyDoor`. Đặt lên socket đúng lúc đang chạy animation Miếng 2 thì `currentState` chưa sang `HalfEaten` → cũng khóa vĩnh viễn!
   - *Hướng sửa:* Tách điều kiện kích hoạt `NoodleCooked` khỏi `ItemSocket.OnPlace`, chặn `OnPlace` khi `isEating == true`, đồng bộ điều kiện `InteractionPrompt` với `Interact()`.
3. **`ItemSocket` không giải phóng `currentItem` & thiếu guard `if (HasItem)`** (`ItemSocket.cs:10-33`, `HoldableItemBase.cs:46-60`):
   - `OnItemRemoved` chưa bao giờ được gọi; nhấc đồ ra khỏi socket để lại `HasItem == true` vĩnh viễn → mất Prompt trên bếp, đặt chồng được nhiều đồ vào 1 socket, và cheat `FuseBoxPuzzle` bằng 1 cầu chì duy nhất.
   - *Hướng sửa:* Liên kết hai chiều sạch giữa socket và `IPlaceable` để `OnEquip()` giải phóng socket cũ & bắn `OnItemRemoved`; chặn `if (HasItem) return;` trong `ItemSocket.Interact()`.
4. **`CookingPotItem` mất Collider vĩnh viễn sau khi rót nước sôi** (`CookingPotItem.cs:62-70`, `NoodleBowlController.cs:177-203`):
   - `DetachForPouring()` tắt `col.enabled = false`, nhưng cuối `PourWaterRoutine()` không bao giờ bật lại → nồi biến thành bóng ma không thể nhặt lại.
   - *Hướng sửa:* Thêm hàm đối xứng `FinishPouring()` bật lại collider và kiểm tra `pourPoint`/`potRestPoint != null` trước khi vào `NoodleState.PouringWater`.
5. **`UIPanelInteractable` & `BookInteract` khóa cứng `puzzleState` khi `blurVolume == null` & phá Cutscene/Sofa** (`UIPanelInteractable.cs:19-52`, `BookInteract.cs:18-47`):
   - Gọi `ChangeState(puzzleState)` trước khi chạm `blurVolume.weight = 1f` (NRE), và trong `ClosePanel()` chạm `blurVolume.weight = 0f` trước khi trả về `freeState` → kẹt cứng mãi mãi! Thiếu `OnDisable()` cleanup, và `ClosePanel()` luôn ép về `freeState` dù đang ở Sofa hay Cutscene.
6. **Ném đồ xuyên tường/sàn & sai Scale khi reparent** (`FireExtinguisherItem.cs:142-144`, `HoldableItemBase.cs:35, 62-85`):
   - `FireExtinguisherItem` dịch `transform.position += throwDirection * 0.5f` không raycast → ném xuyên tường toilet làm mất vũ khí True Ending. `HoldableItemBase.OnDrop` không reset vận tốc và không kiểm tra va chạm trước khi thêm lực ném `5f`.
   - *Hướng sửa:* Dùng `Physics.SphereCast` kẹp vị trí thả an toàn trước mặt, reset velocity và bật `ContinuousDynamic` khi ném đồ quan trọng.
7. **`ElectricStoveController` thiếu `OnDisable()` khóa nồi vĩnh viễn & đun nước khi mất điện** (`ElectricStoveController.cs:24-78`):
   - Nếu bị disable giữa lúc đang đun `7.5s` (hoặc `fireFlameVFX == null` ngay sau khi tắt `potCol`), nồi bị tắt collider mãi mãi. Ngoài ra bếp **điện** không kiểm tra `PowerOutageOccurred`!
8. **`NoodleBowlController` bẫy sự kiện & `PowerRestored` khi đang cầm trên tay** (`NoodleBowlController.cs:82, 87-111, 218-227, 304-312`):
   - Không kiểm tra `HasFlag(PowerRestored)` trong handler; nếu người chơi vẫn cầm cốc mì lúc có điện lại thì mì hóa `EmptyByStalker` ngay trên tay; thiếu kiểm tra bounds/null cho `biteProgressMeshes[0]` và `StoryEventBus.Instance`.
9. **`WaterSinkInteractable` hứng nước từ xa** (`WaterSinkInteractable.cs:35-67`):
   - Bấm `[E]` rồi vứt nồi hoặc chạy sang phòng khác, 2s sau nồi vẫn tự đầy nước (hoặc NRE nếu nồi bị hủy).
10. **`WardrobeDoorInteractable` ghi đè X/Z Rotation & `BalconyDoor` fail-open** (`WardrobeDoorInteractable.cs:62-79`, `BalconyDoor.cs:66-67, 99-129`):
    - Cửa tủ áo dùng `Quaternion.Euler(0, targetAngleY, 0)` tuyệt đối thay vì nhân từ `closedRotation` (dễ làm gập ngang cửa Blender có X=-90°). `BalconyDoor` dùng `StoryEventBus.Instance == null || ...` (fail-open bỏ qua điều kiện) và bật lại `doorBlockerCollider` dù người chơi đang đứng giữa khe cửa.
11. **`FireExtinguisherItem` phát đôi tiếng rút chốt + kẹt cần bóp + thiếu cờ `FireExtinguisherAcquired`** (`FireExtinguisherItem.cs:50-184`):
    - `OnHoldStart` và `PullSafetyPin` cùng gọi `pullPinAudioSource.Play()`, `OnHoldCancel` không tắt; `OnDrop` tắt `this.enabled = false` làm `triggerLever` kẹt ở tư thế bóp; chưa từng bắn `StoryFlag.FireExtinguisherAcquired`.
12. **`SuitcaseInteractable`, `InspectableItem`, `Sofa`, `CookingPotItem`, `TVRemoteInteractable`, `BrokenKettleInteractable`, `Door` thiếu null-check & guard** (`SuitcaseInteractable.cs:42-64`, `InspectableItem.cs:15-46`, `Sofa.cs:8-14`, `CookingPotItem.cs:18,76`, `TVRemoteInteractable.cs:7,13`, `BrokenKettleInteractable.cs:26-38`, `Door.cs:26`).

### P1 — Kiến trúc (SOLID) & Hiệu năng
- **Vi phạm SRP nghiêm trọng — God Class `NoodleBowlController` (338 dòng, 6 trách nhiệm):** Vừa xử lý cầm nắm, vừa FSM 6 trạng thái, vừa animate hộ `CookingPotItem`, vừa animate ăn, vừa bật tắt 10 mesh/VFX/SFX, vừa điều khiển cốt truyện + cốc nước lạ không liên quan.
- **GC Alloc mỗi frame trong `InteractionPrompt`:** `HoldableItemBase.cs:28`, `CookingPotItem.cs:39`, `TestPlaceableItem.cs:15` dùng `$"[E] Pick Up {itemName}"` trong getter gọi ở `Update()` → cấp phát 60–144 chuỗi/giây trên Heap dù `PlayerInteraction` đã có check `prompt != lastPrompt`. *Hướng sửa:* Cache chuỗi sẵn trong `Awake()` hoặc khi trạng thái đổi.
- **Vi phạm ISP:** `IHoldable` ép mọi đồ cầm đều phải có `OnUse()` + `OnSway()`, `HoldableItemBase` ép mọi đồ cầm đều là `IPlaceable` (`placeableID = "DefaultID"`).
- **Vi phạm DIP & OCP:** Mọi `IInteractable` phụ thuộc trực tiếp vào `Player` God-hub (`player.hand`, `player.stateMachine`, `player.movement`, `player.inspect`) và `StoryEventBus.Instance`; `BalconyDoor` hardcode đúng 2 cờ thay vì mảng/strategy điều kiện.
- **`Update()` thừa & Lerp sai tốc độ:** `BookInteract`/`UIPanelInteractable` chạy `Update()` mỗi frame kể cả khi đóng; `Door`/`BalconyDoor` đảo chiều giữa chừng mất đủ 100% thời gian thay vì tỷ lệ theo góc còn lại.

### P2 — Clean Code & DRY
- **Trùng lặp DRY lớn:** 3 script cửa (`Door`, `BalconyDoor`, `WardrobeDoorInteractable`), 2 panel UI (`BookInteract`, `UIPanelInteractable`), 2 đồ ăn uống (`NoodleBowlController`, `SodaCanItem`), 2 đồ cầm ngoài base (`FireExtinguisherItem`, `TestPlaceableItem`).
- **Code chết / prototype:** `IAltUsable.cs` (0 class implement), `TestPlaceableItem.cs` nằm trong thư mục production, `NoodleBowlController.maxAct1Bites`/`stateChangedFrame`/`HoldDuration`/`ActionPrompt`.

---

## 3. PHÂN HỆ PUZZLES & MINIGAME 2D (`Puzzles/` — 17 Files)

### P0 — Nghiêm trọng
1. **`RoomEscapeMinigame` kẹt Camera/Cursor & 2D/3D cùng nhận phím khi Cutscene xen ngang** (`RoomEscapeMinigame.cs:71-76, 100-135, 161-187`):
   - Không có `OnDisable()` hạ `pcMonitorVCam.Priority` và tắt `minigame2DCamera`. Cutscene xen vào đẩy Player về `freeState` trong khi `RoomEscapeMinigame` vẫn ở `Playing2D` → kẹt góc nhìn màn hình CRT và cả 2 nhân vật 3D/2D cùng đi bằng WASD.
   - `LaunchRoomEscapeApp()` không kiểm tra trạng thái/đã giải xong và tự khóa Cursor ngược với `PlayerPuzzleState`. `ExitPC()` không xóa `currentPlayer`, không dừng `ExitPCAfterCompleted()`.
2. **`FuseBoxPuzzle` soft-lock không lối thoát & thứ tự tháo cầu chì** (`FuseBoxPuzzle.cs:74-79, 121-128, 220-244`, `FuseBoxMinigameUI.cs:36-57`):
   - Vào màn hình gạt 5 cầu dao là **không có phím/nút thoát** giữa chừng.
   - Nếu cắm cầu chì mới trước khi gọi `TakeOffFuses()`, `col.enabled = false` ở L235 khóa hộp cầu dao vĩnh viễn. Và do cả 2 cầu chì trong `SampleScene` cùng dùng `placeableID: "Fuse"` + lỗi `ItemSocket`, chỉ cần **1 cầu chì** là ăn gian qua màn.
3. **Bắn sai / bắn lặp `StoryFlag`** (`SafeKeypadPuzzle.cs:72-80` + `SampleScene.unity:31564-31565`, `RoomEscapeMinigame.cs:161-171`, `FuseItem.cs:9-17`):
   - `SafeKeypadPuzzle` trong Scene đang cấu hình `flagToTriggerOnSolve = 0` (`GameStarted`) thay vì `BathroomSafeOpened` (index 30)!
   - `RoomEscapeMinigame.EvaluatePuzzle()` thiếu `if (IsSolved) return;` trước khi bắn `BathroomSafeRevealed` & chạy coroutine thoát.
   - `FuseItem.Interact()` bắn `SetFlag` lặp lại mỗi lần vứt ra nhặt lại hoặc kể cả khi đang cầm.
4. **Execution-Order Race Condition trong `FuseBoxPuzzle`, `Minigame2DTaskItem` & `SafeContents`** (`FuseBoxPuzzle.cs:66-72`, `Minigame2DTaskItem.cs:48-57, 88-101`, `SafeContents.cs:9-33`):
   - `FuseBoxPuzzle.OnEnable()` gọi `StoryEventBus.Instance` không null-check (dễ NRE nếu chạy trước `StoryEventBus.Awake()`).
   - `Minigame2DTaskItem.Awake()` chỉ chạy lần đầu khi `minigame2DWorldRoot.SetActive(true)` → gọi `ResetTask()` ghi đè trạng thái unlock mà `RoomEscapeMinigame.Start()` đã set! Nếu gọi `ResetPuzzle()` trước khi bật PC lần đầu sẽ nổ NRE tại `col.enabled = true` và đẩy vật phẩm về `(0,0,0)`.
   - `SafeContents` tắt đồ trong `Start()` gây vòng đời `Awake -> OnEnable -> OnDisable` thừa cho đồ trong két (và sẽ giấu lại đồ nếu sau này load save đã mở két).
5. **`Minigame2DPlayer` leak `PlayerInput` + `OverlapCircle` mù mục tiêu + NRE optional `animator`** (`Minigame2DPlayer.cs:16, 25-62, 73-97`):
   - Tạo `new PlayerInput()` thứ 2 không bao giờ `Dispose()`.
   - `Physics2D.OverlapCircle` chỉ trả về **1 collider bất kỳ** — nếu task chưa mở khóa (`finalMirrorTask`) nằm gần hơn thì nó che mất hoàn toàn task hợp lệ bên cạnh!
   - Comment ghi `animator` là `(Tùy chọn)` nhưng dòng 56 gọi `animator.SetBool(...)` không null-check.
6. **Lỗi hiển thị/đồng bộ trên `SafeKeypadUI`, `BreakerLeverUI` & `Minigame2DTodoUI`**:
   - `SafeKeypadUI.cs:128-134`: `HandleCoroutine()` quên tắt `ledRed.sprite = ledOffSprite` → đèn đỏ sáng kẹt mãi kể cả lúc mở két thành công (`"OPEN"`). `SafeKeypadPuzzle.ResetPuzzle()` bị gắn cho nút Clear `[X]` và không chặn `IsSolved` → bấm Clear trong 1.5s đợi đóng sẽ xóa mất chữ `"OPEN"`.
   - `BreakerLeverUI.cs:115-133`: `Routine_PunchScale` dùng dấu **`+`** thay vì **`*`** (`originalScale + Vector3(1.2, 1.2, 0)` → phình gấp **2.2 lần**!), và ở cần gạt thứ 5 panel bị `SetActive(false)` ngay trong frame làm chết coroutine và cụt tiếng snap.
   - `Minigame2DTodoUI.cs:54-55`: Không kiểm tra `finalTask.IsCompleted` → mục tiêu cuối không bao giờ hiện dấu gạch `[x]`.
7. **Sequence-break Két sắt Toilet & thiếu null-check dày đặc** (`BathroomMirrorSafe.cs:34-65`, `SafeKeypadPuzzle.cs:26-32`, `BasePuzzle.cs:31`):
   - `SafeKeypadPuzzle.Interact()` không kiểm tra `BathroomSafeRevealed` (bắn raycast xiên mép gương vẫn mở được két trước khi chơi PC). `BasePuzzle.CompletePuzzle()` quên null-check `StoryEventBus.Instance` ở dòng 31.

### P1 — Kiến trúc & Hiệu năng
- **Vi phạm LSP trên toàn bộ `BasePuzzle.ResetPuzzle()`:** `FuseBoxPuzzle` để trống `// TODO`, `SafeKeypadPuzzle` biến thành nút Clear input, `RoomEscapeMinigame` không reset `IsSolved`, không thoát PC và không gọi `Minigame2DPlayer.ResetPlayer()`.
- **Thứ tự Event sai trong `BasePuzzle.CompletePuzzle()`** (`BasePuzzle.cs:20-33`): Bắn `RaisePuzzleSolved()` **trước** khi `SetFlag(...)` → subscriber kiểm tra `HasFlag` nhận kết quả `false` cũ.
- **Lỗi toán học animation:** `FuseBoxPuzzle.BreakerSwitch()` (L189-200) nhảy tức thời về `75°` ở mốc `t = 0.75` thay vì bật nảy mượt; `SafeKeypadPuzzle.cs:11` dùng `openRotation = Quaternion.Euler(0, -95, 0)` tuyệt đối (dễ xoay cánh két xuyên tường nếu pivot có góc gốc).
- **GC Alloc ngầm trong `Minigame2DTodoUI` & `Minigame2DPlayer`:** Dù tạo `StringBuilder` để né GC, `Minigame2DTodoUI.cs:46-55` vẫn dùng `foreach` trên `IReadOnlyList<T>` (gây **Boxing enumerator** trên Heap!) và dùng toán tử `+` nối chuỗi bên trong `sb.AppendLine(...)`. `Minigame2DPlayer.cs:56` hash chuỗi `"IsMoving"` mỗi frame.

### P2 — Hợp đồng `PhoneChargingPuzzle.cs` & Dọn dẹp
- **Lỗ hổng chuẩn bị cho `PhoneChargingPuzzle.cs`:** Thiếu cờ `StoryFlag` riêng cho việc đã nhặt dây sạc (`PhoneChargerFound` — nhớ khai báo **ở cuối cùng** `StoryFlag.cs` để không lệch index trong `SampleScene`!), `PF_PhoneCharger_3D.prefab` chưa gắn script pickup, và `PhoneCharging_Panel.prefab` có `ChargingStatusText ("CHARGING... 0%")` nên logic cần thêm event tiến trình sạc `Action<float>`.
- **Magic numbers & nhỏ lẻ:** `SafeKeypadPuzzle`/`SafeKeypadUI` hardcode độ dài mã `4` thay vì `correctCode.Length`; cả 3 puzzle trong Scene cùng để `puzzleID = "DefaultPuzzle"`; `BathroomMirrorSafe` thiếu tiền tố `"[E] "`; `SafeKeypadUI` hiện `"ERRR"` (thừa 1 chữ R); `BreakerLeverUI.LookLever()` sai chính tả; 2 task trong `SampleScene` bị trùng mô tả `"Pick up dirty clothes"`.

---

## 4. PHÂN HỆ STORY, DATA & CUTSCENES (`Story/`, `Data/`, `Cutscenes/` — 10 Files)

### P0 — Nghiêm trọng
1. **Interface-Typed Singleton "Zombie" hủy cả `GameManager` & `Timeline` khi Reload Scene** (`StoryEventBus.cs:7, 17-25`, `CutsceneController.cs:8, 21-27`) — *(Xem Top 10 #1)*.
2. **Race Condition khởi tạo `Awake`/`OnEnable`/`Start`** (`StoryEventBus.cs`, `CutsceneController.cs`, `StoryHintReminder.cs:23-26`, `StoryTrigger.cs:39-48`): Không có `[DefaultExecutionOrder]` hay Composition Root, buộc các script khác phải dùng mẹo `yield return null` hoặc đăng ký trùng cả `OnEnable` lẫn `Start`.
3. **`StoryEventBus.SetFlag()` bắn trùng lặp & đảo nghĩa khi truyền `false`** (`StoryEventBus.cs:32-41`, `IStoryEventService.cs:5`): Bỏ qua giá trị `bool` trả về từ `HashSet.Add/Remove` và không truyền `bool value` trong sự kiện → nên đổi contract sang `Action<StoryFlag, bool>` và chỉ phát khi tập cờ thực sự thay đổi.
4. **`CutsceneController` kẹt `PlayerCutsceneState` vĩnh viễn + lỗi Re-entrancy mất Callback** (`CutsceneController.cs:29-53`): Thiếu kiểm tra `playableAsset != null`, `isActiveAndEnabled`, `WrapMode == None` và `OnDisable`/`OnDestroy` teardown; `currentOnComplete = null;` nằm **sau** `Invoke()` sẽ xóa trắng callback của cutscene nối tiếp.
5. **`BalconyCutsceneTrigger` khóa cứng `hasTriggered = true` trước khi chắc chắn phát thành công** (`BalconyCutsceneTrigger.cs:84-89`): Nếu `CutsceneController` đang bận hoặc thiếu tham chiếu, `hasTriggered` vẫn thành `true` → `SeenStrangerInRain` không bao giờ bật (soft-lock toàn bộ Hồi 2).
6. **`StoryHintReminder` chết sạch sau gợi ý đầu tiên** (`StoryHintReminder.cs:15, 21, 42, 55, 63`): `currentCount` là 1 biến duy nhất dùng chung cho mọi hint, không bao giờ reset, và bỏ qua luôn `hint.maxRemindCount`.
7. **`StoryFlag` thiếu `None = 0`** (`StoryFlag.cs:1-5`): Khiến mọi field Inspector mới mặc định thành `GameStarted` (đã gây bug thực tế ở `SafeKeypadPuzzle`).

### P1 — Kiến trúc, Hiệu năng & Save/Load
- **DIP chỉ có trên giấy & Split-Brain Wiring:** Không 1 class tiêu dùng nào dùng `IStoryEventService`/`ICutsceneService` — mọi nơi gọi thẳng `.Instance`, riêng `DialogueUI` và `PhoneSMSUI` kéo `[SerializeField] StoryEventBus` riêng (nguy cơ trỏ vào 2 instance khác nhau). `BalconyCutsceneTrigger` lặp lại logic 2 cờ cố định của `BalconyDoor`.
- **`SMSData` lộ `List<SMSMessage>` có thể bị sửa ở Runtime** (`SMSData.cs:33-34`): Có thể làm hỏng vĩnh viễn file `.asset` trong Editor. Nên trả về `IReadOnlyList<SMSMessage>`.
- **`DialogueData.GetLine(index)` thiếu kiểm tra biên/null** (`DialogueData.cs:12-14`): Ném ngoại lệ giữa `DialogueUI` có thể khóa `isShowingImportant = true` vĩnh viễn.
- **`StoryHintReminder` không hủy timer khi hoàn thành sớm & vẫn đếm khi đang chơi PC/Cutscene** (`StoryHintReminder.cs:20, 34-65`).
- **`StoryTrigger` cấp phát Coroutine `IEnumerator Start()` trên mọi trigger dù `triggerOnStart == false`**, chồng chéo coroutine khi `triggerOnce == false`, và dùng `smsDelay = 3.5f` cố định thay vì nối sự kiện hết hội thoại (`StoryTrigger.cs:27, 39-48, 86, 104`).
- **`BalconyCutsceneTrigger` để lại Phantom Crosshair** sau khi đã kích hoạt vì không tắt Collider; `CutsceneController.defaultDirector` là code chết và `impulseSource` đang `null` trong `SampleScene`.

### P2 — Sẵn sàng Save/Load cho Hồi 3 & 3 Endings
- `IStoryEventService` hiện **chưa có API Snapshot / Reset / Silent Restore (`LoadFlags`)**: Nếu sau này Load Game mà gọi lại `SetFlag(flag, true)` từng cờ, toàn bộ side-effect 1 lần (hất đổ cốc nước, nổ cầu dao, thoại phản ứng) sẽ chạy loạn xạ!
- `StoryFlag` chưa gán số nguyên cố định (explicit integer IDs) và có 3 cờ thừa/sai chính tả chưa từng dùng: `CompletedTask1`, `CompletedTask2`, `FindHidenSafe`.
- `StoryTrigger.hasTriggered` & `BalconyCutsceneTrigger.hasTriggered` không đồng bộ từ `StoryFlag`, `SMSData` thiếu `conversationID`.

---

## 5. PHÂN HỆ ENVIRONMENT & URP VHS (`Environment/` + `VHSPostProcessFeature.cs` — 6 Files)

### P0 — Nghiêm trọng
1. **`VHSPostProcessFeature.cs` — 4 lỗi chí mạng trên Unity 6 URP 17.5 RenderGraph** (`VHSPostProcessFeature.cs:15-137`):
   - **BackBuffer Read Crash:** Không set `requiresIntermediateTexture = true`, không kiểm tra `resourceData.isActiveTargetBackBuffer` ở `AfterRenderingPostProcessing`.
   - **Build Stripping + Native Material Leak:** `Shader.Find("Hidden/Universal Render Pipeline/Blit")` không nằm trong `AlwaysIncludedShaders`, `s_CopyMaterial` không bao giờ `CoreUtils.Destroy` trong `Dispose(bool)`. *Hướng sửa:* Bỏ hẳn `s_CopyMaterial`, dùng `RenderGraphUtils.AddBlitPass` hoặc ghi 1 pass thẳng sang `tempTex` rồi gán `resourceData.cameraColor = tempTex` (giảm 50% băng thông copy full-screen!).
   - **4x MSAA Mismatch:** `High_RPAsset`/`Ultra_RPAsset` bật 4x MSAA → phải ép `descriptor.msaaSamples = MSAASamples.None; descriptor.bindTextureMS = false;` và sửa shader tính UV theo `_BlitScaleBias`.
   - **Double-VHS trên Camera Quay Lén:** `AddRenderPasses` không lọc `CameraType.Game` và `targetTexture == null` → camera ẩn trên TV bị áp VHS 1 lần rồi Main Camera áp VHS thêm lần nữa! Ngoài ra xóa nhánh `#else` chết.
2. **`TVController` nổ NRE chắc chắn khi `PowerRestored` + rò rỉ giải mã `VideoPlayer` + `hiddenWallCamera` chạy vĩnh viễn** (`TVController.cs:55-129`, `SampleScene.unity:243887-243947`):
   - `hiddenWallCamera` và `tvStaticAudio` hiện là `null` trong Scene nhưng L124/L127 gọi thẳng không null-check → chặt đứt `StoryEventBus`! `StopCoroutine(glowRoutine)` ở L103 cũng không null-check.
   - Tắt TV chỉ mute tiếng mà không `Pause()`/`Stop()` `VideoPlayer` → tiếp tục giải mã 720p ngầm đến hết clip (`m_Looping = 0`).
   - Bật `hiddenWallCamera` ở Hồi 2 không bao giờ tắt (và không bật lại `DynamicScreenGlowRoutine`) → tốn gấp đôi chi phí render 3D cả game dù đang ở phòng khác! *Hướng sửa:* Chỉ bật/render `hiddenWallCamera` theo tầm nhìn/khoảng cách hoặc gọi `camera.Render()` ở 15–20 FPS (vừa tiết kiệm GPU vừa đúng chất CCTV cũ!).
3. **`PowerOutageManager` Coroutine Race & không hủy trên `OnDisable`** (`PowerOutageManager.cs:28-88`):
   - Không lưu `Coroutine` handle, không có cờ `isPowerOut` chống lặp, đăng ký trong `Start()` mà chỉ hủy trong `OnDestroy()` (nếu đang tắt mà nổ event → crash `StartCoroutine`).
4. **`ThunderEffect` Leak `VolumeProfile` + ghi đè ánh sáng/âm lượng Hồi 3 + nguy cơ `NaN` + sai `CinemachineExternalImpulseListener`** (`ThunderEffect.cs:22-249`, `SampleScene.unity:86693`):
   - Truy cập `postProcessVolume.profile` (thay vì tạo 1 `Volume` sấm riêng có trọng số `weight 0->1->0`) tạo bản sao `VolumeProfile` không bao giờ `Destroy` và ghi đè `ambientLight`/`rainVolume`/`postExposure` về giá trị Hồi 1 (phá hỏng cảnh **Trời Sáng True Ending** và cài đặt âm lượng của người chơi!).
   - Chia cho `flashDuration`/`duckLeadTime` không có `[Min(0.01f)]` dễ sinh `NaN` làm đen trắng màn hình HDR Bloom.
   - Main Camera đang gắn `CinemachineExternalImpulseListener` cạnh `CinemachineBrain` thay vì gắn `CinemachineImpulseListener` trên từng VCam gameplay (khiến màn hình PC 2D CRT cũng bị rung theo).

### P1 — Hiệu năng & Kiến trúc
- **`RoomLightShadowOptimizer.cs:119-201` (4 lỗi thực chiến trong `SampleScene`):**
  1. **Đèn đường cướp slot bóng của phòng tắm:** `normalizedSqrScore = sqrDist / sqrMaxDist` với `Streetlamp` (`12.2m`) vs `Bathroom` (`5.5m`) khiến ở khoảng cách 5m ngoài phố thắng 2.5m ngay trong phòng tắm! Cần tính điểm có ưu tiên phòng/frustum + khoảng cách thực.
  2. **Thiếu Hysteresis:** Bật/tắt `LightShadows.Soft`/`None` cứng mỗi `0.15s` không có biên trễ và không fade `shadowStrength` → giật bóng & repack `1024px` shadow atlas liên tục.
  3. **Chớp mất bóng 150ms khi có điện lại:** `PowerOutageManager.RestoreApartmentPower()` bật lại 10 đèn mà không gọi `RoomLightShadowOptimizer` cập nhật ngay lập tức.
  4. **Fallback `FindAnyObjectByType<Camera>()` nguy hiểm:** Có thể khóa nhầm vào `hiddenWallCamera` của TV!
- **`PowerOutageManager` làm tàng hình mesh bóng đèn 3D** (`PowerOutageManager.cs:67`): Tắt `renderer.enabled = false` làm biến mất hẳn bóng đèn khi rọi đèn pin (nên đổi `_EmissionColor` bằng `MaterialPropertyBlock`), và `glassSpillAudio` (L16) đang là code chết.
- **`ThunderEffect` cấp phát `new WaitForSeconds` mỗi tia sét, `FindAnyObjectByType<Volume>`, và đèn fill 25m xuyên tường:** Sấm chớp sẽ chiếu sáng rực cả bên trong **Hốc Tường Bí Mật không cửa sổ** ở Hồi 3 nếu không nhân trọng số theo vùng phòng (Zone).
- **`MenuTVFlicker.cs:54` phụ thuộc hoàn toàn FPS:** `Random.value < 0.05f` trong `Update()` chớp ~1.5 lần/giây ở 30 FPS nhưng thành **12 lần/giây loạn xạ ở 240 FPS** (và dùng `Time.time` nên đông cứng nếu `timeScale = 0`).

### P2 — Khả năng mở rộng cho Hồi 3 & Clean Code
- `PowerOutageManager` mới chỉ có 1 mảng `apartmentLights[]` phẳng — Hồi 3 cần tách mạch điện Căn hộ vs Hành lang chung cư vs Hốc tường bí mật.
- `TVController.cs:72` kiểm tra mất điện bằng `HasFlag(PowerOutageOccurred) && !HasFlag(PowerRestored)` sẽ gãy nếu Hồi 3 có đợt cúp điện lần 2.
- `MenuTVFlicker.cs` dùng biến tiếng Việt (`denTivi`, `doSangGoc`, `tiLeSutDien`); tên file `VHSPostProcessFeature.cs` lệch tên class `VHSRendererFeature`.

---

## 6. PHÂN HỆ UI & MENU (`UI/` & `Menu/` — 12 Files)

### P0 — Nghiêm trọng
1. **`DialogueUI` nháy tắt hộp thoại & thủng khiên `isShowingImportant` giữa các dòng + lỗi Rich Text** (`DialogueUI.cs:27-120`):
   - `TypeTextRoutine` tắt `dialogueBox` và đặt `IsDisplaying = false` ở cuối **mỗi dòng** (L90-91) ngay cả giữa hội thoại nhiều dòng → mở khe hở cho thoại phụ đè chết thoại quan trọng. Không reset cờ trong `OnDisable()`. Đếm `fullMessage.Length` thay vì `textInfo.characterCount` làm lỗi tag `<color>`/`<b>`.
2. **`PhoneSMSUI` giết hội thoại song song + lệch `unreadCount` + thiếu liên hệ `Police113` + tranh chấp `blurVolume`** (`PhoneSMSUI.cs:15, 38-42, 67-212`):
   - Dùng duy nhất 1 `conversationCoroutine`: tin nhắn từ liên hệ B lập tức `StopCoroutine` giết chết tin nhắn đang chờ của liên hệ A!
   - `unreadCount` gộp chung toàn cục và xóa sạch ngay khi mới mở danh bạ; không có nút/luồng cho `SMSSender.Police113`; tự cuộn xuống đáy ngay cả khi tin đến ở hội thoại nền khác; tranh chấp `blurVolume.weight` với 4 script khác.
3. **`BookUI` kẹt `isTurningPage = true` mãi mãi khi đóng/disable giữa lúc lật trang** (`BookUI.cs:28, 60-121`):
   - Đóng sách hoặc tắt GameObject lúc đang lật trang không dừng coroutine & không snap góc trang về trạng thái sạch → mở lại không lật được nữa.
4. **`IDCard_Draggable` & `UISwipeDetector` lệch theo độ phân giải / CanvasScaler & xung đột chuột phải** (`IDCard_Draggable.cs:13-21`, `UISwipeDetector.cs:7-36`):
   - `IDCard_Draggable` chia `eventData.delta / canvas.scaleFactor` dễ sai trên nested Canvas hoặc parent có scale, hardcode `+230f`, không lọc chuột trái.
   - `UISwipeDetector` so sánh `50px` thô theo pixel màn hình (nhạy gấp 3 lần trên màn 4K so với 720p), không lọc `InputButton.Left` (xung đột với nút đóng RMB của `BookInteract`), không lọc kéo dọc.
5. **`MenuManager` NRE `currentPage` khóa chết toàn bộ Menu + chết ở `Time.timeScale = 0` + chưa có Scene Loader** (`MenuManager.cs:26-53`):
   - `currentPage` chưa gán trong `Awake()` (bấm Back trước sẽ NRE sau khi đã khóa `isTransitioning = true` → chết cứng Menu); dùng `WaitForSeconds` chết cứng nếu quay về từ Pause; chưa có `LoadSceneAsync`.
6. **`SettingMenu` lệch giới hạn Slider trong `MainMenu.unity` + chưa lưu `PlayerPrefs`** (`SettingMenu.cs:13, 32-69`, `MainMenu.unity:7608, 7747, 13141`):
   - Slider Texture ở `MainMenu` đặt `m_MaxValue = 2` trong khi code cần `[0..3]` → không bao giờ chọn được **Full Res**! `QualitySettings.names[qualityIndex]` thiếu `Mathf.Clamp`; `Start()` không đồng bộ vị trí slider/toggle với thiết lập thực; không lưu settings giữa các Scene/phiên chơi.
7. **`UIMenuMover` kẹt mũi tên hover khi chuyển Panel** (`UIMenuMover.cs:12-20`): Tắt `mainPanel` lúc con trỏ đang hover không kích hoạt `OnPointerExit`, thiếu `OnDisable()` tắt `arrow`.
8. **`TodoListUI` là vỏ rỗng 100%** (`TodoListUI.cs:1, 46-86`) và **`NotificationBannerUI`/`ProgressBarUI`/`InteractionPromptUI`** thiếu `OnDisable()` reset & null-check.

### P1 — Kiến trúc & Hiệu năng UI
- **1 Root Canvas khổng lồ trong `SampleScene.unity` (`Canvas 86132378`):** Mọi HUD, ProgressBar, Dialogue, Banner, Phone, Book, Puzzle nằm chung 1 Canvas → mỗi frame cập nhật thanh progress, lật trang sách, trượt điện thoại hay spam `InteractionPromptUI.Hide()` đều ép rebuild toàn bộ UI. *Hướng sửa:* Tách thành các **Sub-Canvas** độc lập (Static HUD / Dynamic HUD / Phone / Book / Dialogue / Puzzles).
- **`PhoneSMSUI` không dùng Pooling & gọi `Canvas.ForceUpdateCanvases()`** (`PhoneSMSUI.cs:158-210`): `Instantiate` + `GetComponentInChildren` mỗi tin nhắn, duyệt O(N) `SetActive` mọi bong bóng khi đổi người chat, và gọi `Canvas.ForceUpdateCanvases()` ép rebuild toàn scene.
- **GC Alloc từ Coroutine & String UI:** `DialogueUI.cs:84` tạo `new WaitForSeconds(typeSpeed)` cho **từng ký tự** (200 ký tự = 200 object trên Heap!); `PhoneSMSUI` gọi `enum.ToString()` nhiều lần + closure `WaitUntil`; `SettingMenu` tạo `$"Fps: {fps}"` mỗi 0.5s; `SettingMenu.QualityContronller` đổi URP asset đồng bộ ngay khi kéo slider gây khựng frame.

---

## 7. KIỂM ĐỊNH QUY TẮC 100% TIẾNG ANH TRONG GAME (`GEMINI.md` Rule #5)

Danh sách đầy đủ các vị trí còn sót tiếng Việt hoặc lỗi chính tả tiếng Anh hiển thị trực tiếp lên màn hình người chơi:

| Vị trí | Nội dung hiện tại | Cần xử lý |
| :--- | :--- | :--- |
| `Assets/_Project/Scripts/Interaction/WardrobeDoorInteractable.cs:31` | `"E: Đóng tủ"` / `"E: Mở tủ"` | Đổi sang `"[E] Close Wardrobe"` / `"[E] Open Wardrobe"` |
| `Assets/_Project/Scripts/Interaction/SuitcaseInteractable.cs:21` | `"Đang kéo khóa Vali..."` | Đổi sang `"Unzipping suitcase..."` (và tách prompt đứng nhìn `[E] Hold to unzip`) |
| `Assets/_Project/Scripts/Interaction/HoldableItemBase.cs:6` | `itemName = "Vật phẩm"` | Đổi mặc định sang `"Item"` (tránh hiện `"[E] Pick Up Vật phẩm"`) |
| `Assets/_Project/Scripts/Interaction/NoodleBowlController.cs:67` | `itemName = "Mì Ly Handy Hảo Hảo"` (ép trong `Awake()`) | Bỏ ghi đè trong `Awake()` và đặt tên tiếng Anh (`"Instant Noodle Cup"`) |
| `Assets/_Project/Scripts/Interaction/TestPlaceableItem.cs:5,15` | `"Khối Hộp Test"`, `"[E] Nhặt ..."` | Xóa hoặc chuyển script test ra khỏi thư mục production |
| `Assets/_Project/Prefabs/UI/Row_Nam.prefab:69-70` & `Row_Nem.prefab:69-70` | `"Anh dọn vào phòng mới ổn chứ? Ngoài trời bão to lắm đấy..."` | Xóa placeholder tiếng Việt để không nháy khi spawn bubble |
| `Assets/_Project/Scripts/Data/DialogueData/*.asset` (8/12 file) | `D_NeedKettle`, `D_NoodleAfterEat`, `D_NoodleFirstBite`, `D_NoodleNeedBoiledWater`, `D_NoodleStalkerAte`, `D_SinkAlreadyFilled`, `D_StoveEmptyKettle`, `D_StoveWaterBoiled` | Dịch toàn bộ sang 100% tiếng Anh (chuẩn bị cấu trúc Localization sau) |
| `Assets/_Project/Scripts/Data/SMSData/SMS_NemWarning.asset` | Nội dung tiếng Việt + dính sẵn `"Nem: "` | Dịch 100% tiếng Anh & xóa `SMS_Test`/`SMS_Test2` |
| `Assets/_Project/Scripts/Menu/SettingMenu.cs:61` | `"Texture eight res"` | Sửa chính tả thành `"Texture Eighth Res"` |
| `Assets/_Project/Scripts/UI/NotificationBannerUI.cs:26` | `$"{unreadCount} Text Messages"` | Xử lý số ít/nhiều (`"1 Text Message"` vs `"2 Text Messages"`) |
| `Assets/_Project/Scripts/Puzzles/SafeKeypadUI.cs:116` | `"ERRR"` | Sửa thành `"ERR"` |
| `Assets/_Project/Scripts/Puzzles/BathroomMirrorSafe.cs:25` | `"Check Mirror"` | Thêm tiền tố `"[E] "` cho đồng nhất |

---

## 8. NGÂN HÀNG 18 CÂU HỎI TECHNICAL MOCK INTERVIEW THỰC CHIẾN (HỒI 1 & HỒI 2)

> Dùng trực tiếp cho buổi nghiệm thu mốc theo `docs/MOCK_INTERVIEW_CONTEXT_GAME_DEV_TOI.md` trước khi bước sang Hồi 3. Mỗi câu xoáy thẳng vào **từng dòng code bạn tự viết**.

### A. Core FSM & Player
1. **Same-Frame Execution & Hold Channel Collision (`PlayerFreeState.cs:29-61`, `PlayerInteraction.cs:63-94, 129-180`):** Trace từng dòng khi người chơi giữ `[E]` vào `SuitcaseInteractable` (vì sao thanh progress treo mãi ở 0%?) và khi bấm nháy `[E]` vào `FireExtinguisherItem` (vì sao `StartHoldWorld()` vẫn nổ ngay trong frame nhặt?). Thiết kế lại luồng `Interact` / `Hold` thế nào để triệt tiêu cả 2?
2. **CLR Memory Leak, Interface Pseudo-Null & Thứ tự `Awake()` (`Player.cs:42-77`, `PlayerInteraction.cs:22-23`):** (a) Nếu `Player` disable/enable 3 lần, chuyện gì xảy ra với 4 lambda trong `OnEnable()`, và tại sao viết `-= ctx => ...` trong `OnDisable()` vẫn **không** hủy đăng ký được? (b) Tại sao `if (currentInteractable != null)` vẫn có thể trả về `true` rồi nổ `MissingReferenceException` dù `GameObject` đã `Destroy()`? (c) Tại sao thứ tự dòng 53–58 trong `Player.Awake()` là một quả bom nổ chậm?
3. **Multi-State Deadlock, Physics & Cinemachine (`Player.cs:84-91`, `PlayerMovement.cs:18, 69-82`, `PlayerInspect.cs:16-81`, `PlayerLook.cs:36-39, 72-79`):** (a) Đang ngồi Sofa (`sofaState`) thì Cutscene nổ rồi kết thúc — trace `rb.isKinematic`, `FixedUpdate`, và `currentState` để giải thích vì sao nhân vật bất động vĩnh viễn. (b) Thoát soi Note A rồi 0.1s sau bấm soi Note B — tại sao Note A lơ lửng và mất collider mãi mãi? (c) Vì sao `ResetCameraTransform()` xung đột với `CinemachineBrain` và `transform.Rotate()` trong `Update()` đánh nhau với `Rigidbody`?

### B. Interaction System
4. **Coroutine Race & Sụp đổ Hệ Tọa Độ (`NoodleBowlController.cs:229-337`, `HoldableItemBase.cs:76-85`):** Giữa lúc `EatBiteRoutine` Miếng 2 đang chạy, trace điều gì xảy ra nếu bấm `[G]` (tại sao cốc mì dịch chuyển về `(0.05, -0.04, -0.12)` ngoài World?) HOẶC bấm `[E]` đặt lên bàn (tại sao cốc mì biến thành `HalfEaten` nhưng `StoryFlag.NoodleCooked` vẫn `false` làm khóa cứng cửa ban công?).
5. **Lệch Sở Hữu Hai Chiều & Lỗ Hổng Cheat Puzzle (`ItemSocket.cs:10-34`, `ElectricStoveController.cs:28`, `FuseBoxPuzzle.cs:123`):** Đặt nồi rỗng lên bếp → nhấc nồi ra đi hứng nước → quay lại bếp. Giá trị thực của `currentItem`, `HasItem`, `InteractionPrompt` lúc đó là gì? Tại sao Prompt biến mất nhưng vẫn đặt chồng đồ được, và cùng lỗi này cho phép qua `FuseBoxPuzzle` bằng **1 cầu chì duy nhất** như thế nào?
6. **GC Pressure Mỗi Frame & Interface Segregation (`PlayerInteraction.cs:81`, `CookingPotItem.cs:39`, `HoldableItemBase.cs:3, 28, 87`):** Đứng nhìn vào cái nồi 10 giây ở 120 FPS sinh ra bao nhiêu cấp phát Heap từ `$"..."` và vì sao `if (prompt != lastPrompt)` không chặn được rác GC? Phân tích trade-off giữa tách nhỏ interface (`IHoldable`/`IUsable`/`IPlaceable`) so với 1 base class dùng chung để không bị Over-engineering.

### C. Puzzles & Minigame 2D
7. **Bẫy Lifecycle `Awake()` vs `Start()` (`Minigame2DTaskItem.cs:48-57, 88-101`, `RoomEscapeMinigame.cs:45-59`, `FuseBoxPuzzle.cs:66-72`):** Nếu `minigame2DWorldRoot` tắt sẵn trước khi Play và `routineTasks.Count == 0`, trace thứ tự chạy của `RoomEscapeMinigame.Start()`, `Minigame2DTaskItem.Awake()` và `ResetTask()` khi click mở game 2D — `finalMirrorTask.IsUnlocked` trở thành gì? Và gọi `ResetPuzzle()` trước lần mở PC đầu tiên sẽ nổ NRE ở dòng nào?
8. **Boxing Enumerator Trên `IReadOnlyList<T>` & Xung Đột Coroutine 1 Frame (`Minigame2DTodoUI.cs:13-59`, `BreakerLeverUI.cs:115-133`, `Minigame2DPlayer.cs:30`):** Dù dùng `StringBuilder`, chỉ ra **2 nguồn cấp phát Heap** vẫn còn tồn tại trong `RefreshTodoList2D` (giải thích ở mức IL tại sao `foreach` trên `IReadOnlyList<T>` gây Boxing khác `List<T>`). Khi gạt khóa cần gạt thứ 5 ở `BreakerLeverUI`, chuyện gì xảy ra với `Routine_PunchScale()` và kích thước cần gạt trong cùng 1 frame?
9. **Input Bleed 2D/3D & Lỗ Hổng Hợp Đồng (`RoomEscapeMinigame.cs:71-135`, `Player.cs:84-91`, `FuseItem.cs:9-17`):** (a) Nếu Cutscene kích hoạt lúc Nam đang chơi `RoomEscape.exe`, trace 5 biến trạng thái để chứng minh game bị chiếm camera + 2 nhân vật 2D/3D cùng di chuyển. (b) Vì sao vứt ra nhặt lại `FuseItem` bắn lặp cờ cốt truyện?

### D. Story, Data & Cutscenes
10. **Interface-Typed Singleton vs `UnityEngine.Object.operator ==` (`StoryEventBus.cs:7, 17-25`, `CutsceneController.cs:8, 21-27`):** Khi người chơi bấm Restart Game gọi `SceneManager.LoadScene("SampleScene")`, tại sao `if (Instance == null)` trả về **`false`** dù object Scene cũ đã bị hủy? Kể ra 3 hậu quả dây chuyền lập tức xảy ra theo cấu trúc Hierarchy hiện tại của `SampleScene` và giải thích vì sao `DialogueUI`/`PhoneSMSUI` câm hoàn toàn sau reload.
11. **Timeline WrapMode & Re-Entrancy Xóa Callback (`CutsceneController.cs:29-53`, `BalconyCutsceneTrigger.cs:84-89`):** (a) Nếu 1 Timeline mới ở Hồi 3 để mặc định `WrapMode = Hold`, chuyện gì xảy ra với `director.stopped` và `PlayerCutsceneState`? (b) Nếu Cutscene A gọi nối tiếp Cutscene B ngay trong `onComplete`, trace dòng 50–52 của `CutsceneController.cs` để chứng minh callback của Cutscene B bị xóa trắng như thế nào.
12. **Đảo Nghĩa Sự Kiện, State `StoryHintReminder` & Kiến Trúc Save/Load (`StoryEventBus.cs:32-41`, `StoryHintReminder.cs:15-65`):** (a) Chuyện gì xảy ra nếu gọi `SetFlag(PowerOutageOccurred, false)`? (b) Với 2 Hint trong Inspector (`maxRemindCount = 2` và `1`), thực tế mỗi Hint chạy bao nhiêu lần? (c) Khi làm Save/Load cho Hồi 3, tại sao Load Game **không thể** chạy vòng lặp gọi `SetFlag(flag, true)` cho các cờ đã lưu?

### E. Environment & URP 17.5
13. **URP RenderGraph, MSAA & Build Stripping (`VHSPostProcessFeature.cs:40-105`):** Nếu bật `VHSRendererFeature` trên `High_RPAsset` (`4x MSAA`) rồi Build Standalone Windows: (a) Tại sao `UseTexture(cameraColor, Read)` có thể crash RenderGraph? (b) Tại sao `Shader.Find` làm màn hình đen ở bản Build dù chạy được trong Editor, và `s_CopyMaterial` leak gì? (c) Làm sao loại bỏ cả `Shader.Find` lẫn pass copy thừa trong Unity 6 RenderGraph?
14. **NRE Chặt Đứt Multicast Delegate & Coroutine Race (`TVController.cs:103, 124-127`, `PowerOutageManager.cs:28-88`):** (a) Khi `hiddenWallCamera == null` nổ NRE trong `TVController.HandleStoryFlagChanged`, điều gì xảy ra với các subscriber đăng ký sau nó trên `StoryEventBus.OnStoryFlagChanged`? (b) Trace tình huống `PowerRestored` nổ sau `PowerOutageOccurred` đúng `1.0s` (`PowerOutageManager.cs:70-72`).
15. **Shadow Atlas Thrashing, Công Thức Điểm Đèn & Độc Lập FPS (`RoomLightShadowOptimizer.cs:127-160`, `ThunderEffect.cs:64-81`, `MenuTVFlicker.cs:54`):** (a) Chứng minh bằng số vì sao đèn đường `12.2m` cướp slot bóng của đèn nhà tắm `5.5m` và tại sao cả 10 đèn chớp mất bóng `150ms` lúc có điện lại. (b) Phân tích memory leak ẩn khi gọi `postProcessVolume.profile.TryGet(...)`. (c) So sánh số lần chớp TV/giây ở 30 FPS vs 240 FPS của `Random.value < 0.05f` và cách viết độc lập FPS.

### F. UI & Menu Systems
16. **Nested Coroutine Guard Bypass & GC Typewriter (`DialogueUI.cs:47-108`):** Trace chuyển tiếp giữa Dòng 0 và Dòng 1 của 1 hội thoại quan trọng (`IsImportant = true`): vì sao thoại phụ có thể phá ngang? Tính lượng rác Heap của `new WaitForSeconds(typeSpeed)` cho câu độc thoại 200 ký tự và cách đưa về **0 byte**.
17. **Monolithic Canvas Rebuild, `ForceUpdateCanvases()` & Event Spam (`PhoneSMSUI.cs:158-211`, `InteractionPromptUI.cs:44-48`, `PlayerInteraction.cs:102-121`):** Phân tích nguyên nhân khựng frame khi `SpawnBubble` gọi cả `Canvas.ForceUpdateCanvases()` lẫn `ForceRebuildLayoutImmediate` trên 1 Root Canvas duy nhất, và tại sao nhìn vào tường trống lại kích hoạt `InteractionPromptUI.Hide()` 60–144 lần/giây.
18. **`Time.timeScale = 0` Deadlock & EventSystem `OnPointerExit` (`MenuManager.cs:26-53`, `UIMenuMover.cs:12-20`, `SettingMenu.cs:32-69`):** (a) Quay về MainMenu từ trạng thái Pause (`timeScale = 0`) làm chết cứng nút bấm nào và vì sao mũi tên `UIMenuMover` bị dính mãi trên nút cũ? (b) Tại sao kéo thanh Quality trong `SettingMenu` gây khựng GPU trực tiếp trên Main Thread và cách xử lý chuẩn?

---

## 9. LỘ TRÌNH XỬ LÝ ĐỀ XUẤT (THỨ TỰ ƯU TIÊN TUẦN TỚI)

1. **Bước 1 (Nền tảng — 1 buổi):** Sửa `StoryEventBus` & `CutsceneController` (xóa Singleton trong `OnDestroy()`, thêm `[DefaultExecutionOrder]`, đổi event sang `Action<StoryFlag, bool>` có guard `changed`, thêm `None = 0`, sửa `SafeKeypadPuzzle` trong Scene, sửa thứ tự `currentOnComplete = null`).
2. **Bước 2 (Player & Interaction — 1–2 buổi):** Sửa World Hold `[E]` vs `[R]` + same-frame return, sửa Raycast xuyên tường, sửa `Player.OnEnable` leak & `Awake` order, sửa `PlayerSofaState` nút `[F]`, sửa `ItemSocket` release + `NoodleBowlController` drop/place race + `FireExtinguisherItem` wall-clip + `CookingPotItem` collider.
3. **Bước 3 (Puzzles, Environment & UI — 1–2 buổi):** Sửa `RoomEscapeMinigame` & `FuseBoxPuzzle` exit/soft-lock, sửa `TVController` null guards + `VideoPlayer`/`hiddenWallCamera`, viết lại `VHSPostProcessFeature.cs` chuẩn RenderGraph Unity 6, tách Sub-Canvas + sửa `DialogueUI`/`PhoneSMSUI`/`SettingMenu` slider & `Time.timeScale = 0`, dịch nốt các asset tiếng Việt sang 100% tiếng Anh.
4. **Bước 4 (Chốt mốc):** Làm buổi **Technical Mock Interview** từ bộ 18 câu mục 8 → Xong là sạch sẽ 100% bước vào **Hồi 3 (Stalker AI, Stealth, Hốc Tường & 3 Endings)** với bộ Art & 3D Props đã dựng sẵn!
