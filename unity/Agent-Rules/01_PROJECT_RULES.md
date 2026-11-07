# 01_PROJECT_RULES.md — Quy tắc & kiến trúc AGVS-Simulation (Unity)

> File này dành cho **AI Agent (Claude Code, Cursor, Copilot, Unity AI…) và thành viên nhóm**. Đọc HẾT trước khi sửa
> asset hay viết dòng code đầu tiên. Thuộc bộ [`Agent-Rules/`](./00_READ_FIRST.md): đi kèm
> [`02_VERSION_CONTROL.md`](./02_VERSION_CONTROL.md), [`03_PROGRESS.md`](./03_PROGRESS.md) và
> [`04_CHECKIN_TEMPLATE.md`](./04_CHECKIN_TEMPLATE.md) (mẫu comment check-in — **bắt buộc**).
> Repo anh em (git): AGVS-Web, AGVS-Launcher, AGVS-Backend — cùng mã lỗi, cùng hợp đồng API.

## 0. Quy trình bắt buộc

1. Đọc HẾT thư mục `Agent-Rules/` theo thứ tự 00 → 04 (file này là 01); trong `03_PROGRESS.md` đọc kỹ mục
   "Đang mở" + 3 mục nhật ký gần nhất.
2. Làm theo đúng ID task (vd `CB-4.1`, `2.5`). Không làm lan sang task khác, không "tiện tay" sửa cảnh/prefab
   người khác đang giữ khoá.
3. Trước khi check-in: Console **0 lỗi**, chạy **Test Runner** (EditMode + PlayMode) qua hết, chạy menu
   **AGVS ▸ Kiểm tra cấu trúc dự án** không còn cảnh báo, tự test tính năng theo đúng các bước sẽ ghi trong comment.
4. Comment check-in theo [`04_CHECKIN_TEMPLATE.md`](./04_CHECKIN_TEMPLATE.md): **làm gì, file/asset nào, CÁCH TEST TỪNG
   BƯỚC, kết quả mong đợi**. Changeset không có phần "Cách test" sẽ bị từ chối khi merge.
5. **Cập nhật `03_PROGRESS.md`**: thêm mục nhật ký lên ĐẦU phần Nhật ký, sửa bảng trạng thái.
6. Đổi quy ước/kiến trúc/package/hợp đồng với Launcher hoặc Backend → sửa luôn file quy tắc liên quan trong `Agent-Rules/` trong cùng changeset.

## 1. Bối cảnh

Bản mô phỏng 3D tập lái **BLISS-FOX F16D** (xe kéo đẩy tàu bay dùng towbar, tàu bay **A320**) và **BLISS-FOX F4D** (xe
đầu kéo dolly) trên sân đỗ. Nguồn nghiệp vụ: **baseline v7.0** chốt với GVHD 07/11/2026 — phiếu đăng ký v7.0, SRS v7.0, SDD v7.0, Use case v7.0 (49 UC), ERD v7.0
(bản sao PDF + text + sơ đồ: `AGVS-Backend/docs/reports`, `AGVS-Backend/docs/diagrams`; bản gốc `AGVS_Material/Materials/Report_Main`);
hợp đồng API chuẩn: **`AGVS-Backend/docs/api/openapi.yaml`** (contract.6). Bài luyện tập của học viên = 10 bài định sẵn
+ bài PUBLISHED của thư viện luyện tập (`/client/exercises.predefined`); Instructor/TM trình diễn mọi bài READY/PUBLISHED.

- **19 kịch bản định sẵn**: T-01…T-10 (F4D, giáo trình M-095), G-01…G-09 (F16D, M-096) — SRS Table 26. Không có A321,
  không có chế độ Thử thách / Lái tự do.
- **Người dùng Unity**: Trainee, Instructor, Training Manager (mở qua Launcher). Hoạt động (SRS 3.9–3.13):
  Tìm hiểu xe (LVS, không chấm điểm, không tạo phiên) · Học quy trình (mode `LEARN`, chạy **bài học** của kịch bản —
  19 bài, mỗi kịch bản 1 bài 1 stage, có hướng dẫn từng bước) · Luyện tập 10 bài định sẵn (`PRACTICE`) · Bài được giao
  (`ASSIGNED`) · Instructor / TM trình diễn (`DEMO`) và chạy thử bài của mình (`TEST_RUN`).
