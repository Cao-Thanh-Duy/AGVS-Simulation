# 05_MATERIAL_CONVENTIONS.md — Quy ước dùng material (Unity)

> Thuộc bộ [`Agent-Rules/`](./00_READ_FIRST.md). Đọc trước khi thêm/sửa model, material, texture hay prefab.

Áp dụng cho mọi asset trong project (URP 17.6, Unity 6000.6, Linear color space). Rút ra từ 304 material và 239 texture đang có trong `Assets/_AGVS/Art` (bộ kho hàng lấy từ project "Simulation stuffs" và xe F4D, Green_Towbar). Pipeline của dự án là `Assets/Settings/PC_RPAsset` (01 §2).

## 1. Cấu trúc thư mục

| Thư mục | Chứa gì | Quy tắc |
|---|---|---|
| `Assets/Settings/Global Volume Profile.asset` | Volume hậu kỳ của bộ kho hàng (tonemapping, bloom, color adjustments) | Dùng cho Global Volume trong cảnh. `URP_Asset`/`URP_Renderer` cùng thư mục chỉ là bản tham khảo, dự án chạy `PC_RPAsset` |
| `Assets/_AGVS/Art/Models/Warehouse/` | FBX export từ Simulation stuffs | Không sửa trực tiếp; mọi chỉnh sửa làm trên prefab |
| `Assets/_AGVS/Art/Materials/Warehouse/<nhóm>/` | Material dùng chung của kho hàng | Một material dùng cho nhiều prefab thì đặt ở nhóm chung, không nhân bản |
| `Assets/_AGVS/Art/Materials/Warehouse/_FromSourceFBX/` | Material tách ra từ FBX gốc (trước đây nằm nhúng) | Có thể chỉnh, nhưng ưu tiên chuyển sang shader `shdr_basic_01` khi làm lại |
| `Assets/_AGVS/Art/{Shaders,Textures}/Warehouse/`, `Art/Textures/HDRI/` | Shader graph, texture, skybox | Giữ nguyên GUID (đã đồng bộ với `[Notes]/SourceMirror`) |
| `Assets/_AGVS/Art/{Models,Materials,Textures}/Vehicles/<xe>/` | Xe và thiết bị sân bay (Green_Towbar...) | Mỗi xe một thư mục con trong từng loại Art |
| `Assets/_AGVS/Art/Models/Vehicles/F4D/{Src,Material,Texture}/` | Xe F4D: `Src/F4D.fbx` (mét, Y lên, đầu xe +Z, mọi transform = 0), material `M_F4D_*` và texture `T_F4D_*` tách từ FBX | Import: Extract Textures → `Texture/`, Extract Materials → `Material/` (Search *Everywhere*); URP không tự gán texture → gán `_BaseMap` theo tên `M_F4D_X` ↔ `T_F4D_X`. Kính/đèn (`M_F4D_Glass`, `M_F4D_Light_*`) để Transparent. Thư mục cũ `Materials/Vehicles/F4D`, `Textures/Vehicles/F4D` thuộc FBX trước, không còn dùng |
| `Assets/_AGVS/Art/Models/Equipment/<Thiết bị>/{Src,Material}/` | Thiết bị kết nối (cần kéo đẩy `Towbar`, dolly `Dolly`): `Src/<Thiết bị>.fbx` xuất từ `AGVS_Model_3D/Equipment/<Thiết bị>/01_Export` (script Blender `02_Blender/build_*.py`), material URP Lit `M_<Thiết bị>_*` | Không sửa FBX trong Unity — sửa script Blender rồi xuất lại; `EquipmentExploreBuilder` đặt import (Bake Axis Conversion, remap material theo tên) và tạo prefab `Prefabs/Equipment/<Thiết bị>.prefab`. `Art/Models/Vehicles/Green_Towbar` là model gốc cũ (giữ cho `AssetShowcase`) |
| `Assets/_AGVS/Prefabs/{Environment/Warehouse,Vehicles}/<nhóm>/` | Prefab chuẩn (Prefab Variant của FBX) | Kéo vào scene **chỉ** từ đây, không kéo FBX trực tiếp |
| `Assets/_AGVS/Art/{Shaders,Materials}/Training/`, `Art/Textures/UI/` | Shader/material làm sáng bộ phận (`AGVS/PartHighlight`, `M_PartHighlight`), logo AGVS cho UI | Logo import dạng Sprite, Max Size 1024 (builder F16D tự đặt) |
| `Assets/_AGVS/Art/Fonts/<Font>/` | File font (.ttf + giấy phép, vd. `BeVietnamPro/OFL.txt`) và TMP Font Asset `<Font>-<Weight> SDF.asset` | Chỉ font giấy phép mở (OFL…), KHÔNG chép font Windows; tạo lại SDF bằng menu AGVS ▸ UI ▸ Tạo font TMP tiếng Việt. Font Asset để **Static** (không Dynamic, không Clear Dynamic Data On Build) — Dynamic làm Unity tự sửa file trên mỗi máy, gây xung đột UVC. Thay đổi tự sinh của `*SDF.asset` bị **ẩn** bằng `hidden_changes.conf` ở gốc workspace; check-in font có chủ ý thì bật "Show hidden changes" |
| `Assets/_AGVS/Art/Textures/UI/T_UI_Mouse_*`, `T_UI_Mouse_Atlas`, `TMP_MouseIcons.asset` | Icon chuột (trái, phải, con lăn, rê) cho hướng dẫn: sprite riêng cho hàng phím, atlas 4 ô 256 px → TMP Sprite Asset để chèn giữa chữ (`<sprite name="mouse_left|mouse_right|mouse_wheel|mouse_move">`) | Atlas: Default, không mipmap, không nén; sprite asset do `UiMouseSpriteAssetBuilder` dựng (không sửa tay); vẽ lại icon thì xuất lại cả atlas đúng thứ tự ô |
| `Assets/_AGVS/Art/Textures/UI/Dash/` | Nền bảng đồng hồ `T_UI_Dash_Shell` và icon đèn báo `T_UI_Dash_*` của HUD lái xe | Không sửa tay: sửa `AGVS_Project/_tools/hud_dash/make_dash.js` rồi xuất lại; `DriveSceneBuilder` đặt import Sprite |
| `Assets/_AGVS/Art/Textures/UI/Generated/` | Sprite UI bo góc/tròn/vòng/bóng do `UiSprites` vẽ, builder lưu thành PNG (`T_UI_<khoá>`) | Không sửa tay — dựng lại cảnh là tạo lại; import Sprite, 9-slice, FullRect, không nén |
| `Assets/_AGVS/Art/VFX/Training/` | Hiệu ứng cho "Xem hoạt động" (vd. `PF_VFX_ExtinguisherPowder` + `M_VFX_Powder` — bột chữa cháy; `PF_VFX_WasherJet` + `M_VFX_Water` — tia nước rửa kính) | Do code Editor tạo khi dựng cảnh (`F4DDemoAssets`), không sửa tay; prefab đặt gốc tại pivot object đích, hạt URP `Particles/Unlit` trong suốt |
| `Assets/_AGVS/Art/Textures/Apron/` (+ `Paint/`), `Art/Materials/Apron/` (+ `Paint/`, `Blockout/`), `Art/Shaders/Apron/` | Sân đỗ (MAP-02/03): texture mặt đất CC0 ambientCG `T_Apron_<Mặt>_{BaseColor,Normal,Rough,AO}` (nguồn ghi trong `SOURCES.md`), material `M_Apron_*` (shader `AGVS/ApronSurface`), vạch `M_Paint_<Màu>` / `M_Paint_Text_<Chữ>_<Màu>` (shader `AGVS/ApronPaint`), chữ bake `T_Paint_*` | Builder tạo material lần đầu, sau đó không ghi đè giá trị chỉnh tay; về mặc định bằng menu AGVS ▸ Map ▸ Đặt lại vật liệu mặt đất. Texture mặt đất 2048, nén HQ, aniso 8. Mesh mặt đất và vạch sinh ra ở `Art/Models/Apron/Generated` — không sửa tay |
| `Assets/_AGVS/Art/Models/Apron/GSE/`, `Art/Textures/Apron/GSE/` | Xe phục vụ `Svc_*.fbx`, `Apron_ControlTower`, `Apron_Hangar`, atlas `T_Apron_GSE_Atlas` (6 × 6 ô, alpha = độ bóng) + `_N` | Không sửa tay: chạy `AGVS_Model_3D/Environment/ApronGSE/02_Blender/build_apron_gse.py`, xoá prefab rồi dựng lại sân đỗ. Đầu xe trong Blender là -Y, builder quay 180° |
| `Assets/_AGVS/Art/Models/Apron/HighMast/` | Cột đèn pha 28 m `HighMast.fbx`: object `Pole|Housing|Lens_LOD0..2` | Không sửa trong Unity: chạy `AGVS_Model_3D/Environment/HighMast/02_Blender/build_high_mast.py`, chép FBX vào, xoá `PF_Apron_HighMast` rồi dựng lại sân đỗ |
| `Assets/_AGVS/ScriptableObjects/Config/VP_<Cảnh>.asset` | Volume profile hậu kỳ riêng của một cảnh (vd. `VP_F16D_Explore`) | Không sửa `Assets/Settings/Global Volume Profile` (dùng chung); thêm Volume ưu tiên cao hơn với profile riêng |

## 2. Chọn shader theo loại bề mặt

