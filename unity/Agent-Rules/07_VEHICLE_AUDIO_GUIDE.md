# 07_VEHICLE_AUDIO_GUIDE.md — Âm xe dùng chung giữa nhiều scene

> Cập nhật 02/11/2026. Đọc cùng 01/02, nhật ký 03 và hướng dẫn âm UI 06.
> Phạm vi người dùng: F4D hoạt động trong scene lái hiện có; F16D chỉ nhập sẵn, chờ scene/controller mới gắn.

## 1. Thành phần đã tích hợp

Các đường dẫn dưới đây bắt đầu từ Assets/_AGVS/.

| Thành phần | Nơi đặt / vai trò |
| --- | --- |
| Prefabs/Vehicles/F4D_Drive.prefab | Một VehicleAudio và một F4DDriveAudio; scene khác dùng prefab nhận lại cấu hình |
| Scenes/Apron/Drive/Apron_F4D_Drive.unity | Kế thừa bank từ prefab; Pause có volume/mute xe; một UiAudio trên DriveHud phát âm nút |
| ScriptableObjects/Config/Vehicles/VS_F4D.asset | Bank F4D đang dùng |
| ScriptableObjects/Config/Vehicles/VS_F16D.asset | Bank F16D lưu sẵn; chưa gắn vào scene/prefab F16D, không tự phát trong Main Menu |
| Audio/Vehicles/{F4D,F16D,Shared} | 19 WAV runtime cùng manifest/hash/QA/credits; không nhập ứng viên bỏ chọn hoặc demo |
| Scripts/Runtime/Vehicles/VehicleSoundSet.cs | Cấu hình clip, mức âm, RPM tham chiếu, crossfade và khoảng nghe 3D; không giữ state runtime |
| Scripts/Runtime/Vehicles/VehicleAudioState.cs, VehicleAudio.cs | State chung và bộ phát 3D; không biết tên scene, phím hoặc controller cụ thể |
| Scripts/Runtime/Vehicles/VehicleAudioSettings.cs | Volume/mute theo máy, thông báo ngay cho mọi xe đang hoạt động |
| Scripts/Runtime/Vehicles/F4DDriveAudio.cs | Adapter từ TractorController/Cabin/Powertrain và action map Vehicle |
| Scripts/Runtime/Training/VehicleAudioSettingsUI.cs | Control dựng sẵn trong Editor, dùng lại cho menu/HUD |
| Scripts/Editor/VehicleAudioBuilder.cs | Dựng bank và cài F4D; không dựng lại sân đỗ/xe/HUD |

Năm trạng thái: **đề, idle, tiến, lùi, tắt máy**. F4D dùng nguồn Iveco đã chọn làm âm thay thế, không khẳng định là Cummins F4D thật. F16D dùng bộ User_Diesel_04 từ WAV do người dùng tạo bằng ElevenLabs AI và Codex xử lý hậu kỳ; nguồn do người dùng xác nhận ngày 02/11/2026, không khẳng định là bản thu DEUTZ đã xác minh.

F4D giữ nguyên một loop máy từ nguồn Iveco đã chọn. Cao độ của loop lên/xuống dần theo tốc độ tuyệt đối trong D/L/R, chung thang 0–28 km/h; không lấy tiếng máy tua cao rồi giảm volume để giả tiếng máy thấp. Âm lượng máy giữ gain/settings cũ, không nhân hệ số tốc độ. Không tạo âm hoặc nguồn truyền động mới. F16D giữ cách phát và các loop máy riêng. Bíp lùi luôn ở nguồn pitch 1 riêng.

## 2. Điều khiển F4D

| Thao tác | Hành vi |
| --- | --- |
| B nguồn chính | SwitchOn/Off khi cabin chấp nhận đổi trạng thái |
| K ON/START/OFF | Tiếp điểm khóa; trạng thái máy thật điều khiển đề/idle/tắt |
| Nhả chìa khi chưa nổ | Hủy đề, không vào idle hoặc phát tiếng tắt của máy đã chạy |
| Ga/nhả ga | D/L/R: tiếng máy trầm lúc đứng, lên cao dần khi xe tăng tốc và hạ khi giảm tốc. Không giảm volume theo tốc độ. N giữ cách lên ga theo RPM cũ |
| Số R, máy đang chạy | Cùng loop máy, chỉ lên cao độ tương ứng 8/28 của thang tốc độ dù giữ hết ga; volume không đổi. Bíp bật cả khi xe đứng, pitch 1; ra R/tắt máy dừng bíp |
| H | Một lần còi mỗi lần bấm; cần nguồn chính và người lái trên xe; không chồng còi cũ |
| G | Đổi công tắc quạt; quạt chạy khi nguồn chính + khóa ON cấp điện |
| F lên/xuống hợp lệ | F4D không có cửa cabin: không phát âm mở/đóng cửa; giữ nguyên kiểm tra an toàn của DriveSession |
| Esc/Tiếp tục | Pause/resume nguồn xe; UI Click; còi/quạt không nhận phím khi pause |