- **Mọi phiên tập đều thuộc một exercise enrollment và đều được chấm điểm**; thời gian trong ngày (DAY/NIGHT) theo bài,
  thời tiết (CLEAR/RAIN/FOG + cường độ) theo **từng stage**, có thể đổi giữa stage; sự cố từ danh mục cố định.

Luồng chạy: **Launcher** (luôn mở, BR-42) xin vé dùng một lần → mở Unity
`AGVS.exe --launch-ticket=… --api=… [--exercise=…] [--lang=…]` → Unity đổi vé lấy token **riêng** (`/auth/exchange-ticket`,
tự refresh) → `/client/content` + `/client/exercises` → `/sessions/start` (IN_PROGRESS, heartbeat 30 s) → lái →
**telemetry theo lô** `/sessions/{id}/telemetry` → `POST /sessions` (bản ghi cuối) → **Backend chấm điểm chính thức**
(BR-17). Unity ghi `%LOCALAPPDATA%\AGVS\client-status.json` (menu / bài / stage, **không chứa token**) cho Launcher hiển thị.

## 2. Công nghệ

| Mảng            | Dùng                                                        | Ghi chú                                             |
| --------------- | ----------------------------------------------------------- | --------------------------------------------------- |
| Engine          | **Unity 6000.6.5f1** (Unity 6)                              | cả nhóm cài ĐÚNG bản này qua Unity Hub              |
| Render          | URP 17.6 (`Assets/Settings/PC_RPAsset`)                     | nền tảng chính: Windows x64                         |
| Input           | Input System 1.20 (`Assets/InputSystem_Actions`)            | chỉ bàn phím + chuột (NFR-03)             |
| UI              | **uGUI + TextMeshPro** (chốt 24/10 — không dùng UI Toolkit) | màu theo `AGVS.UI.UiTheme`; font **Be Vietnam Pro** (TMP SDF, `Art/Fonts/BeVietnamPro`, SIL OFL); UI dựng sẵn vào cảnh để thấy/chỉnh khi chưa Play |
| TMP Essentials  | `Assets/TextMesh Pro` — **bị ignore trong UVC**             | máy mới: Window ▸ TextMeshPro ▸ Import TMP Essential Resources (chưa nhập → chữ hồng/không hiện) |
| Mạng            | `UnityWebRequest` + `Awaitable` qua `AGVS.Networking.ApiClient` | JSON bằng `JsonUtility`                         |
| Tween           | **PrimeTween 1.5.1** (`com.kyrylokuzyk.primetween`) — chốt 26/10 | chuyển động bộ phận "Xem hoạt động" (task LVS-ANIM-*): xoay/dời local, delay, lặp, tạm dừng, `timeScale`; gói nằm ở `Packages/com.kyrylokuzyk.primetween.tgz` (đã check-in, `manifest.json` trỏ `file:../Packages/…tgz`). Giấy phép riêng của tác giả: dùng miễn phí trong sản phẩm, chia sẻ nội bộ qua repo private; **không** phân phối lại `.tgz`/mã nguồn ra ngoài. `Assets/Plugins/PrimeTween` (trình cài + Demo của bản Asset Store) bị ignore. Nâng bản: thay file `.tgz` + `packages-lock.json` trong cùng changeset |
| Test            | Unity Test Framework (NUnit) — EditMode + PlayMode          |                                                     |
| Version control | **Unity Version Control (Plastic SCM)** — repo cloud `AGVS-Simuation-Unity@agvs-capstone-project` | không dùng git cho Unity |
| Lưu asset       | **Force Text** + Visible Meta Files                         | để diff/merge được                                  |

Thêm package: phải có lý do, ghi bảng trên + nhật ký. Asset Store → `Assets/ThirdParty/<Tên>` (không sửa trực tiếp;
cần chỉnh thì tạo bản sao vào `_AGVS`).

## 3. Cấu trúc thư mục