| Loại bề mặt | Shader | Surface / Queue | Texture bắt buộc | Ví dụ |
|---|---|---|---|---|
| Vật thể đục thông thường (kim loại sơn, nhựa, bê tông, gỗ, cao su) | `Shader Graphs/shdr_basic_01` | Opaque / 2000 | `baseMap`, `Normal Map`, `Smoothness Map`, `Metal Map`, `Dirt Map` (+ `AO Map` nếu có UV2) | `barrel_drum`, `painted_metal_chipped_*`, `smooth_plaster-*` |
| Sticker, decal có ánh sáng (bám bề mặt, có bóng) | `Shader Graphs/shdr_basic_decal_lit` | Transparent / 3003 | `decal_base`, `alpha`, `smoothMask` (+ `AO Map`) | `box_*_sticker`, `shelfLarge_sticker`, `barrier_decal` |
| Decal phẳng không cần ánh sáng (vạch sàn, logo, mũi tên) | `Shader Graphs/shdr_basic_decal_unlit` | Transparent / 3000–3003 | `decal_base`, `alpha` (`decal_blend` tuỳ chọn) | `floor_0x_decal`, `decal_arrow_front`, `decal_side_logo_*` |
| **Bóng đổ giả dưới vật thể** (`*_shdw*`) | `Universal Render Pipeline/Lit` | **Transparent, Alpha blend / 3004–3006** | `Base Map` = texture bóng (đen, alpha mềm) | `barrel_shdw`, `pallet_shdw_decal`, `Cone_shdw` |
| Kính có khúc xạ (cửa sổ, đèn) | `Shader Graphs/shdr_03_DC_alpha_refract_glass` | Transparent / 3000 | `base_01`, `alphaMap`, `normalMap`... | `wall_gate_windows`, `glass-Type_B` |
| Nhựa/kính trong đơn giản | `Shader Graphs/shdr_basic_glass` | Transparent / 3000 | như `shdr_basic_01` + `opacity` | `Red_Translucent_acrylic` |
| Xe, thiết bị nhập từ nguồn khác (chưa có bộ map PBR đầy đủ) | `Universal Render Pipeline/Lit` | Opaque / 2000 | `Base Map` (+ Normal nếu có) | vật liệu của `F4D`, `Green_Towbar` |
| Lớp phủ làm sáng bộ phận đang nhắm / chọn | `AGVS/PartHighlight` (`Art/Shaders/Training`) — `PartHighlighter` vẽ lại mesh, KHÔNG gán vào renderer của xe | Transparent / 3050, cộng sáng | không | `M_PartHighlight` |
| Lớp phủ tối phần xe không tham gia "Xem hoạt động" | `AGVS/PartDim` (`Art/Shaders/Training`) — `PartHighlighter` vẽ lại mesh, không gán vào renderer; bỏ qua renderer trong suốt (kính) | Transparent / 3040, alpha blend | không | `M_PartDim` |
| Mặt đất sân đỗ (bê tông, nhựa, cỏ) | `AGVS/ApronSurface` (`Art/Shaders/Apron`) — UV theo mét, phá lặp 2 lớp, biến thể tầng lớn, lớp bẩn, khe tấm (`_JOINTS`), ướt theo biến toàn cục `_AGVS_Wetness` / `_AGVS_Puddles` (`ApronWeather`) | Opaque / 2000 | Base, Normal, Rough, AO (+ Dirt) | `M_Apron_Concrete` |
| Vạch sơn mặt đất | `AGVS/ApronPaint` — mesh mỏng, Offset −2, mòn alpha clip, mặt nạ chữ, ướt, phản quang | AlphaTest / 2450 | `_MaskTex` cho chữ | `M_Paint_Yellow` |
| Biển báo sân đỗ | URP/Lit, 1 material `M_Apron_Sign` + atlas `Textures/Apron/Signs/T_Sign_Atlas` (2048, 8 × 8 ô 256) — mỗi biển chỉ đổi mesh mặt biển, GPU Instancing | Opaque | `_BaseMap` = atlas | `M_Apron_Sign`, `M_Apron_SignPole` |
| Đèn tín hiệu chỗ cắt | URP/Lit + `_EMISSION`; nhấp nháy qua MaterialPropertyBlock (`ApronBlinker`) | Opaque | — | `M_Apron_SignalLamp` |
| Đèn sân đỗ (chóa, đèn mép) | URP/Lit + `_EMISSION`; độ sáng theo đêm do `ApronLighting` đặt qua MaterialPropertyBlock (không sửa material) | Opaque | — | `M_Apron_LampHead`, `M_Apron_EdgeLight_Blue` |
| Mặt gương xe (gương hông, gương chiếu hậu) | `AGVS/PlanarMirror` (`Art/Shaders/Vehicles`) + component `AGVS.Vehicles.PlanarMirror` trên renderer | Opaque / 2000 | không (ảnh phản chiếu do script render mỗi khung hình; ngoài Play dùng reflection probe) | `M_F4D_Mirror` |

Không dùng shader `Standard` (Built-in) trong project này: nó hiện màu hồng dưới URP.

## 3. Thông số bắt buộc cho material bóng đổ `*_shdw*`

| Thuộc tính | Giá trị |
|---|---|
| Shader | Universal Render Pipeline/Lit |
| Surface Type / Blending | Transparent / Alpha |
| Base Color | Đen `(0,0,0,1)` – độ đậm điều khiển bằng alpha của texture |
| Receive Shadows | Tắt (vật nhỏ) hoặc bật (container, pallet lớn) |
| Render Queue | 3004 (mặc định), tăng 3005–3006 khi nhiều lớp bóng chồng nhau |
| Pass bị tắt | ShadowCaster, DepthOnly, MotionVectors |
| Texture | `Alpha Is Transparency` = bật |

Thấy tấm vuông đen/trắng dưới vật thể nghĩa là material bóng đổ sai một trong các mục trên.

## 4. Quy ước import texture

| Vai trò (hậu tố tên file) | Texture Type | sRGB | Alpha Is Transparency | Max Size |
|---|---|---|---|---|
| `_base`, `_BaseColor`, `_color` (màu) | Default | Bật | Tắt | 512 (vật nhỏ) – 2048 (sàn, tường) |
| `_normal` | Normal map | Tắt | Tắt | 512 – 2048 |
| `_rough`, `_roughness`, `_metal`, `_specular` (mặt nạ 1 kênh) | Single Channel | **Tắt** | Tắt | 512 |
| `_dirt_ao_BaseColor` (bẩn + AO theo UV2) | Default | Bật | Tắt | 2048 – 4096 |
| `Textures/detail/AO/<vật>.png` (AO riêng từng vật) | Default | Bật | Tắt | 2048 – 4096 |
| `_decal`, `_sticker`, `_alpha` | Default | Bật | **Bật** | 512 – 2048 |
| `_shdw_decal` (bóng đổ) | Default | Bật | **Bật** | 512 |

Một số texture cũ còn lệch quy ước (ví dụ 3 normal map đang để sRGB bật). Không cần sửa ngay vì hiển thị đã giống bản gốc; khi làm asset mới thì theo bảng này.

## 5. Đặt tên

Bảng dưới mô tả cách đặt tên của bộ asset đã nhập (giữ nguyên để FBX còn ghép được material theo tên). **Asset mới do nhóm tạo theo 01 §6**: `PascalCase` với tiền tố `M_` (material), `T_` (texture), vd. `M_InfoBoard`.

| Loại | Mẫu tên | Ví dụ |
|---|---|---|
| Material vật thể | `<vật liệu>_<biến thể>-<vật/khu vực>` | `painted_metal_chipped_blue-charger_GRP` |
| Material dùng riêng một vật | `<vật>_<bộ phận>` | `barrel_drum`, `barrel_caps` |
| Material decal | `<vật>_sticker`, `<vật>_decal`, `decal_<nội dung>` | `box_med_sticker`, `decal_arrow_front` |
| Material bóng đổ | `<vật>_shdw` hoặc `<vật>_shdw_decal` | `barrel_shdw`, `pallet_shdw_decal` |
| Texture | `<vật liệu>_<vai trò>` | `metal_galvanized_normal`, `smooth_plaster_rough` |
| Prefab | trùng tên FBX, bỏ hậu tố `_prefab` | `barrel.prefab`, `shelfLarge_GRP_01.prefab` |

Không dùng khoảng trắng, dấu chấm hay ký tự tiếng Việt có dấu trong tên material mới (FBX exporter đổi chúng thành `_`, làm hỏng việc ghép material theo tên). Material của Green_Towbar giữ tên cũ vì FBX tham chiếu bằng tên đó.