Không đổi thời gian đề vật lý hoặc logic lái để vừa bản thu. Đề F4D dài 2,3 s, F16D 3,3 s. Khi state sang Running, loop được hẹn DSP theo cuối tiếng đề; pause hủy lịch chưa bắt đầu và tính lại khi resume. Nếu đề kéo dài quá bản thu, không tự phát idle trước khi máy nổ. Scene bắt đầu sẵn ở Running vào loop trực tiếp, không phát lại thao tác đề.

F4D không có cửa cabin: bank VS_F4D không gán DoorOpen/DoorClose; F4DDriveAudio không có coroutine cửa và DriveSession không gọi âm cửa khi lên/xuống.

Hai clip mở/đóng cửa được giữ nguyên file/GUID/hash và gán riêng vào **VS_F16D.DoorOpen/DoorClose**. Đường dẫn vẫn là Audio/Vehicles/F4D/SFX_F4D_Door_Open.wav và SFX_F4D_Door_Close.wav do tên lịch sử; không nhân bản hoặc xoá file. Credits ghi cách dùng mới. VehicleAudio/VehicleSound vẫn hỗ trợ cue DoorOpen/DoorClose cho F16D.

Builder luôn để hai reference cửa của F4D trống, chỉ bổ sung hai clip vào bank F16D nếu còn trống; dựng lại không khôi phục nhầm âm cửa F4D. Khi tích hợp controller/cửa F16D về sau, gọi Play(DoorOpen/DoorClose) từ sự kiện cửa thật. Lượt này chỉ chuẩn bị bank F16D, không tự gắn thêm VehicleAudio vào scene tìm hiểu hoặc đổi hoạt cảnh cửa.

### Cao độ F4D theo tốc độ — yêu cầu hiện hành ngày 02/11

Người dùng yêu cầu **tiếng máy lên dần từ trầm đến cao theo tốc độ**, không phải tiếng máy tua cao được vặn nhỏ. Hai cách sửa trước (thêm rền truyền động, giảm volume theo tốc độ) đã bị gỡ.

`VehicleAudioState.SpeedKmh` đọc tốc độ thực; `InDrive` bật ở D/L/R. VS_F4D bật PitchFollowsSpeed và dùng SpeedReferenceKmh = 28 theo ví dụ thang 1–10 của người dùng. Cao độ mục tiêu = `lerp(idlePitch, MaxEnginePitch, clamp01(abs(speedKmh)/28))`; từ pitch 1 tới 3,1 với loop hiện tại, làm mượt bằng hằng số 0,22 s. Không trộn RPM vật lý vào mục tiêu khi đang ở D/L/R, để việc giữ ga khiến RPM lên cao không ép số L/R lên tiếng máy mức 10.

| Tốc độ thực | Vị trí trên thang 1–10 | Pitch mục tiêu của âm gốc |
| --- | --- | --- |
| 0 km/h | 1 | 1,00 |
| 8 km/h | 3,57 | 1,60 |
| 12 km/h | 4,86 | 1,90 |
| 20 km/h | 7,43 | 2,50 |
| 27 km/h | 9,68 | 3,025 |
| 28 km/h (mốc thang âm) | 10 | 3,10 |

Mọi số dùng chung thang này, không chia tốc độ cho giới hạn từng số. Volume loop chỉ bằng gain/settings/trọng số như bản gốc; không còn SpeedVolumeFloor hay _engineLevel. Đề/tắt/còi/quạt/cửa/bíp không bị đổi pitch theo tốc độ. N vẫn theo RPM để lên ga tại chỗ như cũ. F16D mặc định PitchFollowsSpeed = false, giữ nguyên playback cũ.

Đây là điều khiển âm thanh, không đổi RPM/giới hạn tốc độ vật lý: code xe hiện tại D 27, L 12, R 8 km/h; ví dụ L 20 và mốc 28 của người dùng không được dùng để tự tăng giới hạn xe. Builder đặt true/28 khi tạo bank F4D mới, giữ tuning bank đã tồn tại. Không tạo AudioClip/AudioSource tổng hợp hoặc sửa byte WAV.

## 3. Cài đặt/mixer/vòng đời

- Output các nguồn xe là nhóm **Vehicle** của AGVS_Mixer; UI vẫn nhóm UI. Không đổi mixer hoặc tuning bank UI.
- Key chung: **agvs.audio.vehicle** (0–1, mặc định 0,7), **agvs.audio.vehicle.mute** (0/1). Mute giữ volume đã chọn.
- Gọi VehicleAudioSettings.SetVolume(value) / SetMuted(bool) để lưu và áp dụng cho mọi bộ phát. Không chỉ ghi PlayerPrefs rồi chờ nguồn đang chạy tự đọc lại.
- Gain xe nhân vào AudioSource, không chiếm UIVolume hoặc sửa AudioListener. Âm lượng tổng Main Menu vẫn là AudioListener.volume.
- Mute/0 dừng mọi nguồn ngay. Bỏ mute khôi phục loop theo state, không phát bù đề/còi/công tắc.
- Pause chỉ tác động nguồn xe, không bật AudioListener.pause toàn cục. UI vẫn phát ở timeScale 0.
- Disable/unload hủy playback/lịch cũ. Không DontDestroyOnLoad hoặc singleton âm xe; nhiều xe có bộ phát riêng cùng chia sẻ settings.
- Control âm xe dùng Click của UI, kể cả khi nhóm Vehicle đang mute. Refresh dùng SetValueWithoutNotify và không Click.