```
Assets/
├─ _AGVS/                         # TẤT CẢ nội dung của nhóm (dấu _ để luôn nằm trên cùng)
│  ├─ Art/{Materials,Models,Textures,Shaders,VFX}
│  ├─ Audio/                      # UI/SFX_UI_*.mp3, AGVS_Mixer.mixer, AUDIO_CREDITS.md, AUDIO_QA.csv
│  ├─ Prefabs/{Vehicles,Equipment,Aircraft,Environment,UI}   # Equipment: cần kéo đẩy, dolly
│  ├─ Scenes/
│  │  ├─ Core/Bootstrap.unity     #   Build index 0 — chỉ chứa [GameBootstrap]
│  │  ├─ Core/MainMenu.unity      #   Build index 1 — Main Menu (S-01) + chọn phương tiện (S-02)
│  │  ├─ Apron/                   #   cảnh sân đỗ / kịch bản (Apron_<Ten>.unity)
│  │  │  ├─ Drive/                #   cảnh lái thử (Apron_F4D_Drive)
│  │  │  ├─ Learn/                #   cảnh học quy trình (Apron_T02)
│  │  │  └─ TSN/                  #   sân đỗ Tân Sơn Nhất: Apron_TSN (chính) + cảnh con trong TSN/Parts: _Logic, _Ground, _Buildings (… _Props, _Lighting)
│  │  ├─ Training/                #   cảnh tìm hiểu xe (F4D/F16D_Explore) + thiết bị (Towbar/Dolly_Explore) — đi bộ, xem 360°
│  │  └─ Dev/Sandbox.unity        #   cảnh thử của dev (mỗi người có thể thêm Dev/<ten>_*.unity)
│  ├─ ScriptableObjects/{Config,Vehicles,Scenarios,Training}   # Training/<F4D|F16D|Towbar|Dolly>: PartInfo do giảng viên điền
│  ├─ Scripts/
│  │  ├─ Runtime/<Module>/        #   mỗi module 1 assembly (.asmdef)
│  │  └─ Editor/                  #   công cụ Editor (AGVS.Editor)
│  └─ Tests/{EditMode,PlayMode}/
├─ ThirdParty/                    # asset/plugin bên ngoài, giữ nguyên bản
├─ Settings/                      # URP asset (Unity tạo — không di chuyển)
└─ InputSystem_Actions.inputactions
```

Không đặt file ngay trong `Assets/` (trừ 2 mục Unity tạo ở trên). Kiểm tra bằng **AGVS ▸ Kiểm tra cấu trúc dự án**.

## 4. Kiến trúc code (assembly theo module)

