# 06_UI_AUDIO_GUIDE.md — Bàn giao hệ thống âm thanh UI cho AI

> Cập nhật: **02/11/2026**. Đối chiếu với Unity **6000.6.5f1** và code trong project.
> Đọc cùng [00_READ_FIRST](./00_READ_FIRST.md), [01_PROJECT_RULES](./01_PROJECT_RULES.md),
> [02_VERSION_CONTROL](./02_VERSION_CONTROL.md), [03_PROGRESS](./03_PROGRESS.md) và [05 §9](./05_MATERIAL_CONVENTIONS.md#9-âm-thanh-giao-diện-ui-sfx-03-2810).
> Đây là hướng dẫn dùng và bảo trì **trạng thái hiện tại**, không phải đề xuất làm thêm tính năng.
> Yêu cầu mới của người dùng có ưu tiên cao hơn các quyết định cũ được ghi ở đây.

## Đồng bộ develop ngày 02/11/2026

Nhánh `/main/develop/FEAT-ui-sfx-03` đã nhận develop cs:128 theo yêu cầu người dùng. Giữ giao diện Design System v8, các thay đổi mô hình/demo/lái xe của develop và bộ 11 cue / 18 MP3 của nhánh âm thanh. Cài đặt âm UI nằm cùng camera trong trang **Esc → Cài đặt**; menu Tạm dừng giữ bố cục develop. Bốn nút tốc độ demo thay thanh trượt cũ: đổi nấc phát Click một lần, bấm lại nấc đang chọn hoặc đồng bộ bằng code im lặng. `UiFactory.Button` giữ tham số `icon` của develop và hai tham số đặt tên `playHoverSound` / `playClickSound` của nhánh âm thanh.

## 1. Đọc nhanh trước khi sửa

- Bộ hiện tại có **11 cue / 18 MP3**. Một cue là mã sự kiện, có thể chứa nhiều biến thể clip.
- Gọi âm qua **`AGVS.UI.UiAudio.Play(UiSound...)`**; dùng lại service, mixer và sound set hiện có.
- Chỉnh clip/chế độ/gain/pitch tại **`Assets/_AGVS/ScriptableObjects/Config/UiSoundSet.asset`**.
- Mỗi thời điểm chỉ có **một `UiAudio` hoạt động** làm chủ âm UI. Scene Single thông thường có một service theo cảnh.
- **Hover xe, con lăn camera, bắt đầu/chuyển bước demo, thông báo khám phá lần đầu đều không có âm riêng.**
- Pause, toggle, nút +/- tốc độ zoom, slider âm lượng/nút tốc độ demo dùng **Click**.
- Không nhập lại cue đã gỡ, đánh lại số enum, reset tuning hoặc sửa waveform MP3 chỉ để thêm một nơi phát âm.
- Không dùng các mục nhật ký cũ 20 cue/27 clip làm cấu hình hiện hành. Khi số liệu thay đổi, cập nhật file này và test tương ứng.

Các đường dẫn dưới đây tính từ **root project Unity**, hiện là `D:\unity\AGVS-Simuation-Unity`.
Không phụ thuộc thư mục làm việc tạm của AI hoặc lịch sử chat để tích hợp hệ thống.

## 2. File nào chịu trách nhiệm gì?

| Đường dẫn | Vai trò / khi nào cần mở |
| --- | --- |
| `Assets/_AGVS/Audio/UI/SFX_UI_*.mp3` | Các clip được đưa vào project; byte nguyên bản của nguồn |
| `Assets/_AGVS/Audio/AGVS_Mixer.mixer` | Master → UI / Vehicle / Ambience; expose `MasterVolume`, `UIVolume` bằng dB |
| `Assets/_AGVS/ScriptableObjects/Config/UiSoundSet.asset` | **Nguồn cấu hình thật**: list clip, Fixed/Random, clip cố định, volume và pitch từng cue |
| `Assets/_AGVS/Scripts/Runtime/UI/UiSoundSet.cs` | `UiSound`, ID đã serialize, cấu trúc Cue và thuật toán chọn clip |
| `Assets/_AGVS/Scripts/Runtime/UI/UiAudio.cs` | Service phát âm, quản lý nguồn, routing mixer, vòng đời theo cảnh |
| `Assets/_AGVS/Scripts/Runtime/UI/UiSoundPlaybackPolicy.cs` | Ưu tiên một cue/frame và chống lặp bằng thời gian unscaled |
| `Assets/_AGVS/Scripts/Runtime/UI/UiAudioSettings.cs` | Lưu/đọc volume và mute qua PlayerPrefs |
| `Assets/_AGVS/Scripts/Runtime/Training/UiHoverFx.cs` | Hover/Click tự động cho nút UI và hai cờ tắt âm riêng |
| `Assets/_AGVS/Scripts/Runtime/Training/UiFactory.cs` | Tạo nút kiểu UI hiện có; `Button()` trả về `UiHoverFx` |
| `Assets/_AGVS/Scripts/Runtime/Training/ExploreUI.Audio.cs` | UI cài đặt trong Pause, lưu volume/mute, cấu hình các nút có callback âm riêng |
| `Assets/_AGVS/Scripts/Runtime/Training/ExploreUI.cs`, `ExploreUI.Demo.cs` | Thẻ, Pause, toast, chuyển cảnh và slider demo |
| `Assets/_AGVS/Scripts/Runtime/Training/ExploreController.cs` | Các sự kiện nghiệp vụ: mode, khám phá, Complete, DemoEnd, H, tốc độ zoom |
| `Assets/_AGVS/Scripts/Runtime/Training/MainMenu/MainMenuUI.cs`, `MainMenuController.cs` | Âm nút/panel, điều hướng bàn phím, toast và chuyển cảnh Main Menu |
| `Assets/_AGVS/Scripts/Editor/UiAudioBuilder.cs` | Import/bank/mixer, installer bốn cảnh tìm hiểu và installer Main Menu riêng |
| `Assets/_AGVS/Scripts/Editor/UiSoundCueDrawer.cs` | Inspector tiếng Việt cho Cue |
| `Assets/_AGVS/Audio/AUDIO_CREDITS.md` | Link nguồn và giấy phép từng clip đang dùng |
| `Assets/_AGVS/Audio/AUDIO_QA.csv` | Hash nguồn/project, thời lượng, số mẫu, sample rate, số kênh |
| `Assets/_AGVS/Audio/UI_SFX_03_REVIEW.md` | Hướng dẫn nghe duyệt trạng thái hiện hành |

Runtime âm thanh thuộc assembly **`AGVS.UI`**; UI khám phá và `UiFactory`/`UiHoverFx` thuộc **`AGVS.Training`**.
Module gọi `UiAudio` cần reference `AGVS.UI`. Tái dùng `UiFactory` cần dependency `AGVS.Training`.
**Không thêm `AGVS.UI → AGVS.Training`**: Training đã phụ thuộc UI, làm vậy sẽ tạo vòng assembly.
Mẫu dùng uGUI bên dưới phù hợp đặt trong `Scripts/Runtime/Training/<Scene>/`; module khác phải có reference uGUI/TMP cần thiết.
Mọi code `AssetDatabase`, `EditorSceneManager`, `Undo` phải nằm trong Editor hoặc chạy trong MCP Editor, không đặt vào Runtime.

## 3. Bản đồ cue hiện tại

Tên clip ở bảng bỏ tiền tố `SFX_UI_` và đuôi `.mp3` cho gọn. Không đổi tên file chỉ để làm số thứ tự liên tục.

| `UiSound` | ID cố định | Clip hiện có | Nơi dùng / ý nghĩa hiện tại |
| --- | ---: | --- | --- |
| `Hover` | 0 | `Hover_01`, `Hover_02`, `Hover_03` | Chuột đi vào **nút UI** qua `UiHoverFx`; bàn phím/gamepad đổi focus mục, bài học, thẻ xe trong Main Menu. Không phát mỗi frame hay trên mesh xe |
| `Click` | 1 | `Click_01`, `Click_02`, `Click_03` | Nút thông thường; mở/đóng Pause; Đảo trục X; H đổi nhãn; +/- tốc độ zoom trong Pause; slider âm lượng/nút tốc độ demo; bỏ mute; hủy demo; mở/đóng trang và modal Main Menu, stepper cài đặt |
| `CardOpen` | 3 | `Card_Open_01`, `Card_Open_02` | `ExploreUI.ShowCard` / `ShowDetail` khi thẻ hoặc bảng chi tiết thực sự chuyển sang mở |
| `CardClose` | 4 | `Card_Close_02` | `HideCard` / `HideDetail` khi đang mở; đây không phải cue đóng mọi panel |
| `ModeSelect` | 7 | `Mode_Select_01` | `ExploreController.OnStart`: chọn chế độ từ màn giới thiệu; hiện không tự phát ở mọi lần đổi mode khác |
| `Complete` | 12 | `Complete_01` | Khám phá đủ N/N bộ phận; ưu tiên hơn âm thông thường |
| `DemoEnd` | 15 | `Demo_End_01` | `OnDemoFinished(true)` khi demo hoàn tất; hủy demo dùng Click |
| `ToastInfo` | 16 | `Toast_Info_01`, `Toast_Info_02` | `ExploreUI.Toast` thông thường khi cho phép âm; ví dụ thông báo ngồi ghế / thông tin điều khiển. **Không dùng cho thông báo “Đã khám phá” lần đầu**. Main Menu dùng cho thông báo tính năng đang phát triển |
| `ToastWarning` | 17 | `Toast_Warning_01` | `Toast` có màu `UiFactory.Warn` hoặc `UiTheme.Danger`, ví dụ cảnh báo của điều khiển xe hoặc Main Menu chưa nối máy chủ khi tham gia lớp |
| `Error` | 18 | `Error_01` | Có sẵn trong catalog cho luồng lỗi gọi trực tiếp; chưa có lời gọi tự động trong các controller hiện tại |
| `Transition` | 19 | `Transition_01`, `Transition_02` | `ExploreUI.FadeThrough` / `MainMenuUI.FadeToBlack` cho chuyển tiếp có fade; không tự phát chỉ vì gọi `SceneManager.LoadScene` |

**Volume, pitch, Fixed/Random và clip đang chọn phải đọc từ asset/live Inspector lúc làm task.**
Không ghi đè theo giá trị nhớ từ chat hoặc theo mặc định của builder.
Builder chỉ đặt mặc định cho cue mới: Hover volume 0,16; cue khác 0,35; Hover/Click pitch variation 0,03, cue khác 0.
Đó không phải cam kết rằng người dùng vẫn giữ các mức mặc định này.

### Những chỗ được yêu cầu im lặng hoặc thay bằng Click

| Sự kiện | Hành vi cần giữ |
| --- | --- |
| Hover con trỏ/tâm ngắm từ bộ phận xe này sang bộ phận khác | Im lặng; vẫn highlight và cập nhật UI |
| Lăn chuột zoom ngoại thất, cabin, Khám phá tự do | Im lặng ở mọi mức, camera vẫn zoom bình thường |
| Mở bộ phận mới lần đầu | Không phát SelectPart hay ToastInfo; thông báo **chữ** và tiến độ vẫn hiện. CardOpen có thể phát nếu thẻ thực sự được mở |
| Mở lại bộ phận đã xem | Không tính khám phá lại, không phát thông báo khám phá mới |
| Đủ N/N | Phát Complete; toast hoàn thành chỉ hiện chữ để không chồng âm |
| Bắt đầu / chuyển bước demo | Không có DemoPlay / DemoStep; Click của nút UI, nếu có, là hành vi nút riêng |
| Mở/đóng Pause; thao tác từng dùng Toggle | Click; không khôi phục PanelOpen/Close hoặc ToggleOn/Off |
| +/- tốc độ zoom trong Pause | Click **cả khi đã chạm giới hạn** |
| Slider âm lượng và tốc độ demo | Click khi giá trị/nấc đổi; giữ yên, bấm lại nấc đang chọn hoặc đồng bộ bằng code không phát thêm |
| Bật mute hoặc kéo volume về 0 | Im ngay; không cố phát âm xác nhận xuyên qua mute. Bỏ mute phát Click nếu volume > 0 |
| H đổi nhãn | Click; toast kèm theo `playSound: false` để ToastInfo không che Click |

Các ID đã gỡ: **2 SelectPart; 5/6 PanelOpen/Close; 8/9 ToggleOn/Off; 10 SliderTick; 11 Progress; 13 DemoPlay; 14 DemoStep**.
Giữ các khoảng trống này. Chỉ khôi phục một hành vi đã bỏ khi người dùng thực sự yêu cầu lại.

## 4. Phát âm đúng cách

```csharp
using AGVS.UI;

// Gọi ở sự kiện, không gọi liên tục trong Update.
UiAudio.Play(UiSound.Click);
UiAudio.Play(UiSound.Complete);
```

`Play()` **xếp một yêu cầu**, âm thực sự được chọn/phát trong `LateUpdate`.
Không dùng `AudioSource.PlayClipAtPoint`, tạo nguồn mới mỗi lần bấm hoặc phát thẳng clip từ controller để lách mixer/policy.

### Ưu tiên và chống lặp

| Ưu tiên | Cue |
| ---: | --- |
| 0 | Hover |
| 1 | Click |
| 2 | CardOpen / CardClose |
| 3 | ToastInfo |
| 6 | ModeSelect / DemoEnd / Transition |
| 8 | Complete / ToastWarning / Error |

Một frame chỉ lấy cue ưu tiên cao nhất; cùng mức thì yêu cầu tới sau thắng.
Ví dụ Click + CardOpen cùng frame chỉ phát CardOpen. ToastInfo cũng có thể che Click:
muốn chỉ Click mà vẫn hiện toast thì dùng `playSound: false` như phím H.
Đây là lựa chọn có chủ ý, không phải mất callback âm.

Cooldown theo **mã cue**, không theo clip biến thể: Hover 60 ms, các cue khác 40 ms, dùng thời gian unscaled.
Chỉ ghi mốc khi thực sự phát; yêu cầu bị bỏ không xếp hàng phát bù.
Các âm đã bắt đầu ở frame trước vẫn có thể chồng với âm mới; ưu tiên một/frame không có nghĩa toàn hệ chỉ còn một âm đang chạy.

Một nguồn chính giữ pitch 1 cho cue không dao động. Cue có pitch variation mượn nguồn rảnh riêng, tạo thêm khi cần, tối đa 32 nguồn pitch.
Đổi pitch trên cùng AudioSource sẽ đổi giọng cả âm đang chạy, nên không gộp chúng về một nguồn rồi đổi pitch mỗi lần Play.
Không Stop âm cũ khi nhận cue mới. Hết nguồn pitch thì bỏ yêu cầu mới; mute/0/disable/unload mới dừng toàn bộ nguồn.

### Nút UI và toast

`UiFactory.Button()` trả về **`UiHoverFx`**, không phải `UnityEngine.UI.Button`.
`UiHoverFx.OnPointerEnter` phát Hover một lần khi đi vào, `OnPointerClick` phát Click rồi gọi `Clicked`.
Subscribe `Clicked` để chạy nghiệp vụ; không thêm một Click nữa trong callback nếu nút đã tự phát.

```csharp
// Trong builder/controller UI thuộc AGVS.Training, sau khi đã cấu hình font/sprite UI.
var button = UiFactory.Button(parent, "Confirm", "Xác nhận",
    UiFactory.GlassLight, UiFactory.AccentSoft, UiFactory.TextPrimary,
    playHoverSound: true, playClickSound: false);

button.Clicked += () =>
{
    // Nút này tắt Click tự động, callback là nơi duy nhất phát Click.
    UiAudio.Play(UiSound.Click);
    // Thực hiện nghiệp vụ của scene ở đây.
};
```

Inspector có `Play Hover Sound` / `Play Click Sound` độc lập. Tắt âm không tắt hiệu ứng hình ảnh hoặc callback.
Các nút chuyên biệt của ExploreUI được `PrepareAudioControls()` tắt Click chung vì callback đã phát Click.
Nếu dùng nút uGUI thông thường, wire `onClick` tới `UiAudio.Play(Click)` ở một nơi; Hover phải có handler PointerEnter riêng.
Không gắn handler Hover lên collider/mesh xe.

`ExploreUI.Toast(message, dot, seconds, playSound)` mặc định bật âm:
Warn/Danger → ToastWarning, màu khác → ToastInfo. Đây là API của ExploreUI, không phải service toast dùng chung mọi scene.

```csharp
// Bên trong luồng đã có tham chiếu ExploreUI:
ui.Toast("Đã cập nhật tùy chọn", playSound: false); // hiện chữ, không có âm toast
```

`ExploreController.OnDiscovered` đã đặt `playSound: false` cho cả “Đã khám phá” và toast hoàn thành.
Đừng bỏ tham số này khi sửa nội dung thông báo. Complete được phát riêng khi đủ N/N.

## 5. Thay âm, thêm biến thể, chỉnh một cue

### Chỉ đổi clip đang nghe

1. Chọn `UiSoundSet.asset` → mở cue, ví dụ Click hoặc ToastInfo.
2. Giữ các clip trong **Danh sách âm**; chọn **Cách phát = Cố định** rồi chọn **Âm cố định** theo tên clip.
3. Chọn **Ngẫu nhiên** để dùng lại list. Thuật toán bỏ ô trống, tránh clip vừa phát khi có lựa chọn khác.
4. Chỉnh **Âm lượng** riêng hoặc **Dao động cao độ**. Pitch variation = 0 giữ cao độ nhất quán; chọn Fixed không tự tắt pitch variation.
5. Lưu asset trong Editor. Nhập lại phải giữ các lựa chọn này.

Fixed lưu tham chiếu AudioClip, không phải chỉ số: đổi thứ tự list vẫn giữ đúng clip.
Clip cố định không còn trong list → runtime dùng clip hợp lệ đầu tiên; list rỗng → im lặng.
Nếu muốn tắt một ngữ cảnh, sửa nơi gọi hoặc dùng `playSound: false`, không xóa clip dùng chung với nơi khác.

### Thêm / thay file trong một cue đang có

1. Xác minh nguồn/giấy phép và cập nhật `AUDIO_CREDITS.md`; không đưa file chưa rõ nguồn vào check-in.
2. Dùng tên `SFX_UI_<Code>_<nn>.mp3`, Code đúng `UiAudioBuilder.ClipCodes`, ví dụ `SFX_UI_Toast_Info_03.mp3`.
3. Chuẩn bị thư mục nguồn **đầy đủ các clip active hiện có**, cộng biến thể mới; dùng menu **AGVS → Âm thanh UI → Nhập bộ âm thanh và dựng mixer**.
4. Xem cue trong Inspector, xác minh clip mới có trong list và tuning cũ còn nguyên. Thêm clip không tự đổi Fixed thành Random.
5. So hash/thời lượng trong AUDIO_QA và cập nhật số clip trong test/tài liệu nếu thực sự tăng bộ âm.

**Giới hạn của importer hiện tại cần biết:**

- `Import(folder)` chỉ nhận prefix trong whitelist, copy đè file trùng tên, giữ `.meta`/GUID ở đường dẫn hiện có.
- `BuildAssets()` quét clip trong thư mục project để cập nhật list; giữ mode, fixed clip, gain, pitch của cue đã tồn tại.
- QA được dựng từ **các file được nhập trong folder nguồn của lần đó**, không tự gộp toàn bộ project. Nhập một folder chỉ có một clip sẽ làm QA thiếu các clip còn lại. Dùng bộ nguồn đầy đủ, hoặc sửa importer có chủ đích nếu task cần import từng phần.
- File thiếu trong source folder không tự bị xóa khỏi project. Muốn gỡ clip thì xử lý riêng qua Unity và cập nhật refs/report.
- `BuildAssets()` cũng cập nhật mixer/exposed parameters MasterVolume và UIVolume; đối chiếu cấu hình mixer nếu scene có custom mixer riêng.

### Quy ước import đã được người dùng chốt

| Thuộc tính | Giá trị |
| --- | --- |
| File trong Assets | MP3 nguyên bản; hash trùng nguồn |
| Force To Mono / Normalize | Bật / Tắt |
| Load Type | Decompress On Load |
| Compression | PCM cho bộ UI hiện tại, giải mã trong Library; không đổi file Assets thành WAV |
| Preload Audio Data / Load In Background | Bật / Tắt |

Không cắt khoảng lặng/nội dung, giới hạn thời lượng, fade, đổi gain waveform hoặc chuyển WAV để “tối ưu” nếu chưa có yêu cầu mới.
Chỉnh mức nghe qua Cue/mixer. Thay file giữ cùng tên/path sẽ giữ GUID nhưng thay nội dung âm; đảm bảo đó là ý định của task.

### Khi cần một loại cue hoàn toàn mới

- Tái dùng cue cùng ý nghĩa trước; thêm biến thể không cần thêm enum.
- Nếu thật sự cần cue mới: thêm ID **mới chưa dùng** (hiện ID lớn nhất 19, số mới đầu tiên là 20), không đánh lại ID cũ và không dùng lại ID đã gỡ.
- Thêm mã file vào `UiAudioBuilder.ClipCodes`; thêm file nguồn và credits; đánh giá priority/cooldown trong `UiSoundPlaybackPolicy`.
- Gắn ở đúng sự kiện thay đổi trạng thái, không mỗi frame; chạy builder và kiểm tra vẫn giữ tuning cue cũ.
- Cập nhật test contract ID, số cue/clip và số dòng QA trong `UiAudioTests`, cùng bảng ở tài liệu này.
- Gỡ một cue thì ngừng các lời gọi, loại khỏi enum/map mà giữ khoảng trống ID, loại refs trong sound set, rồi xóa asset qua Unity khi đã kiểm tra không còn tham chiếu.

## 6. Tích hợp vào một scene khác

### 6.1. Chọn service và bank trước

Các scene đang được gắn sẵn:

- `Assets/_AGVS/Scenes/Apron/Drive/Apron_F4D_Drive.unity`
- `Assets/_AGVS/Scenes/Core/MainMenu.unity`
- `Assets/_AGVS/Scenes/Training/F4D_Explore.unity`
- `Assets/_AGVS/Scenes/Training/F16D_Explore.unity`
- `Assets/_AGVS/Scenes/Training/Towbar_Explore.unity`
- `Assets/_AGVS/Scenes/Training/Dolly_Explore.unity`

Ở bốn scene tìm hiểu, `UiAudio` nằm cùng GameObject với `ExploreUI`; bank được gán sẵn qua field serialize.
Main Menu dùng một `UiAudio` trên GameObject `MainMenuUI`, tham chiếu cùng bank, không thêm ExploreUI.
Cảnh lái F4D dùng một UiAudio trên DriveHud cho nút/Pause/cài đặt. Âm xe chạy qua VehicleAudio/nhóm Vehicle riêng; xem [07_VEHICLE_AUDIO_GUIDE.md](./07_VEHICLE_AUDIO_GUIDE.md). Không thêm âm cơ khí vào UiSoundSet.
Menu **Gắn vào Main Menu** gọi `InstallMainMenu()` riêng; `MainMenuSceneBuilder` cũng gọi `ConfigureMainMenu(ui)` để dựng lại vẫn có âm. Chỉ cấu hình service/nút, không nhập lại MP3, dựng mixer hoặc reset tuning.
Menu **Gắn vào bốn cảnh tìm hiểu** chỉ chạy `ScenePaths` cố định và cần ExploreUI.
**Không dùng menu đó để gắn một scene menu/HUD tùy ý**, và không dựng thêm cả ExploreUI chỉ để có âm.

Với scene mới:

1. Đọc rule, kiểm tra nhánh UVC/Pending Changes, checkout/lock scene theo 02 trước khi sửa.
2. Dùng MCP đọc trạng thái Editor và scene; bảo toàn các thay đổi chưa lưu. Không sửa YAML `.unity/.prefab` bằng tay.
3. Chọn một GameObject UI/root tồn tại suốt scene làm chủ `UiAudio`; tạo service nếu chưa có, tái dùng nếu đã có.
4. Gán `UiSoundSet.asset` vào field **Sound Set** trong Inspector hoặc gọi `Configure(set)` ở Editor rồi lưu scene.
5. Đảm bảo có một AudioListener đang hoạt động, thường ở camera chính; không thêm listener vào từng nút/service âm.
6. Wire các sự kiện UI/nghiệp vụ bằng các cue ở mục 3. Chỉ âm thanh phù hợp ngữ cảnh mới được thêm vào scene mới.
7. Nếu cần volume/mute UI, làm theo 6.3; thêm scene vào Build Profiles nếu task cần chạy/build qua scene đó.

`UiAudio` là **scene-local**, không dùng DontDestroyOnLoad. Nó tự tạo AudioSource lúc Awake;
không cần đặt sẵn một AudioSource cho mỗi cue hoặc serialize nguồn tạo lúc Play vào scene.
Một static `_current` phục vụ `Play()`: nhiều service active cùng lúc sẽ tranh quyền, component không tự cưỡng chế singleton toàn project.
Với load Additive hoặc UI shell tồn tại xuyên cảnh, xác định **một chủ âm UI active duy nhất**; scene con không thêm một service cạnh tranh.

### Main Menu: mapping đã gắn

- `UiHoverFx` phát Hover trên nút; điều hướng bàn phím/gamepad đổi focus dùng Hover.
- Mở/đóng S-02, S-09, Tham gia lớp, Cài đặt, Thoát dùng Click tại nơi trạng thái thực sự đổi. Nút có callback riêng tắt Click chung qua `MainMenuUI.PrepareAudioControls()`.
- Stepper cài đặt dùng Click; phím trái/phải trong Cài đặt giữ chức năng đổi âm lượng tổng và có Click.
- `MainMenuUI.Toast(message, seconds, warning)` dùng ToastInfo mặc định, ToastWarning khi `warning: true`; callback chọn bài/tiếp tục dùng Transition khi có fade hoặc cue của trang/thông báo tương ứng.
- Vào scene, cập nhật role/dữ liệu/cài đặt và gọi lại cùng trạng thái panel im lặng. `FadeFromBlack` khi vào scene không có cue.
- Dùng lại `agvs.audio.ui` / `agvs.audio.mute` và mixer UI. Âm lượng tổng của Main Menu vẫn là `MainMenuSettings` → `AudioListener.volume`; không đổi thành âm lượng riêng nhóm UI.

### 6.2. Mẫu lệnh gắn bank vào scene đang mở

Đây là **mẫu chạy trong Unity Editor qua MCP `execute_code`**, chưa phải menu/method có sẵn trong project.
Mẫu không gọi khi đang Play; cần scene đã lưu và sạch. Nếu dùng bank riêng, điều chỉnh theo yêu cầu thay vì ghi đè bank có sẵn.

```csharp
// Mẫu method body cho execute_code. Không đưa UnityEditor vào Runtime.
if (UnityEditor.EditorApplication.isPlayingOrWillChangePlaymode)
    throw new System.InvalidOperationException("Thoát Play trước khi gắn âm vào scene.");

var scene = UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene();
if (!scene.IsValid() || !scene.isLoaded || string.IsNullOrEmpty(scene.path) || scene.isDirty)
    throw new System.InvalidOperationException("Lưu scene đang làm trước khi chạy mẫu.");

var bank = UnityEditor.AssetDatabase.LoadAssetAtPath<AGVS.UI.UiSoundSet>(
    "Assets/_AGVS/ScriptableObjects/Config/UiSoundSet.asset");
if (bank == null) throw new System.InvalidOperationException("Thiếu bank âm UI.");

AGVS.UI.UiAudio audio = null;
foreach (var candidate in UnityEngine.Object.FindObjectsByType<AGVS.UI.UiAudio>(
    UnityEngine.FindObjectsInactive.Include, UnityEngine.FindObjectsSortMode.None))
{
    if (candidate.gameObject.scene != scene)
    {
        if (candidate.isActiveAndEnabled)
            throw new System.InvalidOperationException("Scene khác đang sở hữu UiAudio active; xử lý chủ âm Additive trước.");
        continue;
    }
    if (audio != null) throw new System.InvalidOperationException("Scene có nhiều UiAudio; chọn một chủ âm trước.");
    audio = candidate;
}

if (audio != null && audio.SoundSet != null && audio.SoundSet != bank)
    throw new System.InvalidOperationException("Scene có bank riêng; xác định bank cần dùng trước khi thay.");
if (audio == null)
{
    var owner = new UnityEngine.GameObject("UIAudio"); // nằm trong active scene
    UnityEditor.Undo.RegisterCreatedObjectUndo(owner, "Gắn âm UI");
    audio = UnityEditor.Undo.AddComponent<AGVS.UI.UiAudio>(owner);
}
UnityEditor.Undo.RecordObject(audio, "Gán bank âm UI");
audio.Configure(bank);
UnityEditor.EditorUtility.SetDirty(audio);
UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(scene);
if (!UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene))
    throw new System.InvalidOperationException("Chưa lưu được scene.");
return "Đã gán UiSoundSet; kiểm tra một UiAudio active và AudioListener khi Play.";
```

Sau khi gắn, xác minh owner **active/enabled** và đúng scene. `Awake` của UiAudio load Settings;
`Start` mới áp dụng mixer. Không gọi SetFloat từ Awake thay cho Start khi sửa service.
Scene không cần phụ thuộc `ExploreController` để gọi `UiAudio.Play()`.
Bank phải là tham chiếu serialized trong scene/prefab để vào build; không dùng AssetDatabase tải bank trong Player.

### 6.3. Volume/mute ở scene mới

Các key dùng chung theo máy: **`agvs.audio.ui`** (0–1), **`agvs.audio.mute`** (0/1).
Mặc định chỉ khi chưa lưu là volume 0,7, mute false. Mute giữ mức volume đã chọn.
`UIVolume = 20 log10(volume)`; volume 0 hoặc mute dùng −80 dB.

Mẫu dưới đây là helper **tùy chọn cho scene mới**, chưa được thêm vào Runtime. Gán đủ references trong Inspector;
Slider dùng min 0, max 100, wholeNumbers true; Toggle có nghĩa `isOn = đang tắt tiếng`.

```csharp
using AGVS.UI;
using UnityEngine;
using UnityEngine.UI;

namespace AGVS.Training
{
    public sealed class SceneUiAudioSettings : MonoBehaviour
    {
        [SerializeField] private UiAudio _audio;
        [SerializeField] private Slider _volume;
        [SerializeField] private Toggle _mute;

        private void Start()
        {
            // UiAudio.Awake đã load Settings; đồng bộ giao diện không phát âm.
            _volume.SetValueWithoutNotify(_audio.Settings.Volume * 100f);
            _mute.SetIsOnWithoutNotify(_audio.Settings.Muted);
            _volume.onValueChanged.AddListener(ChangeVolume);
            _mute.onValueChanged.AddListener(ChangeMute);
        }
        private void ChangeVolume(float percent)
        {
            var value = Mathf.Clamp01(percent / 100f);
            if (Mathf.Approximately(value, _audio.Settings.Volume)) return;
            _audio.Settings.Volume = value;
            SaveAndApply();
            UiAudio.Play(UiSound.Click); // về 0 thì service giữ im lặng
        }
        private void ChangeMute(bool muted)
        {
            if (_audio.Settings.Muted == muted) return;
            _audio.Settings.Muted = muted;
            SaveAndApply();
            UiAudio.Play(UiSound.Click); // bật mute im; bỏ mute mới nghe Click
        }
        private void SaveAndApply()
        {
            _audio.Settings.Save();
            _audio.ApplySettings();
        }
        private void OnDestroy()
        {
            if (_volume != null) _volume.onValueChanged.RemoveListener(ChangeVolume);
            if (_mute != null) _mute.onValueChanged.RemoveListener(ChangeMute);
        }
    }
}
```

Thay đổi **Settings của service đang hoạt động**, rồi Save/Apply; chỉ tạo một `UiAudioSettings.Load()` khác và Save sẽ không tự cập nhật service đang chạy.
Đừng gắn thêm Click tự động vào các control đã phát Click trong callback.
Nếu tái dùng UiFactory để dựng UI, còn phải setup font/icon và lưu sprite sinh bằng `UiSprites.Persist` ở builder như quy ước UI hiện có.

MasterVolume được expose sẵn nhưng UiAudio chỉ điều khiển UIVolume. Main Menu hiện vẫn có âm lượng tổng qua `AudioListener.volume`;
thêm âm vào scene mới không đồng nghĩa thay cơ chế âm lượng tổng. Vehicle/Ambience dành cho âm xe/môi trường, không đưa chúng vào bank UI.

## 7. Kiểm tra và tìm lỗi

### Kiểm tra sau thay đổi

- Console không lỗi compile/Missing Script/clip, cấu trúc project hợp lệ; scene mới có một UiAudio owner và listener đúng.
- Play nhiều lần/chuyển cảnh: không nhân service hoặc để đuôi âm cảnh cũ chạy tiếp.
- Volume 100 → 0 → mức bất kỳ, mute/unmute, thoát Play vào lại: giữ đúng PlayerPrefs; UI vẫn phát khi `timeScale = 0`.
- Fixed/Random, clip cố định, gain/pitch cũ được giữ; MP3/hash/thời lượng/credits đúng nếu có đổi asset.
- Các điểm im lặng ở mục 3 không bị khôi phục âm do tái dùng một mẫu cũ.
- Chạy test phù hợp thay đổi; trước check-in hoàn thành bộ kiểm tra theo 01/02, cập nhật 03 và tài liệu hiện hành.

Các test cần tìm:

| Nhóm | Nội dung |
| --- | --- |
| EditMode `UiAudioTests`, `UiClipSelectionTests`, `UiSoundPlaybackPolicyTests` | ID/cue/clip/import/hash, Fixed/Random/fallback, PlayerPrefs, priority/cooldown 20 ms và biên |
| PlayMode `UiAudioSmokeTests` | Bank/mixer/settings bốn cảnh, clip cố định, MP3 phát đủ đuôi |
| PlayMode `UiAudioInteractionTests` | Nút, slider/Pause Click, ToastInfo khác vẫn dùng được, khám phá mới không ToastInfo, Complete, demo im lúc bắt đầu/chuyển bước |
| PlayMode `ZoomWheelAudioTests` | Con lăn vẫn zoom, hoàn toàn không phát âm |
| PlayMode `MainMenuAudioTests`, `MainMenuSmokeTests` | Một service/listener, routing bank, Hover/Click chuột và bàn phím, panel không Click trùng, toast/priority, mute/settings, timeScale 0, chuyển cảnh và vòng đời service |

Mẫu tham số MCP `run_tests` cho nhóm âm thanh; lấy `job_id` từ kết quả thật rồi dùng `get_test_job`, không coi “job started” là đã qua:

```json
{
  "mode": "PlayMode",
  "test_names": [
    "AGVS.Tests.UiAudioSmokeTests",
    "AGVS.Tests.UiAudioInteractionTests",
    "AGVS.Tests.ZoomWheelAudioTests"
  ],
  "include_failed_tests": true,
  "init_timeout": 120000
}
```

Hiện test contract còn hardcode **11 cue / 18 clip / 19 dòng QA gồm header** và danh sách ID.
Khi thêm/gỡ asset có chủ đích, cập nhật các kỳ vọng này; không xóa assert để che mismatch.
Không đóng đinh số test của một lần chạy cũ vào lời báo cáo mới. Xem kết quả thực tế và ghi phạm vi đã chạy vào 03_PROGRESS.

### Không nghe thấy âm: kiểm tra theo thứ tự

1. Owner UiAudio active? Sound Set đúng? Cue có clip hợp lệ? Tuning cue có volume 0 không?
2. Settings volume/mute, UIVolume mixer, nhóm output UI; kiểm tra cả `AudioListener.volume` của Main Menu.
3. Có listener active không? Có nhiều UiAudio tranh `_current` khi Additive không?
4. Cờ Play Hover/Click Sound của UiHoverFx có đang tắt vì callback chuyên biệt không?
5. Yêu cầu có bị cue ưu tiên cao hơn cùng frame hoặc cooldown bỏ không? Đây là hành vi dự kiến.
6. Có phải một điểm im lặng đã chốt (camera wheel, khám phá lần đầu, demo start/step) không?

`PlayedCount`, `LastPlayed`, `LastClip` của UiAudio hỗ trợ kiểm tra runtime; không phản ánh toàn bộ lịch sử và không chứng minh âm đã nghe được trên loa.
Ví dụ cue volume 0 vẫn có thể được gửi tới nguồn và tăng PlayedCount. `UiAudio.Play()` thiếu service/bank/clip có thể im lặng mà không log lỗi.

## 8. Hoàn tất để AI sau tiếp tục được

Sau thay đổi, cập nhật **file này** nếu mapping/quy tắc/quy trình đổi; cập nhật credits/QA nếu asset đổi;
ghi rõ file, cách test và kết quả thật trong `03_PROGRESS.md`.
Đổi tên/di chuyển/xóa asset qua Unity; giữ file + `.meta` cùng nhau, kiểm tra refs trước xóa.
Không reset PlayerPrefs hoặc tuning người dùng để làm test dễ qua; fixture phải phục hồi những gì nó sửa.
Theo quy trình UVC của 02; không tự merge. Hiện phần âm thanh đang được review chung trên task UI-SFX-03 theo chỉ định người dùng.