## 4. Dùng ở scene mới hoặc F16D về sau

1. Đọc rule, xem Pending Changes, checkout/lock scene/prefab theo 02.
2. F4D: dùng F4D_Drive.prefab, không copy WAV/code riêng cho từng scene.
3. Scene có một AudioListener tại camera; không thêm listener vào xe/nguồn âm.
4. Control volume/mute: đặt VehicleAudioSettingsUI trên RectTransform, builder gọi Build(width) trong Editor rồi lưu references. Dùng font/UiFactory và UiSprites.Persist như UI khác, runtime chỉ wire/refresh.
5. UI có một chủ UiAudio; không thêm service cạnh tranh với UI shell đang tồn tại.

Controller mới/F16D: gắn VehicleAudio trên root xe, serialize VS_F16D.asset trong Editor. Adapter đọc logic F16D thật rồi gửi:

~~~csharp
audio.SetState(new VehicleAudioState(
    enginePhase, rpm, engineLoad, gearIsReverse, fanPowered,
    speedKmh, gearIsDriving)); // D/L/R = true, N = false
// Tại sự kiện thao tác thực sự:
audio.Play(VehicleSound.Horn);
~~~

Gửi state sau khi controller cập nhật, không để audio sửa lại logic xe. Khi disable adapter gọi ResetPlayback(). F4DDriveAudio chỉ dùng với TractorController, không gắn lên F16D để giả lập controller chưa làm. Runtime không dùng UnityEditor/AssetDatabase tải bank; không thêm phụ thuộc AGVS.Vehicles → Training/UI.

Menu **AGVS → Âm thanh xe → Dựng bank từ WAV đã nhập** chỉ bổ sung reference trống, giữ clip/tuning cũ. **Gắn vào prefab và cảnh lái F4D** yêu cầu scene sạch/file đã checkout, thêm H/G nếu thiếu và giữ action/binding cũ. DriveSceneBuilder gọi lại cấu hình này khi dựng mới.

## 5. Nguồn/import

Xem Audio/Vehicles/VEHICLE_AUDIO_CREDITS.md, VEHICLE_AUDIO_MANIFEST.json và VEHICLE_AUDIO_QA.csv.

- 18 WAV giữ byte của bản đã chọn; WAV đề F4D tách nguyên mẫu PCM [0,110400) của bản đề+idle đã duyệt. Ghép PCM đề và idle khôi phục chính xác bản liền mạch, không lọc/gain/pitch/fade lại.
- Không dùng Run/Reverse demo F4D làm loop vì có ramp; dùng idle chuẩn bị loop và cao độ runtime theo tốc độ F4D (RPM cho N/F16D). Không nhập bản lùi đã trộn bíp để tránh bíp đôi hoặc đổi nhịp theo pitch.
- Import: Force To Mono bật, Normalize tắt, Decompress On Load/PCM, Preload bật, Load In Background tắt, giữ sample rate. Byte WAV trong Assets không đổi bởi importer.
- Máy/cabin F4D và bíp có nguồn CC0; còi theo Pixabay Content License. Máy F16D do người dùng tạo bằng ElevenLabs AI, Codex lọc nhiễu và dựng 5 trạng thái/loop theo yêu cầu. Người dùng xác nhận nguồn và yêu cầu check-in ngày 02/11/2026; không tự gán CC0 hoặc suy đoán gói tài khoản ElevenLabs. Bank F16D vẫn chờ scene/controller.

## 6. Kiểm tra/bàn giao

EditMode VehicleAudioTests kiểm tra 19 WAV/hash/import, bank/route, trọng số, input và settings độc lập UI. PlayMode VehicleAudioPlayTests kiểm tra đề/idle/RPM/lùi/tắt, hủy đề, pause khi DSP còn chờ, UI ở timeScale 0, hai bộ phát cùng settings, control Pause, còi/quạt, lên/xuống F4D không có tiếng cửa, unload/reload và bank F16D (gồm hai cue cửa) với bộ phát chung.

Hồi quy F4DDriveSmokeTests, MainMenuAudioTests, MainMenuSmokeTests, UiAudioSmokeTests và các nhóm khác khi liên quan. Test phím dùng bản sao InputSettings để nhận sự kiện ảo khi Unity không focus, khôi phục settings gốc trong finally; không sửa project InputSettings để test qua.

Console/cấu trúc sạch, không Missing Script/Prefab; giữ hash bộ UI/mixer/tuning và các thay đổi local khác. Trước check-in làm đầy đủ quy trình 01/02/04, hồ sơ nguồn và nhật ký 03. Số đếm/cue/isPlaying xác minh code, không thay thế nghe duyệt cabin/ngoại thất trên loa.