```
AGVS.Core        ← không phụ thuộc module nào: GameBootstrap, AppConfig, LaunchArgs, SceneNames, AgvsLog
AGVS.Networking  → Core            : ApiClient, ApiError, AuthSession (đổi vé Launcher lấy token)
AGVS.Telemetry   → Core            : TelemetrySample/Batch, TelemetryBuffer (gom lô, gửi bù)
AGVS.Vehicles    → Core, InputSystem: VehicleKind, IDrivableVehicle, PlanarMirror (gương phản chiếu), FlatTyre (gài lốp
                   xẹp), F4DCabinLogic (trạng thái cabin F4D: số, phanh tay, nguồn, chìa, đèn xông, đề — logic thuần), TractorDriveModel (logic lái thuần), F4DPowertrain (vòng tua, mô-men, số), LeafSuspensionModel (phuộc nhíp), TractorController (F4D); VehicleSoundSet + VehicleAudio/VehicleAudioState (âm xe 3D dùng chung), VehicleAudioSettings (volume/mute theo máy), F4DDriveAudio (adapter)
AGVS.Scenarios   → Core, Vehicles, Telemetry: ScenarioDefinition, StepEngine + LearnStep (luồng bước chế độ học), bài học
                   theo kịch bản (F4DEngineStartLesson = T-02), LearnSessionRecord (bản ghi LEARN cục bộ), (vi phạm);
                   sân đỗ `Scenarios/Apron` (MAP-01): ApronLayout (asset bố cục — nguồn duy nhất), ApronGeometry (logic thuần),
                   ApronMap + ApronZone (vùng đa giác, ưu tiên khi chồng nhau) / ApronMarker / ApronRoute (tra theo id),
                   ApronSceneSet (nạp cảnh con), ApronFlyCamera (camera bay xem bản đồ); → InputSystem
AGVS.UI          → Core, Scenarios : HUD, menu, UiTheme; UiSoundSet + UiAudio (âm giao diện 2D theo cảnh, nhóm mixer UI), UiSoundPlaybackPolicy (ưu tiên/chống lặp thuần để test), UiAudioSettings (âm lượng/mute lưu PlayerPrefs)
AGVS.Training    → Core, Networking, UI, Scenarios, Vehicles, InputSystem, uGUI, TextMeshPro, PrimeTween, RP Core + URP Runtime: cảnh tìm hiểu xe (camera FPS, tâm ngắm, PartInfo,
                   bảng thông tin, đèn xe; F16D/F4D: ExploreController, ExploreUI (+ ExploreUI.Demo), VehiclePart,
                   OrbitCameraController (+ OrbitSettings), PartHighlighter, PartPreviewRenderer, ExploreProgress (+ ExploreProgressStore — lưu bộ phận đã xem theo máy cho chip S-02),
                   UiTween/UiSprites/UiFactory (token Design System)/UiHoverFx/UiIconSet + UiIcons (42 icon nét trắng), UiBackdropBlur (làm mờ cảnh sau scrim hộp thoại bằng Volume DoF), UiResizable + UiResizeHandle (bảng kéo giãn 8 hướng / phóng to); "Xem hoạt động": PartDemo → DemoStep → MotionAction (+ MotionMath; `ScreenPage` đổi trang màn hình EDM/SPICER),
                   PartDemoPlayer, DemoSlideIn — bản mờ trượt vào / lắc nhẹ; Khám phá tự do: FreeZoom (giữ Alt hiện chuột,
                   con lăn phóng to ×1–×4 bằng FOV), ExploreVehicleControls (điều khiển xe khi ngồi ghế lái — xe nào có thì
                   ExploreController tự nhận) ← F4DVehicleState + F4DElectrics (logic thuần: chìa khoá, đèn báo, đèn xông,
                   xi-nhan, đèn, đèn nhận biết chớp theo BeaconFlash); RoomLights (tắt đèn nhà xưởng 5 s khi demo đèn chạy); LightBeamCone (vệt sáng nhìn thấy của Spot đèn pha / cốt, shader AGVS/LightBeam); CabinDoors (cửa cabin mở được — F16D: đi tới cửa + mở cửa khi vào / ra ghế lái); F4DLampLook — độ sáng chuẩn đèn F4D dùng chung cho demo + Khám phá tự do; chế độ học `Training/Learn`: LearnController, LearnUI, F4DCabinView, CabinControl; Main Menu `Training/MainMenu`: MainMenuCatalog + MenuEntry + MainMenuSettings, MainMenuController, MainMenuUI; VehicleAudioSettingsUI (control âm xe dùng lại); lái xe `Training/Drive`: DriveCamera, DriveHud, DriveMap, DriveSession, DashLcdView)
AGVS.Editor      → Core, UI, Training, Vehicles, Scenarios, RP Core, URP Runtime, uGUI, InputSystem, TextMeshPro (chỉ Editor):
                   ProjectStructureValidator, WarehousePrefabBuilder, F4DTrainingSceneBuilder, VehicleExploreBuilder
                   (dùng chung, có chế độ không cabin; `PrepareVehicle` bổ sung object thiếu / chỉnh vị trí, vd. đèn số L F4D, công tắc cắt mát F16D,
                   dời ổ khoá + chìa F4D 7 cm sang trái) +
                   F16DExploreBuilder/F4DExploreBuilder (+ *ExploreCatalog; F16DCabinDoors — 2 cửa cabin bản lề sau; ExploreSceneRefresh — AGVS ▸ Tìm hiểu xe ▸ Cập nhật UI, vệt sáng đèn, cửa cabin; F16D: F16DModel — đổi hướng / điểm hệ xe sang local object, F16DDemoAssets — chùm sáng / hiệu ứng),
                   EquipmentExploreBuilder (cần kéo đẩy + dolly: nhập model, dựng cảnh; Towbar/DollyExploreCatalog),
                   F4DFlatTyreBuilder (bánh xẹp F4D → prefab), UiAudioBuilder (nhập clip, dựng mixer/bộ âm thanh, gắn vào 4 cảnh tìm hiểu và installer Main Menu riêng), VehicleAudioBuilder (bank F4D/F16D, prefab/cảnh lái F4D; xem 07), UiFontAssetBuilder
                   (menu AGVS ▸ UI ▸ Tạo font TMP tiếng Việt), LearnT02SceneBuilder (AGVS ▸ Học quy trình ▸ Dựng cảnh T-02), MainMenuSceneBuilder (AGVS ▸ Main Menu ▸ Dựng cảnh Main Menu), DriveSceneBuilder (AGVS ▸ Lái xe ▸ Dựng cảnh lái thử F4D), Editor/Apron: ApronSceneBuilder + ApronLayoutDefaults + ApronAirportModels (tàu bay, nhà ga, ống lồng từ FBX Vietjet_Airport_Scene), ApronLightingBuilder (ánh sáng, cột đèn `PF_Apron_HighMast` từ `Art/Models/Apron/HighMast/HighMast.fbx`), ApronServiceVehicles (xe phục vụ, đài kiểm soát, nhà chứa máy bay từ `Art/Models/Apron/GSE`) (AGVS ▸ Map ▸ Dựng sân đỗ TSN)
AGVS.Tests.*     → module cần test
```