**Xe F16D** (nhập 22/10 từ `F16D.unitypackage`, nguồn `AGVS_Model_3D/Vehicle/F16D/02_Blender/F16D_Unity.blend`): `Art/Models/Vehicles/F16D/{Src,Material,Texture}`, material `M_F16D_*`, texture `T_F16D_*`, material FBX được remap theo tên tới `Material/M_F16D_<tên>.mat`. Màn hình trên xe (code sẽ vẽ vào): object
`Dash_*_Screen`/`Dash_*_Display` riêng, UV 0..1, material `M_<Xe>_Screen_<Tên>` URP **Unlit** (gán `RenderTexture` vào
`_BaseMap`); đèn báo nhỏ dùng `M_<Xe>_Light_Indicator` (Lit, `_EMISSION` bật, bật/tắt bằng `MaterialPropertyBlock`). Không import package bên ngoài thẳng vào `Assets/` — xử lý tên/thư mục trước.
Bộ phận cử động F16D cho "Xem hoạt động" (LVS-ANIM-F16D-*, 27/10): .blend gốc không có trên máy làm task → script vá
`AGVS_Model_3D/Vehicle/F16D/02_Blender/f16d_patch_*.py` sửa từ chính `Src/F16D.fbx` (chuỗi `01_Export/stages/F16D_<n>_<bước>.fbx`).
Object F16D **giữ rotation / tỉ lệ của người dựng** (khác F4D): code demo khai báo trục / điểm / hướng theo hệ xe rồi đổi sang
local bằng `AGVS.Editor.F16DModel` (đọc transform trong FBX). Đèn (#106): bóng tách trái / phải `Light_Front_L|R[_Turn]`,
`Light_Rear_L|R_Turn|Tail|Reverse`, `Light_Rear_Fog`, `Light_Beacon_Reflector` (quay quanh trục đứng); `M_F16D_Light_Orange/Red`,
`M_F16D_Glass_Light` bật `_EMISSION` (màu đen). Công tắc bập bênh `Dash_Switch_*` lật quanh X local; công tắc thêm mới chép
hình `Dash_Switch_SteeringMode` vào ô trống (`HitchLight` 16, `RearFog` 23, `RearWiper` 24, `EmergencyPump` 25). Cần trên
trụ lái (xi-nhan / nháy pha / gạt mưa) = `Dash_ColumnLever_3`. Chùm sáng demo: `Art/VFX/F16D/PF_VFX_F16D_*`
(Spot theo từng bóng, `F16DDemoAssets`). Móc kéo (#108): chốt `Front/Rear Tow Hook Lock` tịnh tiến theo trục đứng (nhấc 0,26 m hở họng
trên); bản mờ cần kéo `PF_VFX_F16D_TowbarGhost_*` gắn vào gốc xe `F16D`, vòng móc đúng trục chốt, trượt bằng `AGVS.Training.DemoSlideIn`.
Gạt mưa (#107): `Wiper L/R` (cần + lưỡi liền) pivot ở trục mô-tơ, quay quanh pháp tuyến kính trước (0; 0,373; 0,928);
`Wiper_Rear_Arm` (+ `_Blade`) quay quanh trục dọc xe; `Body_Washer_Nozzle_L/R`, empty `Body_Horn` là gốc hiệu ứng (tia nước,
sóng âm `PF_VFX_F16D_WasherJet/HornWaves`). Cần trái trụ lái `Dash_ColumnLever_3`: xoay quanh trục cần = gạt mưa, đẩy dọc trục
= rửa kính; nút `_3_Button` = còi.
Bình cứu hoả (#112): nhóm rỗng `Equip_FireExtinguisher` (pivot tâm đáy, con của `F16D`) chứa `_Body`, `_Handle` (pivot chốt cò),
`_Pin`, `_Hose` (pivot đầu nối) → `_Nozzle`; giá `Fire Extinguisher Sup` đứng yên. Trục Rotate / Translate của object có tỉ lệ
âm (vd. `Fuel Cap`) đổi bằng `F16DModel.LocalAxis` (chỉ phép quay), không dùng `LocalDir`.
Khoang động cơ DEUTZ (#111): nhóm `Engine` chứa 11 mảnh (`Engine_Block`, `Engine_Dipstick` que thăm có vạch MIN/MAX, `Engine_OilFillerCap`, `Engine_CoolantReservoir`, `Engine_Radiator`, `Engine_Belt`, `Engine_AirFilter`, `Engine_HydraulicTank`, `Engine_TransmissionDipstick`, `Engine_Battery_1/2`) kèm tấm nền `Engine Pic` (`M_F16D_Interior_Fake`, lùi vào `x = 0,52 m`); `Side Door R/L` pivot bản lề trước `(±1,160; 0,851; -0,256)`, `Logo R/L` và khoá `Body_SideDoor_Lock_R/L` là con của nắp hông; `Middle Trapdoor Front/Back` pivot bản lề sau, thanh chống `Body_Trapdoor_Prop` dựng theo nắp trên.

Tổng hợp bộ phận cử động "Xem hoạt động" F16D (27/10; demo trong `F16DExploreCatalog.*.cs`, test `F16DPartDemoSmokeTests`):

| Demo (bộ phận) | Object cử động / sáng | Cử động |
|---|---|---|
| Đèn (`den_truoc`, `den_hau`, `den_nhan_biet`, `den_lam_viec`, `cong_tac_den`) | `Dash_Switch_*`, `Light_Front_*`, `Light_Rear_*`, `Light_Beacon_Reflector`, `Small Circle Light *.001` | công tắc X 12°, emission, Spin, Spot `PF_VFX_F16D_*` |
| Cần trụ lái (`cong_tac_truc_lai`) | `Dash_ColumnLever_3` (+ `_Button`) | xi-nhan quanh trục dọc xe ±10°, nháy pha quanh trục đứng −8°, gạt mưa xoay quanh trục cần, rửa kính / còi đẩy dọc trục |
| Móc kéo (`moc_keo_truoc`, `moc_keo_sau`) | `Front/Rear Tow Hook Lock` | chốt dời theo trục đứng 0,26 m; bản mờ cần kéo |
| Gạt mưa (`gat_mua`) | `Wiper L/R`, `Wiper_Rear_Arm`, `Body_Washer_Nozzle_L/R` | quanh pháp tuyến kính 80° / trục dọc xe 160°, tia nước |
| An toàn (`binh_cuu_hoa`, `chen_banh`, `thung_nhien_lieu`) | `Equip_FireExtinguisher*`, `Wheel locker*`, `Fuel Cap` | dời / xoay (trục `F16DModel.LocalAxis`), bột phun |
| Khoang động cơ (`khoang_dong_co`) | `Side Door R`, `Body_SideDoor_Lock_R`, `Middle Trapdoor Front`, `Body_Trapdoor_Prop`, `Engine_*` | nắp hông mở 80° bản lề trước, nắp trên nâng 52° + thanh chống, que thăm dầu nhấc 0,22 m |
Demo F16D viết trong các file `F16DExploreCatalog.<Nhóm>.cs` (partial); hằng dùng
trong demo để dạng property, không static readonly (thứ tự khởi tạo giữa file partial không xác định).

**Thiết bị kết nối** (25/10, `AGVS_Model_3D/Equipment/{Towbar,Dolly}`): object `<Thiết bị>_<BộPhận>[_Phụ][_Bên|_Số]` (vd. `Towbar_Head_Jaw_L`, `Towbar_ShearPin_Spare_01`, `Dolly_Wheel_FL`), material `M_Towbar_*` / `M_Dolly_*`. Trong Unity mọi object rotation 0, trục local = trục Unity; phần sẽ cử động có pivot đặt sẵn: cần kéo — ngàm, cần khoá, tay bơm, khung bánh, bánh (xoay quanh X local); dolly — càng kéo, chốt an toàn sau, cần khoá sàn (X), cầu trước + sàn xoay (Y), chốt an toàn hông (Z), chốt móc sau (tịnh tiến Y), bánh + con lăn (X). Cần kéo: gốc `Towbar` ở tâm vòng móc kéo (cao 0,55 m = chốt `Rear Tow Hook Lock` của F16D), +Z = phía vòng móc. Dolly (LVS-EQ-02): gốc `Dolly` ở **tâm khoen càng kéo** (cao 0,29 m, nằm giữa ngàm `Hitch_Rear_Jaw` / chốt `Hitch_Rear_Pin` của F4D), +Z = phía càng kéo, thân dolly về −Z, mặt sàn 0,508 m; con lăn tách từng con `Dolly_Roller_L|R_01…06` (01 ở phía càng kéo); đoàn nối: gốc dolly sau cách gốc dolly trước 2,995 m. `Container_LD3` là prop riêng (`Art/Models/Equipment/Container_LD3`, material `M_ContainerLD3_*`, gốc ở tâm mặt đáy). Bảng tên: `04_Docs/Towbar_rename_map.csv`, `04_Docs/Dolly_rename_map.csv` (tên bản cs:20 → tên theo issue #76). Xuất FBX: KHÔNG bật "Apply Transform" (object cháu bị xoay 90°) — script tự quy đổi trục trong dữ liệu.

**Xe F4D** (FBX làm lại 22/10, nguồn Blender `AGVS_Model_3D/Vehicle/F4D/02_Blender/F4D_Unity.blend`): material `M_F4D_<Nhóm>_<Tên>` (40 cái, vd. `M_F4D_Paint_Red`, `M_F4D_Dash_Indicator_Green`), texture `T_F4D_<Tên>` (22 cái), object `Nhóm_BộPhận[_Bên][_Số]` (vd. `Wheel_FL`, `Light_RearUpper_L_Turn`, `Dash_Switch_WorkingLamp`; bảng tên cũ → mới: `04_Docs/F4D_rename_map.csv`). Đổi tên thì đổi trong Blender rồi xuất lại, không đổi trong Unity. `F4DTrainingSceneBuilder` nhận bộ phận theo các tiền tố tên này.
Bộ phận cử động cho "Xem hoạt động" (LVS-ANIM-F4D-09/10, 26/10, script `02_Blender/f4d_patch_engine_extinguisher.py` sửa từ
chính `Src/F4D.fbx`): `Body_Hood` pivot ở trục bản lề sau, xoay X — góc âm nhấc mép trước (con: `Body_Hood_Handle`,
`Decal_Hood_AGVS`); `Body_Hood_Hinge_L/R` đứng ở `Body`; ty chống khí (v2) `Body_Hood_Strut_L/R` (pivot chân, xoay X) + con `_Rod` (trượt dọc ty) + giá `Body_Hood_StrutMount_L/R`; nhóm `Engine`
(`Engine_Block`, `_Dipstick`, `_OilFillerCap`, `_CoolantReservoir`, `_Belt`, `_Radiator`, `_SteeringOilTank`,
`_BrakeFluidTank`, `_AirFilter`; v2 vẽ lại theo ảnh M-095 tr. 4-5 bằng `f4d_patch_engine_v2.py`, thêm `_ValveCover`,
`_InjectorLines`, `_Alternator`, `_FuelFilter_1/_2`, `_BrakeBooster`, `_RadiatorCap`, `_IntakeHose`, `_Battery`; material
`M_F4D_Engine_*` gồm cả `_Alu`, `_Brass`); `Equip_FireExtinguisher` là nhóm rỗng (pivot tâm đáy bình) chứa
`_Body`, `_Gauge`, `_Pin`, `_Handle`, `_Hose` (→ `_Nozzle`), `_Bracket` đứng ở `Equipment`, cả bình một material
`M_F4D_FireExtinguisher` (UV theo vùng của texture). Material mới của F4D phải thêm vào `externalObjects` của
`Src/F4D.fbx.meta` (F4D nhúng material, remap từng tên) — thiếu thì Unity tạo material nhúng. Bộ phận cần nháy sáng trong
demo (`MotionAction.Light`) phải có keyword `_EMISSION` trên material (màu phát sáng đen = không đổi hình thường ngày).
Đèn (LVS-ANIM-F4D-06, `02_Blender/f4d_patch_lights.py`): `Interior_Stalk_01` (thân cần xi-nhan) pivot ở gốc cần, xoay Z
(+ = gạt lên), `Interior_Stalk_02` (núm) là con; `Light_Beacon_Reflector` (gương trong chóa đèn xoay, quay quanh Y, material
`M_F4D_Light_BeaconReflector`). `M_F4D_Light_White/Orange/Red`, `M_F4D_Dash_Indicator_Green/Blue` đã bật `_EMISSION`. Ánh
sáng thật của demo (vệt đèn pha, vệt đèn xoay) là prefab Spot light ở `Art/VFX/Training/PF_VFX_HeadlightBeam`,
`PF_VFX_BeaconSweep` (gắn qua `MotionAction.Effect`). Chuỗi vá F4D.fbx: `01_Export/stages/F4D_<n>_<bước>.fbx`, mỗi script
đọc bước trước — chạy lại đúng thứ tự (README `AGVS_Model_3D/Vehicle/F4D`).
Móc kéo (LVS-ANIM-F4D-08, `f4d_patch_hitch.py`): `Hitch_*_Pin` tịnh tiến Y; `Hitch_Front_Handle` là con của
`Hitch_Front_Pin`, pivot mép dưới; `Hitch_Rear_Handle` pivot mép dưới; lật quanh X. "Bản mờ" thiết bị trong demo (vd. càng
dolly `PF_VFX_DollyGhost_*`) là prefab hiệu ứng: mesh lấy từ FBX thiết bị, material trong suốt `M_VFX_Ghost`, chuyển động
bằng `AGVS.Training.DemoGhostMotion`.
Gạt mưa / rửa kính / quạt (LVS-ANIM-F4D-07, `f4d_patch_wipers.py`): mô-tơ gạt mưa ở mép trên kính, `Wiper_Front_Arm` và
`Wiper_Rear_Motor` (cần gạt sau) pivot ở trục mô-tơ, lưỡi là con của cần, xoay quanh pháp tuyến kính (không phải trục
local) ±90°; `Body_Washer_Nozzle_L/R` (con của `Body`, pivot đầu vòi) là gốc tia nước; `Equip_Fan_Blades` quay +Z local.

Tổng hợp bộ phận cử động "Xem hoạt động" F4D (26/10; demo nằm trong `F4DExploreCatalog`, test `F4DPartDemoSmokeTests`):

| Demo (bộ phận) | Object cử động / sáng | Cử động |
|---|---|---|
| Đánh lái (`vo_lang`) | `Interior_SteeringWheel`, `Wheel_FL/FR` | xoay trục cột lái / Y |
| Khoang động cơ (`khoang_dong_co`) | `Body_Hood`, `Body_Hood_Strut_L/R(_Rod)`, `Engine_Dipstick`, `Engine_*` | X bản lề, ty chống xoay X + cần trượt / dời / nháy |
| Bình cứu hoả (`binh_cuu_hoa`) | `Equip_FireExtinguisher`, `_Pin`, `_Hose`, `_Handle`, `_Gauge` | dời / xoay / nháy, VFX bột |
| Đèn pha, xi-nhan, khẩn nguy, đèn nhận biết | `Dash_Switch_*`, `Interior_Stalk_01`, `Light_*`, `Dash_Lamp_*`, `Dash_Turn_*`, `Light_Beacon_Reflector` | công tắc X 12°, cần Z ±10°, emission, Spin Y |
| Móc kéo sau / trước | `Hitch_Rear/Front_Pin`, `Hitch_Rear/Front_Handle`, `Dash_Gear_N`, `Dash_Warn_ParkingBrake` | chốt dời Y 60 mm, tay gạt X |
| Gạt mưa, rửa kính, quạt | `Wiper_Front_Arm`, `Wiper_Rear_Motor`, `Body_Washer_Nozzle_L/R`, `Equip_Fan_Blades`, `Dash_Switch_*Wiper/WasherSpray/CabinFan` | pháp tuyến kính ±90°, VFX nước, Z local |

**Hư hỏng gài sẵn dạng model thay thế** (25/10, bánh xẹp F4D cho T-01 bước 2): FBX riêng `Src/<Xe>_<HưHỏng>.fbx` (vd. `F4D_FlatTyre.fbx`), gốc trùng gốc xe, object `<TênGốc>_<HưHỏng>` (vd. `Wheel_FL_Flat`) cùng pivot với object gốc, material trỏ về material có sẵn của xe; script Blender đi từ FBX của xe (`AGVS_Model_3D/Vehicle/F4D/02_Blender/build_flat_tyre.py`). Code chỉ đổi mesh + dời theo chênh lệch vị trí (`AGVS.Vehicles.FlatTyre`), không thay cả xe.

**Object còn thiếu trên model xe, chưa có `.blend` gốc** (26/10, đèn báo số L của F4D cho LVS-ANIM-F4D-02): cùng cách làm — FBX riêng `Src/<Xe>_<TênObject>.fbx` (vd. `F4D_DashGearL.fbx`, script `AGVS_Model_3D/Vehicle/F4D/02_Blender/build_dash_gear_l.py` đi từ FBX của xe), gốc trùng gốc xe, object đặt tên đúng như sẽ có trong FBX xe (`Dash_Gear_L`), material có sẵn; builder của cảnh gắn vào đúng nhóm (`F4D/Dashboard`) qua `VehicleExploreSpec.PrepareVehicle`. Khi làm lại `.blend` gốc thì gộp vào FBX xe và bỏ FBX riêng (`04_Docs/F4D_DashGearL_Notes.md`).

## 6. Quy trình thêm asset mới

1. Nhập FBX vào `Models/` của nhóm. Trong Import Settings > Materials chọn *Use External Materials (Legacy)* hoặc *Remap* tới `.mat` có sẵn; không để material nhúng.
2. Gán material theo bảng mục 2. Ưu tiên tái sử dụng material có sẵn trong `Assets/_AGVS/Art/Materials/Warehouse`.
3. Vật đặt trên sàn thì thêm mặt phẳng bóng đổ `*_shdw` theo mục 3.
4. Tạo Prefab Variant từ FBX vào `Assets/_AGVS/Prefabs/{Environment/Warehouse,Vehicles}/<nhóm>/`. Thêm collider, đèn ở prefab, không ở FBX.
5. Kiểm tra trong `Assets/_AGVS/Scenes/Dev/AssetShowcase.unity`: không có màu hồng, không có tấm vuông đen dưới đáy, không có renderer nào dùng material `Standard`.

## 7. Dựng lại prefab kho hàng

Công cụ `Assets/_AGVS/Scripts/Editor/WarehousePrefabBuilder.cs` (menu *AGVS ▸ Dựng lại prefab kho hàng (Warehouse)*) dựng lại toàn bộ prefab từ FBX export. Nó cần prefab gốc làm mẫu: trước khi chạy, chép `[Notes]/SourceMirror/Assets/Warehouse/Prefabs` và `.../FBX` (kèm `.meta`) vào `Assets/_AGVS/_SimStuffReference/`, chạy xong thì xoá thư mục đó.

## 8. Bóng đổ và ánh sáng với bộ asset kho hàng

- Shader graph `shdr_basic_01` của bộ kho hàng **không thấy hiện bóng realtime** trên sàn khi thử trong cảnh F4D (bản gốc dựa vào lightmap và bóng giả). Vật đặt trên sàn phải có mặt phẳng bóng giả `*_shdw` (mục 3); xe hoặc vật mới không có sẵn thì dùng `Warehouse/moto/Shdw_Decal` (bóng xe) và `props/barrel/barrel_shdw` (bóng tròn dưới bánh), xem `F4DTrainingSceneBuilder`.
- Đèn trong prefab trần (`ceiling_GRP_*`) và `truck_trailer` đặt chế độ Baked; cảnh không bake lightmap thì chuyển sang Realtime và tắt bóng cho nhẹ.
- Mặt sàn `floor_TYPE_*` chỉ có material giữ chỗ màu xanh lá (`Lit`, `floor_type_A_01`, `floor_Type_B_C_D`) và một lớp phủ `decal_floor_00` (`decal_mats`): thay bằng `floor/smoothed_cast_concrete_type_01` và ẩn lớp phủ.
# 05_MATERIAL_CONVENTIONS.md — Quy ước dùng material (Unity)

> Thuộc bộ [`Agent-Rules/`](./00_READ_FIRST.md). Đọc trước khi thêm/sửa model, material, texture hay prefab.

Áp dụng cho mọi asset trong project (URP 17.6, Unity 6000.6, Linear color space). Rút ra từ 304 material và 239 texture đang có trong `Assets/_AGVS/Art` (bộ kho hàng lấy từ project "Simulation stuffs" và xe F4D, Green_Towbar). Pipeline của dự án là `Assets/Settings/PC_RPAsset` (01 §2).

## 1. Cấu trúc thư mục

| Thư mục | Chứa gì | Quy tắc |
|---|---|---|
| `Assets/Settings/Global Volume Profile.asset` | Volume hậu kỳ của bộ kho hàng (tonemapping, bloom, color adjustments) | Dùng cho Global Volume trong cảnh. `URP_Asset`/`URP_Renderer` cùng thư mục chỉ là bản tham khảo, dự án chạy `PC_RPAsset` |
| `Assets/_AGVS/Art/Models/Warehouse/` | FBX export từ Simulation stuffs | Không sửa trực tiếp; mọi chỉnh sửa làm trên prefab |
| `Assets/_AGVS/Art/Materials/Warehouse/<nhóm>/` | Material dùng chung của kho hàng | Một material dùng cho nhiều prefab thì đặt ở nhóm chung, không nhân bản |
| `Assets/_AGVS/Art/Materials/Warehouse/_FromSourceFBX/` | Material tách ra từ FBX gốc (trước đây nằm nhúng) | Có thể chỉnh, nhưng ưu tiên chuyển sang shader `shdr_basic_01` khi làm lại |
| `Assets/_AGVS/Art/{Shaders,Textures}/Warehouse/`, `Art/Textures/HDRI/` | Shader graph, texture, skybox | Giữ nguyên GUID (đã đồng bộ với `[Notes]/SourceMirror`) |
| `Assets/_AGVS/Art/{Models,Materials,Textures}/Vehicles/<xe>/` | Xe và thiết bị sân bay (Green_Towbar...) | Mỗi xe một thư mục con trong từng loại Art |
| `Assets/_AGVS/Art/Models/Vehicles/F4D/{Src,Material,Texture}/` | Xe F4D: `Src/F4D.fbx` (mét, Y lên, đầu xe +Z, mọi transform = 0), material `M_F4D_*` và texture `T_F4D_*` tách từ FBX | Import: Extract Textures → `Texture/`, Extract Materials → `Material/` (Search *Everywhere*); URP không tự gán texture → gán `_BaseMap` theo tên `M_F4D_X` ↔ `T_F4D_X`. Kính/đèn (`M_F4D_Glass`, `M_F4D_Light_*`) để Transparent. Thư mục cũ `Materials/Vehicles/F4D`, `Textures/Vehicles/F4D` thuộc FBX trước, không còn dùng |
| `Assets/_AGVS/Art/Models/Equipment/<Thiết bị>/{Src,Material}/` | Thiết bị kết nối (cần kéo đẩy `Towbar`, dolly `Dolly`): `Src/<Thiết bị>.fbx` xuất từ `AGVS_Model_3D/Equipment/<Thiết bị>/01_Export` (script Blender `02_Blender/build_*.py`), material URP Lit `M_<Thiết bị>_*` | Không sửa FBX trong Unity — sửa script Blender rồi xuất lại; `EquipmentExploreBuilder` đặt import (Bake Axis Conversion, remap material theo tên) và tạo prefab `Prefabs/Equipment/<Thiết bị>.prefab`. `Art/Models/Vehicles/Green_Towbar` là model gốc cũ (giữ cho `AssetShowcase`) |
| `Assets/_AGVS/Prefabs/{Environment/Warehouse,Vehicles}/<nhóm>/` | Prefab chuẩn (Prefab Variant của FBX) | Kéo vào scene **chỉ** từ đây, không kéo FBX trực tiếp |
| `Assets/_AGVS/Art/{Shaders,Materials}/Training/`, `Art/Textures/UI/` | Shader/material làm sáng bộ phận (`AGVS/PartHighlight`, `M_PartHighlight`), logo AGVS cho UI | Logo import dạng Sprite, Max Size 1024 (builder F16D tự đặt) |
| `Assets/_AGVS/Art/Fonts/<Font>/` | File font (.ttf + giấy phép, vd. `BeVietnamPro/OFL.txt`) và TMP Font Asset `<Font>-<Weight> SDF.asset` | Chỉ font giấy phép mở (OFL…), KHÔNG chép font Windows; tạo lại SDF bằng menu AGVS ▸ UI ▸ Tạo font TMP tiếng Việt. Font Asset để **Static** (không Dynamic, không Clear Dynamic Data On Build) — Dynamic làm Unity tự sửa file trên mỗi máy, gây xung đột UVC. Thay đổi tự sinh của `*SDF.asset` bị **ẩn** bằng `hidden_changes.conf` ở gốc workspace; check-in font có chủ ý thì bật "Show hidden changes" |
| `Assets/_AGVS/Art/Textures/UI/T_UI_Mouse_*`, `T_UI_Mouse_Atlas`, `TMP_MouseIcons.asset` | Icon chuột (trái, phải, con lăn, rê) cho hướng dẫn: sprite riêng cho hàng phím, atlas 4 ô 256 px → TMP Sprite Asset để chèn giữa chữ (`<sprite name="mouse_left|mouse_right|mouse_wheel|mouse_move">`) | Atlas: Default, không mipmap, không nén; sprite asset do `UiMouseSpriteAssetBuilder` dựng (không sửa tay); vẽ lại icon thì xuất lại cả atlas đúng thứ tự ô |
| `Assets/_AGVS/Art/Textures/UI/Dash/` | Nền bảng đồng hồ `T_UI_Dash_Shell` và icon đèn báo `T_UI_Dash_*` của HUD lái xe | Không sửa tay: sửa `AGVS_Project/_tools/hud_dash/make_dash.js` rồi xuất lại; `DriveSceneBuilder` đặt import Sprite |
| `Assets/_AGVS/Art/Textures/UI/Generated/` | Sprite UI bo góc/tròn/vòng/bóng do `UiSprites` vẽ, builder lưu thành PNG (`T_UI_<khoá>`) | Không sửa tay — dựng lại cảnh là tạo lại; import Sprite, 9-slice, FullRect, không nén |
| `Assets/_AGVS/Art/VFX/Training/` | Hiệu ứng cho "Xem hoạt động" (vd. `PF_VFX_ExtinguisherPowder` + `M_VFX_Powder` — bột chữa cháy; `PF_VFX_WasherJet` + `M_VFX_Water` — tia nước rửa kính) | Do code Editor tạo khi dựng cảnh (`F4DDemoAssets`), không sửa tay; prefab đặt gốc tại pivot object đích, hạt URP `Particles/Unlit` trong suốt |
| `Assets/_AGVS/ScriptableObjects/Config/VP_<Cảnh>.asset` | Volume profile hậu kỳ riêng của một cảnh (vd. `VP_F16D_Explore`) | Không sửa `Assets/Settings/Global Volume Profile` (dùng chung); thêm Volume ưu tiên cao hơn với profile riêng |

## 2. Chọn shader theo loại bề mặt

| Loại bề mặt | Shader | Surface / Queue | Texture bắt buộc | Ví dụ |
|---|---|---|---|---|
| Vật thể đục thông thường (kim loại sơn, nhựa, bê tông, gỗ, cao su) | `Shader Graphs/shdr_basic_01` | Opaque / 2000 | `baseMap`, `Normal Map`, `Smoothness Map`, `Metal Map`, `Dirt Map` (+ `AO Map` nếu có UV2) | `barrel_drum`, `painted_metal_chipped_*`, `smooth_plaster-*` |
| Sticker, decal có ánh sáng (bám bề mặt, có bóng) | `Shader Graphs/shdr_basic_decal_lit` | Transparent / 3003 | `decal_base`, `alpha`, `smoothMask` (+ `AO Map`) | `box_*_sticker`, `shelfLarge_sticker`, `barrier_decal` |
| Decal phẳng không cần ánh sáng (vạch sàn, logo, mũi tên) | `Shader Graphs/shdr_basic_decal_unlit` | Transparent / 3000–3003 | `decal_base`, `alpha` (`decal_blend` tuỳ chọn) | `floor_0x_decal`, `decal_arrow_front`, `decal_side_logo_*` |
| **Bóng đổ giả dưới vật thể** (`*_shdw*`) | `Universal Render Pipeline/Lit` | **Transparent, Alpha blend / 3004–3006** | `Base Map` = texture bóng (đen, alpha mềm) | `barrel_shdw`, `pallet_shdw_decal`, `Cone_shdw` |
| Kính có khúc xạ (cửa sổ, đèn) | `Shader Graphs/shdr_03_DC_alpha_refract_glass` | Transparent / 3000 | `base_01`, `alphaMap`, `normalMap`... | `wall_gate_windows`, `glass-Type_B` |
| Nhựa/kính trong đơn giản | `Shader Graphs/shdr_basic_glass` | Transparent / 3000 | như `shdr_basic_01` + `opacity` | `Red_Translucent_acrylic` |
| Xe, thiết bị nhập từ nguồn khác (chưa có bộ map PBR đầy đủ) | `Universal Render Pipeline/Lit` | Opaque / 2000 | `Base Map` (+ Normal nếu có) | vật liệu của `F4D`, `Green_Towbar` |
| Lớp phủ làm sáng bộ phận đang nhắm / chọn | `AGVS/PartHighlight` (`Art/Shaders/Training`) — `PartHighlighter` vẽ lại mesh, KHÔNG gán vào renderer của xe | Transparent / 3050, cộng sáng | không | `M_PartHighlight` |
| Lớp phủ tối phần xe không tham gia "Xem hoạt động" | `AGVS/PartDim` (`Art/Shaders/Training`) — `PartHighlighter` vẽ lại mesh, không gán vào renderer; bỏ qua renderer trong suốt (kính) | Transparent / 3040, alpha blend | không | `M_PartDim` |
| Vệt sáng đèn pha / cốt nhìn thấy trong không khí | `AGVS/LightBeam` (`Art/Shaders/Training`) — `AGVS.Training.LightBeamCone` dựng hình nón theo Spot light cùng object, không gán vào renderer xe | Transparent / 3010, cộng sáng (One One), depth fade | không | `Art/VFX/Training/M_VFX_LightBeam` |
| Mặt gương xe (gương hông, gương chiếu hậu) | `AGVS/PlanarMirror` (`Art/Shaders/Vehicles`) + component `AGVS.Vehicles.PlanarMirror` trên renderer | Opaque / 2000 | không (ảnh phản chiếu do script render mỗi khung hình; ngoài Play dùng reflection probe) | `M_F4D_Mirror` |

Không dùng shader `Standard` (Built-in) trong project này: nó hiện màu hồng dưới URP.

## 3. Thông số bắt buộc cho material bóng đổ `*_shdw*`

| Thuộc tính | Giá trị |
|---|---|
| Shader | Universal Render Pipeline/Lit |
| Surface Type / Blending | Transparent / Alpha |
| Base Color | Đen `(0,0,0,1)` – độ đậm điều khiển bằng alpha của texture |
| Receive Shadows | Tắt (vật nhỏ) hoặc bật (container, pallet lớn) |
| Render Queue | 3004 (mặc định), tăng 3005–3006 khi nhiều lớp bóng chồng nhau |
| Pass bị tắt | ShadowCaster, DepthOnly, MotionVectors |
| Texture | `Alpha Is Transparency` = bật |

Thấy tấm vuông đen/trắng dưới vật thể nghĩa là material bóng đổ sai một trong các mục trên.

## 4. Quy ước import texture

| Vai trò (hậu tố tên file) | Texture Type | sRGB | Alpha Is Transparency | Max Size |
|---|---|---|---|---|
| `_base`, `_BaseColor`, `_color` (màu) | Default | Bật | Tắt | 512 (vật nhỏ) – 2048 (sàn, tường) |
| `_normal` | Normal map | Tắt | Tắt | 512 – 2048 |
| `_rough`, `_roughness`, `_metal`, `_specular` (mặt nạ 1 kênh) | Single Channel | **Tắt** | Tắt | 512 |
| `_dirt_ao_BaseColor` (bẩn + AO theo UV2) | Default | Bật | Tắt | 2048 – 4096 |
| `Textures/detail/AO/<vật>.png` (AO riêng từng vật) | Default | Bật | Tắt | 2048 – 4096 |
| `_decal`, `_sticker`, `_alpha` | Default | Bật | **Bật** | 512 – 2048 |
| `_shdw_decal` (bóng đổ) | Default | Bật | **Bật** | 512 |

Một số texture cũ còn lệch quy ước (ví dụ 3 normal map đang để sRGB bật). Không cần sửa ngay vì hiển thị đã giống bản gốc; khi làm asset mới thì theo bảng này.

## 5. Đặt tên

Bảng dưới mô tả cách đặt tên của bộ asset đã nhập (giữ nguyên để FBX còn ghép được material theo tên). **Asset mới do nhóm tạo theo 01 §6**: `PascalCase` với tiền tố `M_` (material), `T_` (texture), vd. `M_InfoBoard`.

| Loại | Mẫu tên | Ví dụ |
|---|---|---|
| Material vật thể | `<vật liệu>_<biến thể>-<vật/khu vực>` | `painted_metal_chipped_blue-charger_GRP` |
| Material dùng riêng một vật | `<vật>_<bộ phận>` | `barrel_drum`, `barrel_caps` |
| Material decal | `<vật>_sticker`, `<vật>_decal`, `decal_<nội dung>` | `box_med_sticker`, `decal_arrow_front` |
| Material bóng đổ | `<vật>_shdw` hoặc `<vật>_shdw_decal` | `barrel_shdw`, `pallet_shdw_decal` |
| Texture | `<vật liệu>_<vai trò>` | `metal_galvanized_normal`, `smooth_plaster_rough` |
| Prefab | trùng tên FBX, bỏ hậu tố `_prefab` | `barrel.prefab`, `shelfLarge_GRP_01.prefab` |

Không dùng khoảng trắng, dấu chấm hay ký tự tiếng Việt có dấu trong tên material mới (FBX exporter đổi chúng thành `_`, làm hỏng việc ghép material theo tên). Material của Green_Towbar giữ tên cũ vì FBX tham chiếu bằng tên đó.

**Xe F16D** (nhập 22/10 từ `F16D.unitypackage`, nguồn `AGVS_Model_3D/Vehicle/F16D/02_Blender/F16D_Unity.blend`): `Art/Models/Vehicles/F16D/{Src,Material,Texture}`, material `M_F16D_*`, texture `T_F16D_*`, material FBX được remap theo tên tới `Material/M_F16D_<tên>.mat`. Màn hình trên xe (code sẽ vẽ vào): object
`Dash_*_Screen`/`Dash_*_Display` riêng, UV 0..1, material `M_<Xe>_Screen_<Tên>` URP **Unlit** (gán `RenderTexture` vào
`_BaseMap`); đèn báo nhỏ dùng `M_<Xe>_Light_Indicator` (Lit, `_EMISSION` bật, bật/tắt bằng `MaterialPropertyBlock`). Không import package bên ngoài thẳng vào `Assets/` — xử lý tên/thư mục trước.
Bộ phận cử động F16D cho "Xem hoạt động" (LVS-ANIM-F16D-*, 27/10): .blend gốc không có trên máy làm task → script vá
`AGVS_Model_3D/Vehicle/F16D/02_Blender/f16d_patch_*.py` sửa từ chính `Src/F16D.fbx` (chuỗi `01_Export/stages/F16D_<n>_<bước>.fbx`).
Object F16D **giữ rotation / tỉ lệ của người dựng** (khác F4D): code demo khai báo trục / điểm / hướng theo hệ xe rồi đổi sang
local bằng `AGVS.Editor.F16DModel` (đọc transform trong FBX). Đèn (#106): bóng tách trái / phải `Light_Front_L|R[_Turn]`,
`Light_Rear_L|R_Turn|Tail|Reverse`, `Light_Rear_Fog`, `Light_Beacon_Reflector` (quay quanh trục đứng); `M_F16D_Light_Orange/Red`,
`M_F16D_Glass_Light` bật `_EMISSION` (màu đen). Công tắc bập bênh `Dash_Switch_*` lật quanh X local; công tắc thêm mới chép
hình `Dash_Switch_SteeringMode` vào ô trống (`HitchLight` 16, `RearFog` 23, `RearWiper` 24, `EmergencyPump` 25). Cần trên
trụ lái (xi-nhan / nháy pha / gạt mưa) = `Dash_ColumnLever_3`. Chùm sáng demo: `Art/VFX/F16D/PF_VFX_F16D_*`
(Spot theo từng bóng, `F16DDemoAssets`). Móc kéo (#108): chốt `Front/Rear Tow Hook Lock` tịnh tiến theo trục đứng (nhấc 0,26 m hở họng
trên); bản mờ cần kéo `PF_VFX_F16D_TowbarGhost_*` gắn vào gốc xe `F16D`, vòng móc đúng trục chốt, trượt bằng `AGVS.Training.DemoSlideIn`.
Gạt mưa (#107): `Wiper L/R` (cần + lưỡi liền) pivot ở trục mô-tơ, quay quanh pháp tuyến kính trước (0; 0,373; 0,928);
`Wiper_Rear_Arm` (+ `_Blade`) quay quanh trục dọc xe; `Body_Washer_Nozzle_L/R`, empty `Body_Horn` là gốc hiệu ứng (tia nước,
sóng âm `PF_VFX_F16D_WasherJet/HornWaves`). Cần trái trụ lái `Dash_ColumnLever_3`: xoay quanh trục cần = gạt mưa, đẩy dọc trục
= rửa kính; nút `_3_Button` = còi.
Bình cứu hoả (#112): nhóm rỗng `Equip_FireExtinguisher` (pivot tâm đáy, con của `F16D`) chứa `_Body`, `_Handle` (pivot chốt cò),
`_Pin`, `_Hose` (pivot đầu nối) → `_Nozzle`; giá `Fire Extinguisher Sup` đứng yên. Trục Rotate / Translate của object có tỉ lệ
âm (vd. `Fuel Cap`) đổi bằng `F16DModel.LocalAxis` (chỉ phép quay), không dùng `LocalDir`.
Khoang động cơ DEUTZ (#111): nhóm `Engine` chứa 11 mảnh (`Engine_Block`, `Engine_Dipstick` que thăm có vạch MIN/MAX, `Engine_OilFillerCap`, `Engine_CoolantReservoir`, `Engine_Radiator`, `Engine_Belt`, `Engine_AirFilter`, `Engine_HydraulicTank`, `Engine_TransmissionDipstick`, `Engine_Battery_1/2`) kèm tấm nền `Engine Pic` (`M_F16D_Interior_Fake`, lùi vào `x = 0,52 m`); `Side Door R/L` pivot bản lề trước `(±1,160; 0,851; -0,256)`, `Logo R/L` và khoá `Body_SideDoor_Lock_R/L` là con của nắp hông; `Middle Trapdoor Front/Back` pivot bản lề sau, thanh chống `Body_Trapdoor_Prop` dựng theo nắp trên.

Tổng hợp bộ phận cử động "Xem hoạt động" F16D (27/10; demo trong `F16DExploreCatalog.*.cs`, test `F16DPartDemoSmokeTests`):

| Demo (bộ phận) | Object cử động / sáng | Cử động |
|---|---|---|
| Đèn (`den_truoc`, `den_hau`, `den_nhan_biet`, `den_lam_viec`, `cong_tac_den`) | `Dash_Switch_*`, `Light_Front_*`, `Light_Rear_*`, `Light_Beacon_Reflector`, `Small Circle Light *.001` | công tắc X 12°, emission, Spin, Spot `PF_VFX_F16D_*` |
| Cần trụ lái (`cong_tac_truc_lai`) | `Dash_ColumnLever_3` (+ `_Button`) | xi-nhan quanh trục dọc xe ±10°, nháy pha quanh trục đứng −8°, gạt mưa xoay quanh trục cần, rửa kính / còi đẩy dọc trục |
| Móc kéo (`moc_keo_truoc`, `moc_keo_sau`) | `Front/Rear Tow Hook Lock` | chốt dời theo trục đứng 0,26 m; bản mờ cần kéo |
| Gạt mưa (`gat_mua`) | `Wiper L/R`, `Wiper_Rear_Arm`, `Body_Washer_Nozzle_L/R` | quanh pháp tuyến kính 80° / trục dọc xe 160°, tia nước |
| An toàn (`binh_cuu_hoa`, `chen_banh`, `thung_nhien_lieu`) | `Equip_FireExtinguisher*`, `Wheel locker*`, `Fuel Cap` | dời / xoay (trục `F16DModel.LocalAxis`), bột phun |
| Khoang động cơ (`khoang_dong_co`) | `Side Door R`, `Body_SideDoor_Lock_R`, `Middle Trapdoor Front`, `Body_Trapdoor_Prop`, `Engine_*` | nắp hông mở 80° bản lề trước, nắp trên nâng 52° + thanh chống, que thăm dầu nhấc 0,22 m |
Demo F16D viết trong các file `F16DExploreCatalog.<Nhóm>.cs` (partial); hằng dùng
trong demo để dạng property, không static readonly (thứ tự khởi tạo giữa file partial không xác định).

**Thiết bị kết nối** (25/10, `AGVS_Model_3D/Equipment/{Towbar,Dolly}`): object `<Thiết bị>_<BộPhận>[_Phụ][_Bên|_Số]` (vd. `Towbar_Head_Jaw_L`, `Towbar_ShearPin_Spare_01`, `Dolly_Wheel_FL`), material `M_Towbar_*` / `M_Dolly_*`. Trong Unity mọi object rotation 0, trục local = trục Unity; phần sẽ cử động có pivot đặt sẵn: cần kéo — ngàm, cần khoá, tay bơm, khung bánh, bánh (xoay quanh X local); dolly — càng kéo, chốt an toàn sau, cần khoá sàn (X), cầu trước + sàn xoay (Y), chốt an toàn hông (Z), chốt móc sau (tịnh tiến Y), bánh + con lăn (X). Cần kéo: gốc `Towbar` ở tâm vòng móc kéo (cao 0,55 m = chốt `Rear Tow Hook Lock` của F16D), +Z = phía vòng móc. Dolly (LVS-EQ-02): gốc `Dolly` ở **tâm khoen càng kéo** (cao 0,29 m, nằm giữa ngàm `Hitch_Rear_Jaw` / chốt `Hitch_Rear_Pin` của F4D), +Z = phía càng kéo, thân dolly về −Z, mặt sàn 0,508 m; con lăn tách từng con `Dolly_Roller_L|R_01…06` (01 ở phía càng kéo); đoàn nối: gốc dolly sau cách gốc dolly trước 2,995 m. `Container_LD3` là prop riêng (`Art/Models/Equipment/Container_LD3`, material `M_ContainerLD3_*`, gốc ở tâm mặt đáy). Bảng tên: `04_Docs/Towbar_rename_map.csv`, `04_Docs/Dolly_rename_map.csv` (tên bản cs:20 → tên theo issue #76). Xuất FBX: KHÔNG bật "Apply Transform" (object cháu bị xoay 90°) — script tự quy đổi trục trong dữ liệu.

**Xe F4D** (FBX làm lại 22/10, nguồn Blender `AGVS_Model_3D/Vehicle/F4D/02_Blender/F4D_Unity.blend`): material `M_F4D_<Nhóm>_<Tên>` (40 cái, vd. `M_F4D_Paint_Red`, `M_F4D_Dash_Indicator_Green`), texture `T_F4D_<Tên>` (22 cái), object `Nhóm_BộPhận[_Bên][_Số]` (vd. `Wheel_FL`, `Light_RearUpper_L_Turn`, `Dash_Switch_WorkingLamp`; bảng tên cũ → mới: `04_Docs/F4D_rename_map.csv`). Đổi tên thì đổi trong Blender rồi xuất lại, không đổi trong Unity. `F4DTrainingSceneBuilder` nhận bộ phận theo các tiền tố tên này.
Bộ phận cử động cho "Xem hoạt động" (LVS-ANIM-F4D-09/10, 26/10, script `02_Blender/f4d_patch_engine_extinguisher.py` sửa từ
chính `Src/F4D.fbx`): `Body_Hood` pivot ở trục bản lề sau, xoay X — góc âm nhấc mép trước (con: `Body_Hood_Handle`,
`Decal_Hood_AGVS`); `Body_Hood_Hinge_L/R` đứng ở `Body`; ty chống khí (v2) `Body_Hood_Strut_L/R` (pivot chân, xoay X) + con `_Rod` (trượt dọc ty) + giá `Body_Hood_StrutMount_L/R`; nhóm `Engine`
(`Engine_Block`, `_Dipstick`, `_OilFillerCap`, `_CoolantReservoir`, `_Belt`, `_Radiator`, `_SteeringOilTank`,
`_BrakeFluidTank`, `_AirFilter`; v2 vẽ lại theo ảnh M-095 tr. 4-5 bằng `f4d_patch_engine_v2.py`, thêm `_ValveCover`,
`_InjectorLines`, `_Alternator`, `_FuelFilter_1/_2`, `_BrakeBooster`, `_RadiatorCap`, `_IntakeHose`, `_Battery`; material
`M_F4D_Engine_*` gồm cả `_Alu`, `_Brass`); `Equip_FireExtinguisher` là nhóm rỗng (pivot tâm đáy bình) chứa
`_Body`, `_Gauge`, `_Pin`, `_Handle`, `_Hose` (→ `_Nozzle`), `_Bracket` đứng ở `Equipment`, cả bình một material
`M_F4D_FireExtinguisher` (UV theo vùng của texture). Material mới của F4D phải thêm vào `externalObjects` của
`Src/F4D.fbx.meta` (F4D nhúng material, remap từng tên) — thiếu thì Unity tạo material nhúng. Bộ phận cần nháy sáng trong
demo (`MotionAction.Light`) phải có keyword `_EMISSION` trên material (màu phát sáng đen = không đổi hình thường ngày).
Đèn (LVS-ANIM-F4D-06, `02_Blender/f4d_patch_lights.py`): `Interior_Stalk_01` (thân cần xi-nhan) pivot ở gốc cần, xoay Z
(+ = gạt lên), `Interior_Stalk_02` (núm) là con; `Light_Beacon_Reflector` (gương trong chóa đèn xoay, quay quanh Y, material
`M_F4D_Light_BeaconReflector`). `M_F4D_Light_White/Orange/Red`, `M_F4D_Dash_Indicator_Green/Blue` đã bật `_EMISSION`. Ánh
sáng thật của demo (vệt đèn pha, vệt đèn xoay) là prefab Spot light ở `Art/VFX/Training/PF_VFX_HeadlightBeam`,
`PF_VFX_BeaconSweep` (gắn qua `MotionAction.Effect`). Chuỗi vá F4D.fbx: `01_Export/stages/F4D_<n>_<bước>.fbx`, mỗi script
đọc bước trước — chạy lại đúng thứ tự (README `AGVS_Model_3D/Vehicle/F4D`).
Móc kéo (LVS-ANIM-F4D-08, `f4d_patch_hitch.py`): `Hitch_*_Pin` tịnh tiến Y; `Hitch_Front_Handle` là con của
`Hitch_Front_Pin`, pivot mép dưới; `Hitch_Rear_Handle` pivot mép dưới; lật quanh X. "Bản mờ" thiết bị trong demo (vd. càng
dolly `PF_VFX_DollyGhost_*`) là prefab hiệu ứng: mesh lấy từ FBX thiết bị, material trong suốt `M_VFX_Ghost`, chuyển động
bằng `AGVS.Training.DemoGhostMotion`.
Gạt mưa / rửa kính / quạt (LVS-ANIM-F4D-07, `f4d_patch_wipers.py`): mô-tơ gạt mưa ở mép trên kính, `Wiper_Front_Arm` và
`Wiper_Rear_Motor` (cần gạt sau) pivot ở trục mô-tơ, lưỡi là con của cần, xoay quanh pháp tuyến kính (không phải trục
local) ±90°; `Body_Washer_Nozzle_L/R` (con của `Body`, pivot đầu vòi) là gốc tia nước; `Equip_Fan_Blades` quay +Z local.

Tổng hợp bộ phận cử động "Xem hoạt động" F4D (26/10; demo nằm trong `F4DExploreCatalog`, test `F4DPartDemoSmokeTests`):

| Demo (bộ phận) | Object cử động / sáng | Cử động |
|---|---|---|
| Đánh lái (`vo_lang`) | `Interior_SteeringWheel`, `Wheel_FL/FR` | xoay trục cột lái / Y |
| Khoang động cơ (`khoang_dong_co`) | `Body_Hood`, `Body_Hood_Strut_L/R(_Rod)`, `Engine_Dipstick`, `Engine_*` | X bản lề, ty chống xoay X + cần trượt / dời / nháy |
| Bình cứu hoả (`binh_cuu_hoa`) | `Equip_FireExtinguisher`, `_Pin`, `_Hose`, `_Handle`, `_Gauge` | dời / xoay / nháy, VFX bột |
| Đèn pha, xi-nhan, khẩn nguy, đèn nhận biết | `Dash_Switch_*`, `Interior_Stalk_01`, `Light_*`, `Dash_Lamp_*`, `Dash_Turn_*`, `Light_Beacon_Reflector` | công tắc X 12°, cần Z ±10°, emission, Spin Y |
| Móc kéo sau / trước | `Hitch_Rear/Front_Pin`, `Hitch_Rear/Front_Handle`, `Dash_Gear_N`, `Dash_Warn_ParkingBrake` | chốt dời Y 60 mm, tay gạt X |
| Gạt mưa, rửa kính, quạt | `Wiper_Front_Arm`, `Wiper_Rear_Motor`, `Body_Washer_Nozzle_L/R`, `Equip_Fan_Blades`, `Dash_Switch_*Wiper/WasherSpray/CabinFan` | pháp tuyến kính ±90°, VFX nước, Z local |

**Hư hỏng gài sẵn dạng model thay thế** (25/10, bánh xẹp F4D cho T-01 bước 2): FBX riêng `Src/<Xe>_<HưHỏng>.fbx` (vd. `F4D_FlatTyre.fbx`), gốc trùng gốc xe, object `<TênGốc>_<HưHỏng>` (vd. `Wheel_FL_Flat`) cùng pivot với object gốc, material trỏ về material có sẵn của xe; script Blender đi từ FBX của xe (`AGVS_Model_3D/Vehicle/F4D/02_Blender/build_flat_tyre.py`). Code chỉ đổi mesh + dời theo chênh lệch vị trí (`AGVS.Vehicles.FlatTyre`), không thay cả xe.

**Object còn thiếu trên model xe, chưa có `.blend` gốc** (26/10, đèn báo số L của F4D cho LVS-ANIM-F4D-02): cùng cách làm — FBX riêng `Src/<Xe>_<TênObject>.fbx` (vd. `F4D_DashGearL.fbx`, script `AGVS_Model_3D/Vehicle/F4D/02_Blender/build_dash_gear_l.py` đi từ FBX của xe), gốc trùng gốc xe, object đặt tên đúng như sẽ có trong FBX xe (`Dash_Gear_L`), material có sẵn; builder của cảnh gắn vào đúng nhóm (`F4D/Dashboard`) qua `VehicleExploreSpec.PrepareVehicle`. Khi làm lại `.blend` gốc thì gộp vào FBX xe và bỏ FBX riêng (`04_Docs/F4D_DashGearL_Notes.md`).

**Công tắc cắt mát F16D** (27/10, LVS-ANIM-F16D-01): cùng cách làm FBX riêng — `Src/F16D_BatteryIsolator.fbx` (script
`AGVS_Model_3D/Vehicle/F16D/02_Blender/build_battery_isolator.py` đi từ `F16D.fbx`), `Body_BatteryIsolator_Knob` / `_Base` thay
`Battery Isolatcor Main` / `Base` (sai chính tả, trục Z dọc xe); pivot ở trục, local +Z ra ngoài mặt công tắc. `F16DExploreBuilder`
gắn vào gốc xe và ẩn 2 object cũ. Trang màn hình cho demo: `Texture/T_F16D_Screen_EDM_Boot`, `_LampTest`, `_Run`,
`T_F16D_Screen_Spicer_N` (script `AGVS_Model_3D/Vehicle/F16D/03_Textures/make_screen_pages.py`, đi từ `T_F16D_Screen_EDM_Home`),
đổi bằng `MotionAction.ScreenPage`. Tài liệu: `04_Docs/F16D_BatteryIsolator_Notes.md`, `F16D_rename_map.csv`. **Hướng xoay trong
Unity theo hệ tay trái**: góc dương = theo chiều kim đồng hồ khi nhìn từ đầu dương của trục.

## 6. Quy trình thêm asset mới

1. Nhập FBX vào `Models/` của nhóm. Trong Import Settings > Materials chọn *Use External Materials (Legacy)* hoặc *Remap* tới `.mat` có sẵn; không để material nhúng.
2. Gán material theo bảng mục 2. Ưu tiên tái sử dụng material có sẵn trong `Assets/_AGVS/Art/Materials/Warehouse`.
3. Vật đặt trên sàn thì thêm mặt phẳng bóng đổ `*_shdw` theo mục 3.
4. Tạo Prefab Variant từ FBX vào `Assets/_AGVS/Prefabs/{Environment/Warehouse,Vehicles}/<nhóm>/`. Thêm collider, đèn ở prefab, không ở FBX.
5. Kiểm tra trong `Assets/_AGVS/Scenes/Dev/AssetShowcase.unity`: không có màu hồng, không có tấm vuông đen dưới đáy, không có renderer nào dùng material `Standard`.

## 7. Dựng lại prefab kho hàng

Công cụ `Assets/_AGVS/Scripts/Editor/WarehousePrefabBuilder.cs` (menu *AGVS ▸ Dựng lại prefab kho hàng (Warehouse)*) dựng lại toàn bộ prefab từ FBX export. Nó cần prefab gốc làm mẫu: trước khi chạy, chép `[Notes]/SourceMirror/Assets/Warehouse/Prefabs` và `.../FBX` (kèm `.meta`) vào `Assets/_AGVS/_SimStuffReference/`, chạy xong thì xoá thư mục đó.

## 8. Bóng đổ và ánh sáng với bộ asset kho hàng

- Shader graph `shdr_basic_01` của bộ kho hàng **không thấy hiện bóng realtime** trên sàn khi thử trong cảnh F4D (bản gốc dựa vào lightmap và bóng giả). Vật đặt trên sàn phải có mặt phẳng bóng giả `*_shdw` (mục 3); xe hoặc vật mới không có sẵn thì dùng `Warehouse/moto/Shdw_Decal` (bóng xe) và `props/barrel/barrel_shdw` (bóng tròn dưới bánh), xem `F4DTrainingSceneBuilder`.
- Đèn trong prefab trần (`ceiling_GRP_*`) và `truck_trailer` đặt chế độ Baked; cảnh không bake lightmap thì chuyển sang Realtime và tắt bóng cho nhẹ.
- Mặt sàn `floor_TYPE_*` chỉ có material giữ chỗ màu xanh lá (`Lit`, `floor_type_A_01`, `floor_Type_B_C_D`) và một lớp phủ `decal_floor_00` (`decal_mats`): thay bằng `floor/smoothed_cast_concrete_type_01` và ẩn lớp phủ.


## 9. Âm thanh giao diện (UI-SFX-03, 28/10)

> Hướng dẫn dùng/bảo trì và gắn vào scene khác: [06_UI_AUDIO_GUIDE.md](./06_UI_AUDIO_GUIDE.md). Đọc bản đồ cue hiện tại và các điểm phải im lặng trước khi sửa âm.

- Thư mục `Assets/_AGVS/Audio/UI/`, tên `SFX_UI_<Sự_kiện>_<nn>.mp3`. Bản nguồn/giấy phép phải đối chiếu trước khi nhập; ghi link từng clip và thay đổi đã xử lý vào `Audio/AUDIO_CREDITS.md`. Không check-in clip không rõ nguồn.
- **Dùng nguyên file MP3 do người dùng cung cấp** (chốt lại 28/10): không cắt khoảng lặng/nội dung, không giới hạn thời lượng, fade, đổi gain hay chuyển WAV. Sao chép byte nguồn và đối chiếu SHA-256; giữ thời lượng đầy đủ. Audio/AUDIO_QA.csv ghi hash nguồn/project, cờ trùng byte, thời lượng, số mẫu, tần số và số kênh clip Unity.
- AudioImporter: **Force To Mono bật**, **Normalize tắt**, **Decompress On Load**, **Preload Audio Data bật** (Unity 6: defaultSampleSettings.preloadAudioData), **Load In Background tắt**. PCM cho bộ UI ngắn (giải mã từ MP3 trong Library, không nén mất dữ liệu thêm); file trong Assets vẫn là MP3 nguyên bản. Chỉnh âm lượng/cao độ qua UiSoundSet/mixer, không sửa waveform nguồn.
- `Audio/AGVS_Mixer.mixer`: Master → UI / Vehicle / Ambience. Expose `MasterVolume`, `UIVolume` (dB); volume tuyến tính chuyển bằng `20 log10(v)`, 0/mute = −80 dB. Vehicle dùng cho VehicleAudio và bank xe theo [07_VEHICLE_AUDIO_GUIDE.md](./07_VEHICLE_AUDIO_GUIDE.md); Ambience dành cho môi trường. Không đưa âm xe/còi vào UI.
- `ScriptableObjects/Config/UiSoundSet.asset`: mỗi mã `UiSound` có danh sách AudioClip và âm lượng riêng. Inspector có **Cách phát: Ngẫu nhiên / Cố định**; Cố định chọn **Âm cố định** từ chính danh sách và giữ bằng tham chiếu clip (đổi thứ tự vẫn đúng âm). Cấu hình cũ mặc định Ngẫu nhiên, tránh lặp clip vừa phát, bỏ qua ô trống. Âm cố định bị gỡ khỏi list → dùng âm hợp lệ đầu tiên; list rỗng → im lặng. Hover/Click có dao động cao độ ±3%; muốn âm hoàn toàn nhất quán đặt Dao động cao độ = 0. Nhập lại bộ âm thanh cập nhật list theo file nguồn nhưng giữ chế độ, âm cố định, gain và cao độ đã tinh chỉnh.
- `AGVS.UI.UiAudio`: dịch vụ âm thanh 2D theo cảnh, output nhóm UI, phát `PlayOneShot`, vẫn phát khi tạm dừng. Một nguồn chính giữ pitch = 1 cho cue không dao động; cue có dao động pitch mượn nguồn rảnh riêng, cấp thêm khi cần (tối đa 32 nguồn pitch), giữ cao độ/đuôi clip đang chạy. Đo trong Editor: đổi pitch 1 → 2 trên cùng nguồn PlayOneShot làm tone 440 Hz đổi thành khoảng 879 Hz, nên cần nguồn pitch độc lập. Quá tải bỏ cue pitch mới, không xếp hàng; mute/volume 0 và unload/disable dừng mọi nguồn.
- `UiSoundPlaybackPolicy` gom một cue chính/frame theo ưu tiên (Complete ưu tiên cao hơn cue thông thường; tránh Click/mở thẻ/toast trùng thao tác). Chống lặp theo mã sự kiện, dùng thời gian unscaled: Hover 60 ms, cue khác 40 ms; chỉ cập nhật mốc sau khi thực sự phát. Yêu cầu bị chặn không đẩy lùi mốc hoặc phát bù trễ.
- `UiHoverFx`: Inspector có Play Hover Sound / Play Click Sound độc lập; `UiFactory.Button` có tham số `playHoverSound`, `playClickSound` (mặc định bật). Nút phát Click qua callback trạng thái tắt Click chung qua `ExploreUI.PrepareAudioControls` hoặc `MainMenuUI.PrepareAudioControls`, áp dụng cả cảnh dựng sẵn và builder.
- Theo yêu cầu điều chỉnh bộ âm: Hover **chỉ phát trên nút UI**, không phát khi con trỏ/tâm ngắm đổi bộ phận xe/thiết bị. Các thao tác từng dùng Toggle On/Off dùng Click; bật mute im ngay, bỏ mute nghe Click. Phím H dùng Click, toast kèm theo không phát âm để không che Click.
- Bộ hiện tại có **18 MP3 / 11 cue**: Hover, Click, CardOpen, CardClose, ModeSelect, Complete, DemoEnd, ToastInfo, ToastWarning, Error, Transition. ToastInfo có 01/02; giữ tuning/Cố định/Ngẫu nhiên đã chọn khi nhập lại.
- Các cue đã gỡ: ToggleOn/Off, Progress, DemoStep, DemoPlay, SelectPart, PanelOpen/Close, SliderTick. Giữ ID số của các cue còn lại, không đánh lại số hoặc tái sử dụng ID đã gỡ. Builder chỉ nhập prefix còn dùng, không tự thêm lại 10 MP3 đã gỡ dù chúng còn trong bộ nguồn.
- Mở/đóng Pause và hủy demo dùng Click; không có cue Panel riêng. Bắt đầu và chuyển bước demo không có cue riêng, hoàn tất vẫn DemoEnd. Chọn bộ phận không có SelectPart. Thông báo "Đã khám phá" khi mở bộ phận mới chỉ hiện chữ (playSound: false), không phát ToastInfo; đủ N/N vẫn phát Complete. Các thẻ và thông báo khác giữ cue hiện có.
- Nút +/- tốc độ zoom trong Pause dùng Click cả khi đã chạm giới hạn. Thanh âm lượng và tốc độ demo dùng Click khi giá trị/nấc đổi; tải/đồng bộ UI hoặc bấm lại nấc đang chọn im lặng.
- **Con lăn camera luôn im lặng** ở ngoại thất/cabin 360° và Khám phá tự do. Giữ hành vi zoom, giới hạn, chặn input khi cuộn UI và nội suy camera; không còn lời gọi âm ở các handler con lăn.
- Cài đặt trong Esc của 4 cảnh tìm hiểu: slider Âm thanh giao diện 0–100%, nút Tắt tiếng; lưu `agvs.audio.ui` / `agvs.audio.mute`, mute giữ mức âm lượng. Âm lượng tổng trong Main Menu hiện vẫn dùng cơ chế `AudioListener.volume` có sẵn; MasterVolume được expose cho tích hợp mixer ở task tiếp theo.
- Menu **AGVS ▸ Âm thanh UI ▸ Nhập bộ âm thanh và dựng mixer** chọn thư mục MP3 nguồn; khi thay WAV cũ công cụ đổi đường dẫn qua AssetDatabase, giữ GUID và lựa chọn âm cố định. **Gắn vào bốn cảnh tìm hiểu** bổ sung UI/cấu hình vào cảnh, không dựng lại nhà xưởng/xe. Sprite sinh bằng code phải lưu qua `UiSprites.Persist` như UI khác; checkout cảnh trước khi chạy. Cảnh có chỉnh sửa chưa lưu thì công cụ từ chối đổi cảnh. Main Menu dùng menu riêng **Gắn vào Main Menu**: một UiAudio trên MainMenuUI, cùng bank/mixer; MainMenuSceneBuilder giữ tích hợp khi dựng lại, không thêm ExploreUI. Mapping bàn phím/panel/toast/chuyển cảnh xem 06; giữ âm lượng tổng AudioListener.volume.