- **Phụ thuộc chỉ đi một chiều theo sơ đồ** — asmdef chặn lúc biên dịch. Cần gọi ngược → dùng interface/sự kiện
  (vd. HUD đọc `IDrivableVehicle`, không đọc class xe cụ thể).
- Logic thuần (tính toán, gom lô, chấm sơ bộ) viết thành **class C# thường** để test EditMode; `MonoBehaviour` chỉ
  nối Unity với logic đó.
- Không dùng `FindObjectOfType`/`GameObject.Find` trong vòng lặp; tham chiếu qua `[SerializeField]` hoặc
  `GameBootstrap.Instance`.
- Hằng số dùng chung: tên cảnh → `SceneNames`; URL/cấu hình → `AppConfig` (asset) hoặc `LaunchArgs`; màu → `UiTheme`.
- **Sân đỗ (MAP-xx)**: bố cục chỉ sửa ở asset `ScriptableObjects/Config/Apron/AL_TSN_T1` rồi chạy **AGVS ▸ Map ▸ Dựng sân đỗ
  TSN**; builder sinh lại gốc `[Generated]` của mỗi cảnh con (đồ đặt thêm ngoài gốc đó được giữ). Mỗi người khoá đúng cảnh
  con mình sửa. **Layer va chạm**: `Ground`, `Aircraft`, `Vehicle`, `Person`, `Obstacle`, `Building`, `Zone` (builder tự thêm
  vào TagManager); vùng logic không dùng collider — kịch bản hỏi `ApronMap` theo id / vị trí.
- **Hierarchy cảnh** xếp theo nhóm gốc rỗng (toạ độ 0), thứ tự: `Environment` (Structure, Props, Lighting + Volume) ·
  `Vehicle` · `Interactables` · `Player` · `Systems` (điều phối, camera, logic) · `UI` (EventSystem + Canvas). Builder
  của cảnh tự gom/xếp lại khi chạy lại.
- **UI dựng sẵn vào cảnh** (builder gọi `Build()` trong Editor): tham chiếu `[SerializeField]`, sự kiện nút nối lúc chạy
  (`Wire()`); chỉ phần sinh theo dữ liệu (dòng danh sách, ô ảnh, chấm bộ phận) tạo lúc chạy. Sprite vẽ bằng code phải
  lưu thành asset (`Art/Textures/UI/Generated/T_UI_*`, `UiSprites.Persist`) — Sprite.Create/font hệ thống không lưu
  vào cảnh được.

## 5. Hợp đồng với Launcher & Backend

- **Tham số dòng lệnh** (`LaunchArgs`): `--launch-ticket`, `--api`, `--exercise`, `--lang`. Đổi tên/thêm tham số →
  báo nhóm Launcher (repo AGVS-Launcher, command Rust `launch_simulator`).
- **API Backend** (`/api/v1`, hợp đồng chuẩn AGVS-Backend `docs/api/openapi.yaml`): lỗi chuẩn `{ code, message, details[] }`
  → `ApiException.Code`. Mã: `AUTH_REQUIRED`, `AUTH_REFRESH_INVALID`, `AUTH_TICKET_INVALID`, `AUTH_SESSION_REPLACED`
  (đăng nhập Launcher ở máy khác → kết thúc phiên đang chạy là ABORTED, lưu cục bộ, đóng), `VALIDATION_FAILED`,
  `NOT_FOUND`… + `NETWORK_ERROR` (phía client). Enum dạng `UPPER_SNAKE`.
- DTO JSON: class `[Serializable]` với **field public camelCase** đúng tên field Backend (JsonUtility không đọc
  property). `ScenarioDefinition.code` **phải trùng** `scenarios.code` ở Backend.
- Telemetry: mẫu `{ t, x, z, heading, speedKmh }`, lô `TelemetryBatch { sessionId, sequence, samples[] }` (**đổi
  `attemptId` → `sessionId`**), `sequence` tăng dần — gửi lại cùng lô không bị nhân đôi.
- **Phiên tập**: `sessionId` do Unity sinh (UUID), dùng cho start / heartbeat / telemetry / bản ghi cuối; **mọi mode
  đều gửi `exerciseVersionId`** (mode LEARN dùng phiên bản của bài học), không gửi `scenarioId`. Mất mạng → lưu bản
  ghi cục bộ, gửi lại sau (BR-32). Thoát giữa chừng / Launcher yêu cầu đóng → phiên ABORTED.
- Backend đã có (25/10): `/auth/exchange-ticket`, `/auth/refresh`, `/me`. Chưa có: `/client/*`, `/sessions/*` (task 2.4, 2.19).

## 6. Quy ước code & asset

- C#: namespace = tên assembly (`AGVS.Vehicles`); `PascalCase` cho type/method/property, `_camelCase` cho field
  private, `[SerializeField] private` thay cho field public; class không kế thừa → `sealed`.
- **Comment tiếng Việt ở chỗ dễ sai / có lý do không hiển nhiên**; tooltip Inspector tiếng Việt. Log qua
  `AgvsLog.Info("Module", "...")`, không `Debug.Log` trần.
- Async: `Awaitable` của Unity 6 (không tự tạo Thread). Mọi request đi qua `ApiClient`.
- Đặt tên asset: `PascalCase`, có tiền tố loại khi dễ nhầm: `M_` material, `T_` texture, `PF_` prefab nếu cần phân
  biệt; cảnh kịch bản `Apron_<MaKichBan>.unity`.
- Prefab trước, cảnh sau: chỉnh xe/tàu bay/thiết bị trong **prefab**, cảnh chỉ đặt và cấu hình. Không sửa prefab
  ThirdParty — tạo Prefab Variant trong `_AGVS/Prefabs`.
- Không commit asset tạm (`Temp`, `Library`, bản build) — đã có trong `ignore.conf`.

## 7. Unity Version Control (UVC)

Nhánh (`/main` / `/main/develop` / nhánh task), khoá file, check-in, merge, phát hành: xem
**[`02_VERSION_CONTROL.md`](./02_VERSION_CONTROL.md)** — bắt buộc đọc. Comment check-in theo
**[`04_CHECKIN_TEMPLATE.md`](./04_CHECKIN_TEMPLATE.md)**.

## 8. Test

- **EditMode** (`Tests/EditMode`): logic thuần — LaunchArgs, TelemetryBuffer, ApiError, (chấm điểm, luồng bước).
- **PlayMode** (`Tests/PlayMode`): khói — mở Bootstrap, nạp cảnh, xe chạy được N giây không lỗi.
- Chạy: Window ▸ General ▸ Test Runner ▸ EditMode/PlayMode ▸ Run All. Test mới đặt tên mô tả hành vi
  (`Du_batchSize_thi_dong_lo…`).
- Tính năng có tương tác (lái xe, nối towbar…) → bắt buộc ghi **Cách test thủ công** trong comment check-in.

## 9. Checklist trước khi check-in

- [ ] Console 0 lỗi (Clear rồi Play lại cảnh liên quan)
- [ ] Test Runner: EditMode + PlayMode qua hết
- [ ] AGVS ▸ Kiểm tra cấu trúc dự án: không cảnh báo
- [ ] Cảnh/prefab sửa đã được khoá; không còn Missing Script/Prefab
- [ ] Comment theo `04_CHECKIN_TEMPLATE.md`, có **Cách test từng bước**
- [ ] Đã cập nhật `03_PROGRESS.md` (và `Agent-Rules/` nếu đổi quy ước)
- [ ] Đang ở nhánh task `/main/develop/<TASK-ID>-…`, KHÔNG phải `/main` hay `/main/develop`
