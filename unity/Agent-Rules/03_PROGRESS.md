# 03_PROGRESS.md — Tiến độ AGVS-Simulation (Unity)

> Agent/thành viên: đọc mục **Đang mở** + 3 mục nhật ký mới nhất trước khi làm. Xong việc thì thêm mục nhật ký
> MỚI LÊN ĐẦU (dùng mẫu cuối file) và cập nhật bảng trạng thái. Đổi quy ước → sửa file tương ứng trong `Agent-Rules/`.

## Trạng thái task Unity

| Task   | Nội dung                                                     | Trạng thái | Ghi chú                    |
| ------ | ------------------------------------------------------------ | ---------- | -------------------------- |
| CB-4.1 | Cấu trúc dự án: thư mục, assembly, Bootstrap, quy tắc, test  | 🔄 Review  | 16/10                      |
| CB-4.2 | Bộ điều khiển xe F16D (lái, ga, phanh, phanh tay)            | ⏳ Chưa    |                            |
| CB-4.3 | Bộ điều khiển xe F4D + đoàn dolly | 🔄 Đang làm | 02/11, phần 1 (lái xe) đã merge từ nhánh `CB-4.3-f4d-drive` vào `/main/develop`; còn nối dolly |
| CB-4.4 | Cảnh sân đỗ mẫu + điều kiện ngày/đêm, mưa, sương mù          | ⏳ Chưa    |                            |
| CB-4.5 | Đổi vé Launcher → token, gửi telemetry, kết thúc phiên tập   | ⏳ Chưa    | exchange-ticket đã có; chờ `/sessions/*` |
| (chờ mã) | Nhập asset kho hàng + cảnh tìm hiểu xe F4D (`Training/F4D_Explore`)  | 🔄 Review  | 21/10, chưa check-in, chờ nhánh task |
| ART-vehicle | F4D model mới (mét, tên/material chuẩn) + cập nhật prefab, builder, cảnh | ✅ Merge | 22/10, cs:6 → `/main/develop` cs:7 |
| ART-vehicle | F16D: nhập model + bảng điều khiển (màn EDM/SPICER sẵn cho code)  | ✅ Merge  | 22/10, cs:6 → `/main/develop` cs:7 |
| CHORE-structure-warnings | Dọn 4 cảnh báo kiểm tra cấu trúc dự án                | ✅ Merge  | 22/10                      |
| FEAT-lvs-f16d-explore | UC Learn Vehicle Structure — F16D: khám phá tự do + xem 360°, 35 bộ phận | ✅ Merge | 24/10, cs:10–13 → `/main/develop` cs:16 |
| FEAT-lvs-f4d-explore | UC Learn Vehicle Structure — F4D (35 bộ phận), builder dùng chung, cài đặt camera 360° | ✅ Merge | 24/10, Thái Minh Hoàng cs:14–15 → `/main/develop` (ghép với UI TMP của cs:13) |
| ART-ui-mouse-icons | Icon chuột (trái/phải/con lăn) thay phím chữ "Chuột", logo AGVS không dòng chữ ở thanh trên | ✅ Merge | 24/10, cs:18–19 → `/main/develop` (25/10, cùng FEAT-lvs-equipment) |
| FEAT-lvs-equipment | UC Learn Vehicle Structure — thiết bị kết nối: cần kéo đẩy (model chuẩn hoá, 12 bộ phận) + dolly 5 feet (12 bộ phận), không cabin | ✅ Merge | 25/10, cs:20–21 → `/main/develop` |
| ART-f4d-flat-tyre | Bánh xẹp F4D (4 bánh) + `FlatTyre` gài lỗi lốp cho T-01 bước 2 | ✅ Merge | 26/10, cs:24–25 → `/main/develop` |
| CHORE-primetween | Thêm PrimeTween 1.5.1 (tween cho "Xem hoạt động") | ✅ Merge | 26/10 |
| LVS-ANIM-F4D-00 + 05 | "Xem hoạt động" F4D: nền PartDemo/DemoStep/MotionAction (#84) + vô-lăng & hai bánh trước (#89) | ✅ Merge | 26/10, cs:34–35 → `/main/develop` cs:42 |
| LVS-ANIM-F4D-01 | "Xem hoạt động" F4D: nguồn điện & khởi động động cơ (#85) — demo Khởi động + Tắt máy | ✅ Merge | 26/10, cs:41 → `/main/develop` |
| LVS-ANIM-F4D-02 | "Xem hoạt động" F4D: cần số D/L/N/R + đèn báo số (thêm đèn L) + đèn lùi (#86) — demo Chọn số | ✅ Merge | 27/10, qua `FEAT-lvs-f4d-ui-detail-tabs` cs:58 → `/main/develop` |
| FEAT-lvs-f4d-ui-demo-speed | UI tìm hiểu xe F4D: nút tạm dừng + tốc độ demo (4 nấc), gợi ý "Esc Cài đặt", dải ảnh có vạch ngăn | ✅ Merge | 27/10, qua `FEAT-lvs-f4d-ui-detail-tabs` cs:58 → `/main/develop` |
| LVS-ANIM-F4D-03 | "Xem hoạt động" F4D: phanh tay (#87) — demo Nhả / Gài; demo liên quan hiện ở mọi bộ phận tham gia | ✅ Merge | 27/10, qua `FEAT-lvs-f4d-ui-detail-tabs` cs:58 → `/main/develop` |
| LVS-ANIM-F4D-04 | "Xem hoạt động" F4D: bàn đạp ga & phanh (#88) — demo Phanh / Ga, đèn phanh, bánh sau quay | ✅ Merge | 27/10, qua `FEAT-lvs-f4d-ui-detail-tabs` cs:58 → `/main/develop` |
| FEAT-lvs-f4d-ui-detail-tabs | Bảng Xem chi tiết: 2 tab Thông tin / Xem hoạt động, kéo giãn 8 hướng, phóng to kín màn hình; tên trong danh sách mờ dần trước icon ▶ | ✅ Merge | 27/10, qua `FEAT-lvs-f4d-ui-detail-tabs` cs:58 → `/main/develop` |
| LVS-ANIM-F16D-06 (#106) | F16D hệ thống đèn: 7 demo (dừng đỗ/cốt, pha + nháy pha, xi-nhan, khẩn nguy, nhận biết, làm việc + chốt kéo, chống mù sau); tách đèn trái/phải, 4 công tắc mới | ✅ Merge | 27/10, cs:52 → `/main/develop` |
| LVS-ANIM-F16D-08 (#108) | F16D móc kéo: nối cần kéo đẩy vào móc sau / trước (6 bước, bản mờ cần kéo) + rút – cắm chốt | ✅ Merge | 27/10, cs:53 → `/main/develop` |
| LVS-ANIM-F16D-07 (#107) | F16D gạt mưa trước (chậm / nhanh), rửa kính, gạt kính sau (24, model mới), còi | ✅ Merge | 27/10, cs:56 → `/main/develop` |
| LVS-ANIM-F16D-12 (#112) | F16D bình cứu hoả (tách model), chèn bánh, nắp thùng nhiên liệu | ✅ Merge | 27/10, cs:59 → `/main/develop` |
| LVS-ANIM-F16D-11 (#111) | F16D khoang động cơ DEUTZ (kèm model 11 mảnh + tấm nền): mở nắp hông, nắp trên, kiểm tra hằng ngày 6 bước | ✅ Merge | 27/10, cs:65 → `/main/develop` |
| LVS-ANIM-F16D-13 (#113) | Kiểm thử khói mọi "Xem hoạt động" F16D (28 demo / 13 bộ phận, chạy hết + dừng giữa chừng); việc test tay ở "Đang mở" | ✅ Merge | 27/10, cs:62, cs:66 → `/main/develop` |
| FEAT-lvs-f4d-den-chia-khoa-zoom | F4D Khám phá tự do: dời ổ khoá cho thấy từ ghế lái; ngồi ghế lái điều khiển chìa khoá / đèn báo / xi-nhan / đèn / đèn xoay; Alt hiện chuột + phóng to ×1–×4 (dùng chung) | 🔄 Review | 27/10, nhánh `FEAT-lvs-f4d-den-chia-khoa-zoom` từ `/main/develop` cs:67 |
| LVS-ANIM-F4D-09/10 (model) | #93 nắp máy (pivot bản lề, thanh chống) + khoang động cơ; #94 tách bình cứu hoả 7 bộ phận | ✅ Merge | 26/10, gộp qua `FEAT-lvs-f4d-den-chia-khoa-zoom` (UI mới); cs:33 nhánh `FEAT-lvs-anim-f4d-09-10-model` (từ develop cs:32) |
| LVS-ANIM-F4D-09/10 (demo) | Demo "Kiểm tra khoang động cơ hằng ngày" (6 bước) + "Dùng bình cứu hoả" (5 bước); gộp model cs:33 lên nền cs:35 | ✅ Merge | 26/10, gộp qua `FEAT-lvs-f4d-den-chia-khoa-zoom` (UI mới); nhánh `FEAT-lvs-anim-f4d-09-10-demo` (từ cs:35 của Hoàng) — merge sau `05-vo-lang` |
| LVS-ANIM-F4D-06 (#90) | Hệ thống đèn: 4 demo (đèn pha 17, cần xi-nhan, khẩn nguy 18, đèn nhận biết 16) + gương đèn xoay, pivot cần xi-nhan | ✅ Merge | 26/10, gộp qua `FEAT-lvs-f4d-den-chia-khoa-zoom` (UI mới); nhánh `FEAT-lvs-anim-f4d-06-den` (từ cs:36) — merge sau `09-10-demo` |
| LVS-ANIM-F4D-08 (#92) | Móc kéo: "Nối dolly vào móc sau" (5 bước, bản mờ càng dolly) + "Nhấc – hạ chốt móc trước"; gộp dolly cs:23 | ✅ Merge | 26/10, gộp qua `FEAT-lvs-f4d-den-chia-khoa-zoom` (UI mới); nhánh `FEAT-lvs-anim-f4d-08-moc-keo` (từ cs:37) — merge sau `06-den` |
| LVS-ANIM-F4D-07 (#91) | Gạt mưa trước & sau (19, 22), phun nước rửa kính (20, vòi mới), quạt cabin (21) | ✅ Merge | 26/10, gộp qua `FEAT-lvs-f4d-den-chia-khoa-zoom` (UI mới); nhánh `FEAT-lvs-anim-f4d-07-gat-mua` (từ cs:38) — merge sau `08-moc-keo` |
| LVS-ANIM-F4D-11 (#95) | Kiểm thử khói mọi "Xem hoạt động" F4D (12 demo, chạy hết + dừng giữa chừng); việc test tay ở "Đang mở" | ✅ Merge | 26/10, gộp qua `FEAT-lvs-f4d-den-chia-khoa-zoom` (UI mới); nhánh `FEAT-lvs-anim-f4d-11-kiem-thu` (từ cs:39) — merge sau `07-gat-mua` |
| LVS-ANIM-F4D-09 v2 (#93) | Vẽ lại khoang động cơ theo ảnh M-095 tr. 4-5 (18 bộ phận, 6.244 tam giác) + 2 ty chống khí nắp máy | ✅ Merge | 26/10, gộp qua `FEAT-lvs-f4d-den-chia-khoa-zoom` (UI mới); nhánh `FEAT-lvs-anim-f4d-09-dong-co-v2` (từ cs:40) — merge sau `11-kiem-thu` |
| LVS-EQ-02 (#76) | Model dolly 5 feet theo bảng tên issue (gốc tâm khoen) + container LD3 | ✅ Merge | 25/10, gộp qua `FEAT-lvs-f4d-den-chia-khoa-zoom`; cs:23; đã gộp vào `FEAT-lvs-anim-f4d-08-moc-keo` |
| ART-lvs-eq-02-dolly-v2 | Nâng cấp model 3D Dolly 5 feet (36.858 tam giác, chi tiết cơ khí thực tế) + Container LD3 (878 tam giác) + cập nhật `Dolly_Explore` | ✅ Merge | 01/11, nhánh `ART-lvs-eq-02-dolly-v2` → `/main/develop` |
| LRN-T02 | Học quy trình (LEARN) kịch bản T-02 Khởi động động cơ F4D (#114) — lát dọc chế độ học | ✅ Merge | 27/10, cs:57, 61, 63 → `/main/develop` |
| MAP-01 | Sân đỗ TSN: bố cục dữ liệu + vùng / điểm / tuyến + khối thô (#116) | 🔄 Review | 29/10, nhánh `/main/develop/MAP-01-apron-layout` |
| MAP-04 | Sân đỗ TSN: biển báo + đồ vật + đèn tín hiệu (#119) — phần 1; còn model xe phục vụ | 🔄 Review | 31/10, cùng nhánh MAP-01 |
| 1.9 | Main Menu (S-01) + chọn phương tiện (S-02) theo vai trò (#7) — điểm vào mọi cảnh, nền 3D kho 2 xe, quay về từ cảnh con | ✅ Merge | 28/10, → `/main/develop` |
| FEAT-ui-glass-v5 | Áp UI mockup v5 + Design System v8: kính xám, panel bo 4 góc, nút lá, 42 icon; Tìm hiểu xe F4D (9 màn) + Main Menu (7 màn); panel kính sau chữ trắng | 🔄 Review | 29/10, nhánh `FEAT-ui-glass-v5` từ `/main/develop` cs:84 |
| FEAT-ui-ds-v8 | Áp tiếp Design System v8: làm mờ nền sau hộp thoại / Tạm dừng / Xem chi tiết, mục menu icon 45 trong vòng 60 + tooltip, chip "Đã khám phá x/35" ở S-02, bước demo icon + số bên phải | 🔄 Review | 29/10, nhánh `FEAT-ui-ds-v8` từ `/main/develop` cs:89 |
| FEAT-ui-ds-v8 (bổ sung 30/10) | Vệt sáng đèn pha/cốt (F4D + F16D), demo đèn F16D tắt đèn xưởng như F4D, cửa F16D mở có hoạt cảnh khi vào / ra ghế, thẻ 2 nút Thông tin / Xem hoạt động, tab chế độ có icon, căn giữa UI F16D như F4D | 🔄 Review | 30/10, cùng workspace `FEAT-ui-ds-v8`, chưa check-in |
| LVS-ANIM-F16D-01 | "Xem hoạt động" F16D: nguồn điện & khởi động — demo Đầu ca / Cuối ca; UI F4D áp dụng cho F16D; công tắc cắt mát tách FBX, trang EDM/SPICER | ✅ Merge | 27/10 cs:64 → `/main/develop` 30/10 (UI develop giữ nguyên), nhánh `FEAT-lvs-anim-f16d-01-nguon-dien` |
| UI-SFX-03 (#98) | Âm UI 18 MP3/11 cue + âm xe 19 WAV/2 bank, dùng chung; cao độ F4D theo tốc độ, âm cửa F16D | ✅ Merge | 02/11, FEAT-ui-sfx-03 cs:136 → /main/develop; Run All đã kiểm tra, Packages MCP local giữ ngoài changeset |

(Mã task Unity tạm đặt nhóm `CB-4.x`; đổi theo GitHub Project nếu khác.)

## Đang mở

### Cần chốt với Backend / Launcher

- [x] Backend: `POST /auth/exchange-ticket { ticket }` → `TokenResponse` đã có (task 1.21) — vé 60 giây, dùng 1 lần.
- [x] Unity: `TelemetryBatch.attemptId` → `sessionId` (31/10). [ ] Còn lại: chuyển `/attempts…` sang `/sessions/start`,
      `/sessions/{id}/heartbeat`, `/sessions/{id}/telemetry`, `POST /sessions` (Backend task 2.4 chưa có code).
- [ ] Unity: ghi file trạng thái `%LOCALAPPDATA%\AGVS\client-status.json` cho Launcher (BR-42); xử lý
      `AUTH_SESSION_REPLACED` (MSG-80) và tín hiệu đóng cửa sổ từ Launcher (lưu phiên ABORTED).
- [ ] Launcher: gọi Unity đúng tham số `--launch-ticket --api --exercise --lang` (xem `LaunchArgs`).
- [ ] Danh sách **19 kịch bản chính thức** T-01…T-10, G-01…G-09 (SRS v6.5 Table 26; mã phải trùng `scenarios.code`
      của Backend) + 19 bài học LEARN và 10 bài luyện tập PRACTICE (Table 27).

### Việc kỹ thuật còn treo

- [ ] Bật Smart Locks trên UVC Cloud cho `*.unity *.prefab *.fbx *.png *.psd`.
- [ ] Bật quyền nhánh `/main` + `/main/develop` (chỉ Cao Thành Duy check-in/merge) trên UVC Cloud (02 §6).
- [ ] Nhánh `/main/CB-4.1-unity-structure` tạo trước khi có `/main/develop` → merge vào `/main/develop` (không
      vào thẳng `/main`). Từ CB-4.2 trở đi nhánh task là con của `/main/develop`.
- [x] Action map "Vehicle" trong `Assets/InputSystem_Actions` (01/11, CB-4.3). [ ] Còn còi, chờ âm thanh.
- [ ] Cảnh `Dev/Sandbox` là SampleScene cũ của template — thay bằng sân đỗ thử khi có art.

### Kiểm thử "Xem hoạt động" F16D còn làm tay (LVS-ANIM-F16D-13, #113)

Đã tự động: `F16DPartDemoSmokeTests` chạy mọi demo F16D (28 demo / 13 bộ phận) ở 4× + dừng giữa chừng, kiểm tra về như cũ, Console 0 lỗi. Còn lại (người / giảng viên làm):
- [ ] Xem từng demo ở tốc độ thường trong `F16D_Explore` (Xem 360° + Khám phá tự do, cabin C + ngoại thất): góc camera không bị che, nhãn 3D đọc được, mũi tên đúng chiều; ⟳ xem lại, 0,5×, nhảy bước, Esc / đổi bộ phận giữa chừng.
- [ ] Danh sách bộ phận có ▶ đúng chỗ; tiến độ "Đã xem hoạt động x/N".
- [ ] Giảng viên rà thứ tự bước + chú thích theo M-096 (khoang động cơ §2.3.2.4, đèn §2.4.12, cần trụ lái §2.4.1, đấu nối cần kéo §8.3–8.4, an toàn §7, §9).
- [ ] Gắn âm thanh còi khi có bộ âm thanh UI (UI-SFX).

### Kiểm thử "Xem hoạt động" F4D còn làm tay (LVS-ANIM-F4D-11, #95)

Đã tự động: `F4DPartDemoSmokeTests` chạy cả 12 demo ở 4× + dừng giữa chừng, kiểm tra về như cũ, Console 0 lỗi.
Còn lại (người / giảng viên làm):
- [ ] Xem từng demo ở tốc độ thường trong `F4D_Explore` ▸ Xem 360°: góc camera mỗi bước không bị thân xe che; nhãn 3D
      đọc được; mũi tên cong đúng chiều; chuyển cảnh về đúng chế độ / khu vực cũ, thẻ mở lại.
- [ ] Khám phá tự do: nhắm từng bộ phận có demo → E → V chạy được; HUD mờ khi demo chạy.
- [ ] Giảng viên rà nội dung + số "giá trị minh hoạ" của 12 demo (đánh lái, khoang máy, bình cứu hoả, 4 demo đèn, 2 móc
      kéo, gạt mưa, rửa kính, quạt) so với M-095; chốt vị trí đèn làm việc sau (`Light_RearTop_R` chưa có công tắc), cần
      xi-nhan bên phải cột lái (giáo trình: trái), chiều gạt cần xi-nhan, mô-tơ gạt mưa ở mép trên kính (issue: mép dưới).
- [ ] Đo khung hình trên máy cấu hình thấp khi demo có hiệu ứng (bột chữa cháy, tia nước, đèn Spot).

## Nhật ký (mới nhất ở trên)

### 2026-11-07 · DOCS-v7-baseline · Agent-Rules khớp baseline v7.0

**Đã làm**: 01 §1 nguồn nghiệp vụ = baseline v7.0 (phiếu đăng ký, SRS, SDD, Use case 49 UC, ERD v7.0; bản sao ở `AGVS-Backend/docs/reports`, `docs/diagrams`), hợp đồng contract.6. Bài duyệt xong là READY; Training Manager publish thành PUBLISHED (thư viện luyện tập, học viên luyện không cần vào lớp, nằm trong `/client/exercises.predefined`) hoặc withdraw (UC-49). Instructor/TM trình diễn mọi bài READY/PUBLISHED.

**Kiểm chứng**: chỉ đổi tài liệu, không đổi code/asset.

**Việc cho người làm tiếp** (BM02 Review 2): mã kịch bản seed phải là T-01…T-10, G-01…G-09 (SR-12); chuỗi hiển thị chuyển ra resource (SR-34); StepEngine dùng mức trừ của Score Rule (SR-33); Join Class và số bài giao đang là mock (SR-21).

### 2026-11-02 · UI-SFX-03 · Cao độ F4D theo tốc độ và âm cửa dành cho F16D; đồng bộ develop cs135

**Thay đổi cuối cùng**: dùng nguyên loop F4D đã chọn, cao độ tăng/giảm mượt theo tốc độ tuyệt đối trên cùng thang 0–28 km/h cho D/L/R; 0→pitch 1, R 8→1,6, 20→2,5, 28→3,1. Không lấy tiếng máy tua cao rồi giảm volume, không tạo âm mới. N/F16D giữ cách theo RPM cũ, bíp giữ pitch 1. Không đổi vật lý/giới hạn D27/L12/R8.

**Cửa cabin**: F4D không có cửa: gỡ callback/coroutine âm cửa khi lên/xuống và để trống hai reference trong VS_F4D. Giữ nguyên hai WAV/GUID/hash và gán vào VS_F16D; builder dựng lại không gắn nhầm cửa F4D. F16D vẫn lưu bank cho controller/scene về sau, không tự gắn vào cảnh tìm hiểu.

**Tích hợp**: nhận develop cs135 gồm map TSN và tên scene tiếng Anh; gộp ba chiều code/tài liệu, dùng bố cục cảnh lái develop và gắn lại âm/UI qua Unity API. Giữ toàn bộ 18 MP3 UI, 19 WAV xe, mixer/tuning và metadata. Hai Packages MCP local giữ ngoài changeset. Yêu cầu người dùng: check-in nhánh âm thanh rồi merge vào /main/develop.

**Kiểm chứng lượt check-in**: Run All EditMode 182/182; Run All PlayMode 78/80, chạy lại riêng 5/5 qua, bao phủ đủ 80 case, không skip. Hai case đo biên độ dây đai F16D và đuôi MP3 cần chạy lại. Bài dây đai chạy tốc độ thường để lấy mẫu chuyển động 0,2 s, giữ nguyên assert 1,2 cm; không sửa runtime hoặc bỏ assert. Test chồng cue dùng clip dài trong bộ nhớ để tránh MP3 hết tự nhiên ở FPS thấp; bài MP3 gốc được chạy lại riêng. Console cuối 0 lỗi; cấu trúc hợp lệ, không Missing Script/Prefab; WAV/UI/mixer và Packages local giữ hash.

**Cách test**: Play Apron_F4D_Drive, B → K ON/chờ xông → giữ K đề. Vào D/nhả phanh tay, W tăng tốc rồi S giảm: tiếng máy trầm→cao→trầm, volume không bị giảm theo tốc độ; dừng rồi R, giữ W: chỉ lên mức khoảng 3–4/10 tại 8 km/h. F xuống/lên sau gài phanh tay: không tiếng cửa. H/G và Pause volume/mute/resume vẫn đúng. Hai cue cửa có trong VS_F16D và phát được bằng bộ phát chung. Từ MainMenu vào/quay lại F4D_Explore, F16D_Explore, Towbar_Explore, Dolly_Explore; map và tên scene mới giữ nguyên. Theo quy trình 01/02/04, không merge lên /main.


### 2026-11-02 · REF-english-scene-names · Đổi tên cảnh tìm hiểu xe sang tiếng Anh

**Đã làm**: `F4D_TimHieuXe` → `F4D_Explore`, `F16D_TimHieuXe` → `F16D_Explore`, `Towbar_TimHieu` → `Towbar_Explore`, `Dolly_TimHieu` → `Dolly_Explore`; volume profile `VP_<cảnh>` đổi theo. Hằng `SceneNames.F4DExplore`, `F16DExplore`, `TowbarExplore`, `DollyExplore`. Đổi bằng `cm mv` cả file lẫn `.meta` nên GUID giữ nguyên, Build Settings chỉ đổi đường dẫn. Report 4 (SDD v6.7) dùng tên mới.

**Cách test**: Mở `MainMenu` ▸ Play ▸ chọn F4D rồi F16D, cảnh tìm hiểu xe mở được; Test Runner PlayMode `F4DExploreSmokeTests`, `F16DExploreSmokeTests`, `EquipmentExploreSmokeTests`, `MainMenuSmokeTests`.

**Sửa test**: `EquipmentExploreSmokeTests` lấy thiết bị là con duy nhất của nhóm `Vehicle` thay vì tìm theo mã: cảnh dolly đặt tên instance `Dolly5Feet` nên test dolly hỏng từ trước.

**Số đo**: PlayMode `F4DExploreSmokeTests`, `F16DExploreSmokeTests`, `MainMenuSmokeTests` 3/3; `EquipmentExploreSmokeTests` 2/2.

**Ảnh hưởng Agent-Rules**: 01 §3, 05 §1, 03.

### 2026-11-02 · MAP-05 (4) · Vẽ lại sân đỗ T1 theo thực tế, vạch sơn, xe phục vụ, đài kiểm soát, nhà chứa máy bay

**Đã làm**: `ApronLayoutDefaults` phiên bản 5 đo theo OpenStreetMap, asset `AL_TSN_T1` tự ghi đè khi dựng: stand 17-22 có ống lồng, 23-24 đỗ xa, 29-32 bên kia đường lăn, đường công vụ sát nhà ga `SVC-3`, tuyến `RT-HEAD`, biển `HeightLimit`. **Đổi số stand**: stand trống của kịch bản là 20 (`WAIT-20`, `NOSEGEAR-20`, `PB-01`). Chiều cao mặt đất hạ về 0,02-0,032 m, vạch sơn 0,036 m (trước 0,075 m) nên không hở khi nhìn thấp, nét dày ×1,7. Bó vỉa dùng `M_Apron_Kerb` (shader mặt đất làm mặt đứng ra đen). Bê tông giảm độ nổi và mảng bẩn.

**Model mới**: `AGVS_Model_3D/Environment/ApronGSE/02_Blender/build_apron_gse.py` dựng GPU, băng chuyền, xe nâng ULD, xe thang, xe tra nhiên liệu, xe buýt, đài kiểm soát, nhà chứa máy bay, kèm atlas `T_Apron_GSE_Atlas` tự vẽ bằng numpy, 1 material `M_Apron_GSE`, mỗi xe 1 draw call, 2 mức LOD. Bỏ code xe khối cũ, khối nhà hàng hoá trong `ApronScenery`.

**Quyết định**: Khác OSM có chủ ý ghi ở `AGVS_Material/Map_TSN/T1_DoiChieu_ThucTe.md`. Xoá prefab `PF_Svc_*`, `PF_Apron_ControlTower`, `PF_Apron_Hangar` rồi dựng lại khi xuất lại FBX. Mỗi lần xoá prefab, lần dựng đầu log "Missing Prefab" từ cảnh cũ, cảnh mới sạch.

**Cách test**: AGVS ▸ Map ▸ Dựng sân đỗ TSN; AGVS ▸ Lái xe ▸ Dựng cảnh lái thử F4D; Test Runner EditMode `ApronLayoutTests`, PlayMode `F4DDriveSmokeTests`, `BootstrapSmokeTests`, `ApronPerfTests`. Mở `Apron_TSN` ▸ Play, bay dọc đường sát nhà ga z = 322.

**Số đo**: `ApronLayoutTests` 9/9; PlayMode `F4DDriveSmokeTests` 3/3, `BootstrapSmokeTests` 1/1, `ApronPerfTests` 1/1. Editor, RTX 3050 Ti: cao nhất 1.405 draw call, thấp nhất 122 FPS. Càng mũi chỉ hiện chi tiết từ 22% màn hình (trước 8%: 1.623 draw call, vượt 1.500).

**Chưa kiểm**: Chưa nối cần kéo, chưa thử va chạm khi lái, chưa đối chiếu AIP, chưa rõ giấy phép model Holophane.

**Ảnh hưởng Agent-Rules**: 01 §4, 03, 05 §1. `Map_TSN_Zones.png` chưa xuất lại.

### 2026-11-02 · MAP-05 (3) · Cột đèn pha Holophane, đối chiếu sân đỗ T1 thực tế

**Đã làm**: Thay 18 cột đèn khối vuông bằng `PF_Apron_HighMast` (Art/Models/Apron/HighMast/HighMast.fbx). Model gốc GLB 1,22 triệu tam giác, 1.112 mesh; script `AGVS_Model_3D/Environment/HighMast/02_Blender/build_high_mast.py` gom 3 nhóm `Pole`, `Housing`, `Lens`, voxel remesh rồi Decimate: LOD0 8.918, LOD1 2.248, LOD2 674 tam giác. Mặt đèn `Lens` sáng theo đêm qua `ApronLighting`.

**Đối chiếu map**: `AGVS_Material/Map_TSN/T1_DoiChieu_ThucTe.md`. Chọn T1 theo M-095 tr. 5-8. Bố cục hiện tại lệch thực tế ở số stand, khoảng cách stand, đường công vụ sát nhà ga, chưa vẽ lại.

**Cách test**: AGVS ▸ Map ▸ Dựng sân đỗ TSN; AGVS ▸ Map ▸ Kiểm tra LOD; Test Runner EditMode `ApronLayoutTests`; mở `Apron_TSN` bay quanh cột đèn, bấm N xem đèn sáng ban đêm.

**Chưa kiểm**: Chưa Play ban đêm, chưa chạy PlayMode, chưa đo hiệu năng. Chưa rõ giấy phép model Holophane (tải về không kèm file giấy phép).

**Ảnh hưởng Agent-Rules**: 01 §4, 03, 05 §1.

### 2026-11-02 · MAP-05 (2) · Tàu bay, nhà ga, ống lồng thật trong Apron_TSN

**Đã làm**: Nhánh `/main/develop/MAP-05-nha-ga-tau-bay` từ develop cs:128. `ApronAirportModels` lấy 3 phần từ FBX `Vietjet_Airport_Scene` của An, bỏ mặt đất và vạch sơn của FBX vì sân đỗ sinh từ `AL_TSN_T1`. Gộp theo vật liệu thành prefab `Prefabs/Environment/Apron/Airport/PF_Apron_*` có LODGroup và collider hộp. Tàu bay đặt theo mũi tàu ở 7 stand có `occupied`, ống lồng ở 2 stand `contact` (12, 13), nhà ga theo `terminalFrontZ`. Thay khối thô tàu bay, nhà ga, ống lồng; đài kiểm soát và hangar vẫn là khối thô. Thêm `Concrete_UnderTerminal` dưới mái nhà ga.

**Quyết định**: Ống lồng trong FBX ở tư thế thu về nên builder quay và kéo dài tới cửa trước bên trái; hành lang cố định kéo dài để chạm nhà ga. Xoá prefab `PF_Apron_*` rồi dựng lại khi đổi FBX hoặc `terminalFrontZ`.

**Cách test**: AGVS ▸ Map ▸ Dựng sân đỗ TSN; mở `Apron_TSN` ▸ Play, bay tới stand 12: ống lồng chạm cửa trước tàu bay, stand 14 trống, không lộ cỏ trước nhà ga. AGVS ▸ Map ▸ Kiểm tra LOD. Test Runner EditMode `ApronLayoutTests`, PlayMode `F4DDriveSmokeTests`.

**Đưa về A320**: Chốt dùng A320 theo SRS. `ApronAirportModels.ToA320` sửa mesh lúc dựng: bỏ 2 đoạn thân tránh dòng chữ hãng, dời cánh + động cơ + càng chính 1,34 m về sau, đổi viền cửa thừa sang màu thân. Đạt dài 37,57 m, cao 11,76 m, sải cánh 35,82 m (Airbus 35,80 m), hai càng cách 12,64 m, càng mũi cách mũi tàu 5,07 m, lốp mũi Ø 0,762 m, lốp chính Ø 1,168 m. Càng mũi dùng `Vietjet_Airport/NoseGear_A320.fbx` do Duy gửi. Đổi tên node trong FBX `Aircraft_Vietjet_A320`, `Aircraft_A320_Transform`, prefab `PF_Apron_Aircraft_A320`, menu "Dựng cảnh xem Vietjet & Sân đỗ". Càng mũi giữ từng bộ phận dưới nhóm `NoseGear` của mỗi tàu (không gộp mesh, không static batching). Xoá 2 cảnh test `Vietjet_Airport_Preview`, `Apron_Vietjet_Test`; `VietjetAirportPreviewBuilder` chỉ còn nhập FBX và tạo prefab nguồn `Vietjet_Airport_Scene`, menu "Nhập lại model sân bay Vietjet".

**Chưa kiểm**: Góc nhìn toàn cảnh đo trước khi đổi A320: 2.723 draw call, vượt mục tiêu 1.500 của MAP-07 (Editor, máy phát triển, 86 FPS). Chưa chạy `ApronPerfTests`, chưa lái xe tới gần tàu bay để thử collider, chưa nối cần kéo vào càng mũi mới.

**Ảnh hưởng Agent-Rules**: 01 §4, 03.

### 2026-11-02 · UI-SFX-03 · Xác nhận nguồn ElevenLabs và bàn giao check-in bộ âm UI/xe

**Yêu cầu**: người dùng xác nhận âm động cơ F16D được tự tạo bằng ElevenLabs AI, Codex xử lý hậu kỳ; bổ sung hồ sơ rồi check-in nhánh hiện tại.

**Nguồn**: cập nhật VEHICLE_AUDIO_CREDITS.md, cả 5 mục động cơ F16D trong VEHICLE_AUDIO_MANIFEST.json và 07_VEHICLE_AUDIO_GUIDE.md. Giữ nguyên WAV/hash/import, bank/tuning; không gán CC0 hoặc suy đoán gói ElevenLabs. Các mục nhật ký trước ghi thiếu nguồn là trạng thái tại thời điểm đó, được bổ sung bởi xác nhận mới này.

**Phạm vi check-in**: tích hợp UI Main Menu và bộ âm xe đã hoàn thành trên /main/develop/FEAT-ui-sfx-03 từ cs:129; F4D hoạt động trong prefab/cảnh lái, F16D chỉ lưu bank cho scene sau. File + .meta đi cùng nhau; hai Packages MCP local giữ ngoài changeset. Không merge nhánh.

**Kiểm chứng trước check-in**: Run All EditMode 177/177; PlayMode: lượt Run All 77/78; một bài bị log lỗi tiến trình Relay của Unity AI Assistant, chạy lại riêng bài đó 1/1 qua; toàn bộ 78 case đã qua giữa các lượt, không skip. Không sửa test hoặc package để bỏ qua lỗi. Console cuối 0 lỗi sau khi Clear và chạy lại, cấu trúc hợp lệ, không Missing Script/Prefab. Scene và hai bank không dirty; một bộ phát xe, một UiAudio và một AudioListener trong cảnh lái. Quét toàn bộ dependencies scene/prefab: F16D chưa có tham chiếu. InputSettings được khôi phục sau test, toàn bộ 19 WAV giữ hash. Các lượt PlayMode liên quan ở trên được bổ sung bằng lượt Run All và chạy lại nêu trên.

### 2026-11-02 · UI-SFX-03 · Khôi phục tích hợp sau khi các file tracked quay về bản cũ

**Lỗi người dùng báo**: ba lỗi compile: MainMenuAudioTests gọi Toast(warning: true) nhưng MainMenuUI cũ thiếu tham số; VehicleAudioTests thiếu reference Unity.InputSystem trong asmdef; VehicleAudioBuilder gọi BuildVehicleAudioSettings nhưng DriveHud cũ thiếu hàm.

**Đối chiếu**: SHA-256 cho thấy các file tích hợp Main Menu đã trở lại đúng bản trước task Main Menu; HUD/Session/DriveSceneBuilder/asmdef và scene/prefab/input trở lại bản trước task âm xe, trong khi 31 file mới đối chiếu vẫn đúng bản đã kiểm thử. Không suy đoán thao tác nào đã hoàn nguyên chúng. Hai Packages cũng chỉ thiếu đúng dependency MCP local đã tồn tại trước task.

**Sửa**: khôi phục các file code/tài liệu tích hợp từ bản đã kiểm thử, giữ nguyên file âm/bank/tuning mới. Khôi phục dependency MCP local, nối lại Editor, checkout rồi gắn lại Main Menu + prefab/cảnh lái F4D qua Unity API; không chép YAML scene/prefab bằng tay. Input cũ giữ nguyên, chỉ bổ sung H/G. F16D vẫn chỉ có bank sẵn, không scene/prefab tham chiếu.

**Kiểm chứng sau sửa**: EditMode **177/177**, PlayMode liên quan **20/20** qua; Console cuối **0 lỗi**, không Missing Script/Prefab, scene/bank sạch; cấu trúc hợp lệ. Lưu backup trước sửa và các phản hồi/test tại Vehicle_Audio_Repair_2026-11-02 trong workspace tài liệu. Không check-in/merge; thay đổi âm UI/xe và metadata đi cùng nhau khi review, tránh giữ code gọi mới nhưng hoàn nguyên riêng các hook/runtime/asmdef.


### 2026-11-02 · UI-SFX-03 · Âm xe F4D hoạt động, bank F16D sẵn cho scene sau

**Yêu cầu**: đưa bộ âm xe đã chọn vào Unity; F4D gắn cảnh lái hiện có, F16D chỉ lưu sẵn chờ scene/controller. Code/cấu hình/cài đặt dùng lại ở nhiều scene, không ghép vào bank UI.

**Đã làm**: nhập 19 WAV vào Audio/Vehicles/F4D, F16D, Shared; hai VehicleSoundSet tại ScriptableObjects/Config/Vehicles. F4D_Drive.prefab có VehicleAudio + adapter F4DDriveAudio đọc Cabin/Powertrain thật. Đề→idle nối lịch DSP, pitch bám RPM có làm mượt; tiến/lùi/tắt theo state, bíp riêng pitch 1. F4D giữ nguồn Iveco đã chốt; F16D giữ bộ User_Diesel_04, chưa gắn scene/prefab nào. Không dùng bản demo/ramp làm loop hoặc trộn bíp hai lần.

**Thao tác**: B dùng công tắc đã tích, K dùng tiếp điểm khóa ON/START/OFF; H còi lần thứ nhất đã chốt (cần nguồn chính/người lái), G công tắc quạt (chạy khi có điện); F lên/xuống hợp lệ có cửa mở/đóng. Tiếng đóng chờ hết clip mở 1,55 s; nguồn cửa riêng, thao tác mới thay chu kỳ cũ thay vì chồng tiếng. Còi F16D là lần thứ ba, chỉ nằm trong bank. Giữ logic/điều kiện an toàn/thời gian đề vật lý.

**Dùng chung**: VehicleAudio chỉ nhận VehicleAudioState/cue, không biết scene/controller; bank chỉ giữ clip/gain/pitch/crossfade/khoảng nghe 3D. VehicleAudioSettings lưu agvs.audio.vehicle / agvs.audio.vehicle.mute, áp dụng mọi bộ phát, tách nhóm Vehicle khỏi UI. Pause có VehicleAudioSettingsUI dùng lại được; UiAudio trên DriveHud dùng bank UI cũ cho nút/Click. Mute/0 dừng nguồn ngay, unmute không phát bù; timeScale 0 pause nguồn/lịch xe, UI vẫn chạy; unload/disable không giữ tiếng cảnh cũ. Builder riêng và DriveSceneBuilder giữ tích hợp khi dựng lại.

**Kiểm chứng cuối**: toàn bộ EditMode **177/177**, PlayMode liên quan **20/20** (VehicleAudioPlayTests 9, F4DDriveSmokeTests 3, MainMenuAudioTests 4, MainMenuSmokeTests 1, UiAudioSmokeTests 3) qua, không fail/skip. Đây là nhóm PlayMode liên quan, không phải Run All toàn project. Console cuối 0 lỗi, cấu trúc hợp lệ, không Missing Script/Prefab; scene và hai bank không dirty. Một bộ phát xe, một UiAudio và một AudioListener trong cảnh lái. Quét dependencies toàn bộ scene/prefab: không có tham chiếu tới bank F16D. InputSettings được phục hồi đúng flags và chính sách focus mặc định sau test. Các lượt đầu lộ test phím phụ thuộc focus và InputManager tự hủy settings tạm khi thay; fixture dùng clone, bảo toàn object/flags gốc rồi phục hồi trong finally, giữ các assert hành vi. Chạy lại nhóm đầy đủ qua, sau chỉnh chu kỳ cửa chạy nhóm đầy đủ lần cuối 20/20. Đã xem ảnh Game View Pause 1920×1080: slider/mute/nút và H/G rõ, không chồng HUD. Kiểm tra code không thay thế nghe duyệt trên loa.

**Bảo toàn**: 18 WAV sao chép nguyên byte; riêng Start F4D tách nguyên mẫu PCM [0,110400) từ bản Start_Idle_Continuous. Ghép PCM Start + Idle khôi phục chính xác nguồn liền mạch. Import mono/PCM không normalize, không thay WAV bằng importer; hash/độ dài trong manifest/QA và test. Input Actions chỉ thêm H/G, giữ nguyên mọi field/map/binding/ID cũ (không ghi lại toàn asset bằng ToJson). Các Transform của prefab cũ giữ nguyên; cảnh chỉ bổ sung âm và control/hint cần thiết, không dựng lại sân đỗ/xe/HUD. Bộ UI 18 MP3, mixer/UiSoundSet và phần Main Menu trước đó giữ nguyên nội dung; hai Packages MCP local giữ nguyên.

**Nghe duyệt**: Play Apron_F4D_Drive; B → K (chờ xông) → giữ K đề; nghe idle, tăng/nhả ga, dừng rồi vào R/nghe bíp; K tắt. H còi, G quạt, F lên/xuống sau gài phanh tay. Esc chỉnh volume/mute, resume và thử lại; đổi scene/instantiate prefab không nhân service. F16D chưa có scene lái nên không tự gắn vào cảnh Tìm hiểu.

**Bàn giao/rule**: thêm 07_VEHICLE_AUDIO_GUIDE.md và nạp ở 00/CLAUDE, cập nhật 01/03/05/06. Credits/manifest/QA riêng trong Audio/Vehicles. Máy F16D là nguồn người dùng cung cấp, tác giả/giấy phép nguồn chưa có trong hồ sơ, không tự gán CC0. Toàn bộ lượt bổ sung này lưu local trên FEAT-ui-sfx-03, chưa check-in/merge.


### 2026-11-02 · UI-SFX-03 · Bổ sung âm UI cho Main Menu

**Yêu cầu**: gắn âm UI còn thiếu ở Main Menu, tuân theo bộ 11 cue hiện có và quy tắc scene/UI. Làm trên `/main/develop/FEAT-ui-sfx-03` sau đồng bộ cs:129; lượt bổ sung này chưa check-in.

**Đã làm**: MainMenu lưu một UiAudio trên MainMenuUI, gán bank có sẵn, không thêm ExploreUI. Nút dùng Hover/Click; bàn phím/gamepad đổi focus dùng Hover; mở/đóng S-02/S-09/modal dùng Click theo thay đổi trạng thái, các nút chuyên biệt tắt Click chung để không trùng. Stepper cài đặt vẫn Click. Toast thông thường dùng ToastInfo, chưa nối Backend dùng ToastWarning; chuyển cảnh có fade dùng Transition. Vào scene và đồng bộ role/settings/cùng trạng thái panel im lặng. Giữ âm lượng tổng MainMenuSettings → AudioListener.volume và volume/mute UI dùng chung; không tạo cue/cơ chế âm mới.

**File chính**: MainMenuUI.cs, MainMenuController.cs, MainMenu.unity, UiAudioBuilder.cs, MainMenuSceneBuilder.cs và MainMenuAudioTests.cs + .meta. Có menu riêng `AGVS → Âm thanh UI → Gắn vào Main Menu`; builder Main Menu giữ tích hợp khi dựng lại, không dựng lại mixer/bank.

**Kiểm chứng**: toàn bộ EditMode **167/167** qua. PlayMode MainMenuAudioTests + MainMenuSmokeTests **5/5**, hồi quy UiAudioSmokeTests + UiAudioInteractionTests + ZoomWheelAudioTests **11/11** qua, không fail/skip. Phạm vi PlayMode là các nhóm liên quan, không ghi nhận một lượt Run All mới. Test bao gồm chuột/bàn phím, chống Click trùng, toast/priority, settings/mute, timeScale 0 và chuyển cảnh/vòng đời service; fixture phục hồi PlayerPrefs và trạng thái runtime. Console 0 lỗi, cấu trúc hợp lệ, không Missing Script; scene/bank sạch, một UiAudio active và một AudioListener. Gắn cấu hình hai lần không tạo service trùng. Đối chiếu file scene cuối: giữ toàn bộ 1.002 Transform/RectTransform gốc, không mất node; chỉ thêm service và serialize cờ âm nút. Hash 18 MP3, mixer, UiSoundSet, credits/QA và hai Packages local giữ nguyên. Chưa đánh giá chất âm qua loa.

**Nghe duyệt**: Play MainMenu; hover nút/dùng mũi tên; mở/đóng Cài đặt và Thoát bằng chuột/Enter/Esc; +/- âm lượng; thử mục chưa có và tham gia lớp; chọn F4D/F16D rồi trở lại menu. Mỗi thao tác có đúng cue, mute/tổng về 0 giữ im lặng, bố cục và điều hướng giữ nguyên.

**Ảnh hưởng Agent-Rules**: cập nhật 01 (builder), 03, 05 và 06; bổ sung hướng dẫn nghe trong Audio/UI_SFX_03_REVIEW.md.

### 2026-11-02 · UI-SFX-03 · Đồng bộ develop cs:128 vào nhánh âm thanh

**Yêu cầu**: lấy cập nhật mới của nhóm từ `/main/develop` về `/main/develop/FEAT-ui-sfx-03` trước khi tích hợp bộ âm xe F4D/F16D. Merge trong workspace nhánh âm thanh, không đưa nhánh âm thanh vào develop/main.

**Ghép xung đột**: giữ UI DS v8, model Dolly/F16D, map và code lái mới từ develop; ghép lại các lời gọi âm trong ExploreController/ExploreUI/ExploreUI.Demo và API UiFactory.Button. Cài đặt âm UI chuyển vào trang Cài đặt mới; tốc độ demo dùng nút thay slider, giữ chống Click khi bấm lại cùng nấc. Fixture âm UI cô lập/phục hồi tiến độ khám phá vừa được develop bổ sung lưu qua PlayerPrefs. Scene được xử lý bằng Unity Editor, không ghép YAML bằng tay.

**Bảo toàn**: hai thay đổi local chỉ bổ sung MCP trong Packages/manifest.json và packages-lock.json được sao lưu rồi phục hồi nguyên byte, giữ ngoài kết quả check-in. Giữ bộ UI MP3, mixer và tuning UiSoundSet. Bộ âm xe mới đã được người dùng chấp nhận về số lượng; chưa nhập vào Unity trong lượt đồng bộ này.

**Kiểm chứng**: toàn bộ EditMode **167/167** qua. Lượt PlayMode đầy đủ **63/65** qua; hai lỗi do test tìm đường dẫn `Vehicle/Dolly` cũ (model mới là `Dolly5Feet`) và trùng tên hai nút Settings. Đã sửa riêng các điểm tìm đối tượng, giữ các assert hành vi, chạy lại toàn bộ `EquipmentExploreSmokeTests` + `UiAudioInteractionTests`: **9/9 qua** (gồm hai case từng lỗi). Không ghi nhận một lượt Run All PlayMode thứ hai. Kiểm tra cuối: không lỗi biên dịch, Console 0 lỗi, cấu trúc hợp lệ, scene/bank không dirty; hash 18 MP3, mixer và UiSoundSet giữ nguyên. Đối chiếu 865 RectTransform gốc mỗi cảnh F4D/F16D: không mất node hay đổi vị trí/kích thước, ngoại trừ tăng panel Cài đặt 640×330 → 640×520 để chứa âm UI. Dolly/Towbar nâng UI cũ bằng builder; lưu thêm 9 sprite sinh cùng .meta. Hai file cấu hình package MCP local giữ nguyên byte và nằm ngoài check-in. Cài đặt hiện tại sau khi tiếp tục phiên và chạy lại test được giữ nguyên.


### 2026-11-02 · CB-4.3 (bổ sung 7) · Bảng phím không nền, vô-lăng chậm thêm 30 %

**Đã làm**: `DriveHud`: bảng phím bỏ panel, chữ trắng SemiBold có bóng mềm (material `Art/Materials/Training/M_TMP_KeyHint`, `DriveSceneBuilder` tạo), phím nền đen 62 %, chữ đứng ngay sau phím. `TractorDriveModel.SteerRateDegrees` 59,5 → 41,6 °/s.

**Cách test**: mở `Apron_F4D_Drive` ▸ Play: bảng phím không nền, đọc được trên bê tông sáng và mặt đường tối; giữ A hoặc D: vô-lăng tới hết lái sau ~0,8 giây. Test Runner PlayMode `F4DDriveSmokeTests`, EditMode `TractorDriveModelTests`.

**Ảnh hưởng Agent-Rules**: 03.

### 2026-11-01 · CB-4.3 (bổ sung 6) · Bảng phím về mép trái, HUD sát đáy, vô-lăng chậm hơn 15 %

**Đã làm**: `DriveHud`: bảng phím về lại giữa mép trái như bổ sung 4, thay thanh đáy của bổ sung 5; bảng đồng hồ hạ sát đáy, giữ tỉ lệ 87 %. Task bài tập sẽ đặt bên phải. `TractorDriveModel.SteerRateDegrees` 70 → 59,5 °/s (vô-lăng và bánh trước cùng chậm 15 %, góc lái tối đa không đổi).

**Cách test**: mở `Apron_F4D_Drive` ▸ Play: bảng phím giữa mép trái, bảng đồng hồ sát đáy; Z ẩn hiện HUD; giữ A hoặc D: vô-lăng tới hết lái sau ~0,6 giây. Test Runner PlayMode `F4DDriveSmokeTests`, EditMode `TractorDriveModelTests`.

**Ảnh hưởng Agent-Rules**: 03.

### 2026-11-01 · CB-4.3 (bổ sung 5) · Căn 3 gương nhìn ra sau, thanh phím dưới đáy, thu nhỏ HUD

**Đã làm**
- `DriveSceneBuilder`: hướng nhìn gương hông gần song song thân xe (`±0,04; −0,05; −1`), gương trong chúc xuống (`0; −0,18; −1`) để nhìn qua kính sau, dưới mô-tơ gạt mưa. Pháp tuyến ảo là phân giác giữa hướng về mắt và hướng cần thấy; không xoay mesh.
- `PlanarMirror.Setup` thêm `clipOffset`; prefab `F4D_Drive` dùng −0,06 m vì mặt phẳng đã chỉnh lệch mesh, vỏ gương nhô qua mặt phẳng và hiện thành mảng đen. Cảnh tìm hiểu xe giữ mặc định 0,005.
- 3 shader sân đỗ (`ApronSurface`, `ApronPaint`, `ApronStain`) tính sương mù theo độ sâu camera: phép chiếu xiên của camera gương làm clip z sai, mặt đất trong gương bị trắng nhạt.
- `DriveHud`: thanh phím chuyển xuống đáy màn hình, bảng đồng hồ thu còn 87 %, góc trái chừa cho Task bài tập.

**Cách test**: mở `Apron_F4D_Drive` ▸ Play ▸ V về ghế lái. Rê chuột sang trái: gương trái thấy mặt đường và vạch phía sau xe, đường chân trời ở giữa gương. Sang phải: gương phải tương tự. Nhìn lên giữa: gương trong thấy mặt đường qua kính sau, cần gạt mưa sau và mô-tơ ở mép trên. Thanh phím ở đáy, Z ẩn hiện HUD. Test Runner PlayMode `F4DDriveSmokeTests` 3/3.

**Chưa kiểm**: rê chuột thật; xe có đoàn dolly phía sau; gương phải bị cột cabin và tay nắm che phần trong khi nhìn từ ghế lái trái (đúng hình học xe). Test Runner chỉ chạy `F4DDriveSmokeTests`.

**Ảnh hưởng Agent-Rules**: 03.

### 2026-11-01 · CB-4.3 (bổ sung 4) · Lên xuống xe, bảng điều khiển 3D, gương, pause, ẩn hiện HUD

**Đã làm**
- `DriveSession`: F lên / xuống xe (chỉ xuống khi đã dừng và gài phanh tay; dùng `FirstPersonController`, mặt đất `Ground` là BoxCollider ẩn), Esc tạm dừng (`timeScale` 0, Tiếp tục / Thoát), Z trượt bảng đồng hồ xuống / lên 0,35 s.
- `F4DCabinView` bám xe: cần số 4 nấc theo khe L D N R (đổi góc, ảnh hưởng cả LRN-T02), phanh tay, chìa, nguồn, đèn báo, đèn số L, kim dầu + nhiên liệu theo số liệu thật (`SetGauges`).
- `DashLcdView`: canvas thế giới đè lên `Dash_LCD_Screen`, cùng số liệu LCD trên HUD.
- 3 gương `PlanarMirror` trong prefab `F4D_Drive`: lấy mặt phẳng đã đo ở `F4D_Explore` vì mesh FBX không bật Read/Write.

**Cách test**: mở `Apron_F4D_Drive` ▸ Play: B, K, giữ K tới khi nổ, V về ghế lái: gương thấy cảnh sau xe; rê chuột nhìn xuống bảng đồng hồ: Q E đổi số, cần số và đèn số đổi theo, LCD hiện km/h + rpm. Z: HUD trượt xuống, Z lại trượt lên. Space, F: xuống xe; lại gần, F: lên xe. Esc: màn tạm dừng. Test Runner PlayMode `F4DDriveSmokeTests` 3/3.

**Chưa kiểm**: bấm phím thật cho F, Z, Esc (phím giả lập không vào khi Editor mất focus; đã gọi trực tiếp hàm tương ứng); góc cần số của T-02 chưa xem lại.

**Ảnh hưởng Agent-Rules**: 01 §4, 03.

### 2026-11-01 · CB-4.3 (bổ sung 3) · HUD dùng ảnh bảng đồng hồ F4D, icon đèn báo, minimap tròn

**Đã làm**: Nền `T_UI_Dash_Shell` + 12 icon `T_UI_Dash_*` trong `Art/Textures/UI/Dash`, sinh bằng `AGVS_Project/_tools/hud_dash/make_dash.js`. `DriveHud` chỉ đặt kim, chữ LCD, đèn báo lên nền. Đèn dây an toàn, đèn xe, lỗi phanh luôn tắt vì lái xe chưa có các hệ đó. Minimap tròn có quạt hướng nhìn theo camera, bắc lên trên (chữ B), mũi tên chỉ hướng xe.

**Cách test**: mở `Apron_F4D_Drive` ▸ Play: B, K: đèn dầu, sạc, xông, động cơ sáng; rê chuột: quạt trên minimap quay theo; M: bản đồ lớn, minimap ẩn. Test Runner PlayMode `F4DDriveSmokeTests`.

**Ảnh hưởng Agent-Rules**: 05 §1 (thư mục `UI/Dash`), 03.

### 2026-11-01 · CB-4.3 (bổ sung 2) · HUD theo bảng đồng hồ F4D, minimap, xoay chuột khi lái

**Đã làm**
- `DriveHud` dựng theo bảng đồng hồ F4D (M-095): xi-nhan + số L D N R trên cùng, đồng hồ nhiệt độ dầu hộp số bên trái, nhiên liệu bên phải, LCD giữa (V, giờ máy, km/h, rpm, km, N·m, kN), đèn báo hai bên. Bảng phím giữa mép trái; vùng, giới hạn, trạng thái động cơ góc trên trái.
- `DriveMap`: camera trực giao render vào texture cho minimap góc trên phải và bản đồ lớn. Phím mới: V đổi góc nhìn, M bản đồ, B nguồn chính.
- `DriveCamera`: chuột luôn nhìn quanh khi lái, ngừng 2 giây tự về sau xe, Alt hiện chuột.
- `TractorDriveModel` thêm quãng đường, giờ máy, nhiên liệu (tiêu hao minh hoạ).

**Quyết định**: Xi-nhan chưa nối điều khiển lái nên mũi tên để tắt.

**Cách test**: mở `Apron_F4D_Drive` ▸ Play: B, K, chờ đèn XÔNG tắt, giữ K tới khi nổ, Space, E, giữ W. Kim dầu lên dần, LCD hiện tốc độ và vòng tua. V đổi góc nhìn, rê chuột khi đang chạy, M mở bản đồ.

**Chưa kiểm**: rê chuột thật (giả lập chuột không vào được; đã kiểm hàm xoay khi xe chạy 12 km/h).

**Ảnh hưởng Agent-Rules**: 01 §4, 03.

### 2026-11-01 · CB-4.3 (bổ sung) · Động cơ, vòng tua, mô-men theo số, phuộc nhíp; chia thư mục Scenes/Apron

**Đã làm**
- Thư mục: `Scenes/Apron/TSN/` (cảnh chính), `TSN/Parts/` (cảnh con), `Drive/`, `Learn/`; Build Settings và builder theo đường dẫn mới, tên cảnh không đổi.
- `F4DPowertrain`: Cummins QSF 2.8 (43 kW @ 2.500 v/ph) → biến mô → hộp số OKAMURA: vòng tua, đường cong mô-men, hệ số biến mô, tỉ số truyền theo số, lực kéo, công suất, phanh động cơ, xe bò khi nhả ga, nhiệt độ nước + dầu hộp số.
- Số thấp L tỉ số lớn: cùng vòng tua lực kéo gấp ~2,25 lần D; xe đứng ga hết cơ ở stall 2.100 v/ph.
- `TractorController` nối `F4DCabinLogic` (B nguồn, K chìa, giữ K đề, đèn xông, khoá đề theo số N); `CabinAction.GearL`.
- `LeafSuspensionModel`: lò xo – giảm chấn cho thân treo (mọi nhóm trừ `Wheels`): phanh chúi đầu, ga ngóc đầu, cua nghiêng ra ngoài, nhún theo mặt đường, rung động cơ; camera ghế lái nhún theo.
- `TractorDriveModel`: lực kéo từ cụm động lực, bàn đạp ga đi dần, giới hạn bám đường cầu sau. HUD thêm vòng tua, mô-men, lực kéo, công suất, nhiệt độ, trạng thái động cơ.
- Test: `F4DPowertrainTests`, `LeafSuspensionModelTests`.

**Quyết định**: Có từ tài liệu xe: 43 kW @ 2.500, 3.700 kg, 27 km/h, 25 kN, số D / L / R / N, treo nhíp lá. Minh hoạ: đường cong mô-men, stall, hệ số biến mô 2,2, tỉ số truyền, nhiệt độ, thông số nhíp, giới hạn bám. Xe vào cảnh ở máy tắt, phải làm trình tự đầu ca.

**Cách test**: mở `Scenes/Apron/Drive/Apron_F4D_Drive` ▸ Play: B, K, chờ hết "đang xông máy", giữ K tới khi nổ, Space, E, giữ W: vòng tua lên ~2.100 rồi tăng theo tốc độ, tối đa 27 km/h. Giữ S: đầu xe chúi, thả ra nhún lại. Dừng, E lên L, giữ W: lực kéo lớn hơn, 12 km/h ở vòng tua cao. Đánh lái: thân nghiêng ra ngoài cua. Test Runner Run All.

**Ảnh hưởng Agent-Rules**: 01 §3, §4; 03.

### 2026-11-01 · CB-4.3 (phần 1) · Lái xe F4D trên sân đỗ TSN

**Đã làm**: Nhánh `/main/develop/CB-4.3-f4d-drive` từ develop cs:124.
- `AGVS.Vehicles`: `TractorDriveModel` (logic thuần: ga, phanh, số R / N / D / L, phanh tay, góc lái, mô hình xe đạp) và `TractorController` (cài `IDrivableVehicle`, đặt vận tốc cho Rigidbody, bánh + vô-lăng quay theo, sự kiện `Collided`). `F4DGear` thêm `L`.
- `AGVS.Training/Drive`: `DriveCamera` (C đổi bám sau xe / ghế lái / từ trên), `DriveHud` (tốc độ, số, phanh tay, giới hạn theo `ApronMap`, vùng, thông báo).
- Action map `Vehicle`: W ga, S phanh, A D lái, Q E đổi số, Space phanh tay, C camera.
- Menu **AGVS ▸ Lái xe ▸ Dựng cảnh lái thử F4D** (`DriveSceneBuilder`): prefab `Prefabs/Vehicles/F4D_Drive`, cảnh `Scenes/Apron/Drive/Apron_F4D_Drive` (+ Build Settings, `SceneNames.ApronF4DDrive`).
- Test: `TractorDriveModelTests` (EditMode), `F4DDriveSmokeTests` (PlayMode).

**Quyết định**: Dùng Rigidbody + mô hình xe đạp, không WheelCollider: dễ kiểm soát, đủ cho mức nguyên mẫu đào tạo. Sân đỗ phẳng nên khoá trục Y, không cần collider mặt đất. Tốc độ tối đa 27 km/h theo M-095; số L 12 km/h, số R 8 km/h, gia tốc, phanh là giá trị minh hoạ. `Apron_F4D_Drive` là cảnh dev, không đưa vào Main Menu vì SRS không có lái tự do. Xe vào cảnh ở số N, phanh tay gài, máy coi như đã nổ.

**Cách test**
1. AGVS ▸ Lái xe ▸ Dựng cảnh lái thử F4D, mở `Apron_F4D_Drive` ▸ Play.
2. Giữ W: xe không chạy. Space nhả phanh tay, E lên số D, giữ W: xe chạy, tối đa 27 km/h. A / D đánh lái, vô-lăng và bánh trước quay theo.
3. Đang chạy bấm Q về R: báo "Dừng hẳn xe trước khi đổi hướng." Giữ S dừng xe, về R, giữ W: xe lùi, tối đa 8 km/h.
4. C đổi camera. Vượt giới hạn vùng: số tốc độ chuyển đỏ. Lao vào rào chắn: xe dừng, báo va chạm.
5. Test Runner EditMode + PlayMode Run All.

**Đã kiểm**: EditMode 135/135; PlayMode 51/52, lỗi duy nhất `EquipmentExploreSmokeTests.Canh_tim_hieu_dolly…` ("không thấy Vehicle/Dolly"), cảnh `Dolly_Explore` không thuộc nhánh này. Lái bằng input code + chụp ảnh 3 camera.
**Chưa kiểm**: bấm phím thật, va chạm thật với rào chắn, kết quả AGVS ▸ Kiểm tra cấu trúc dự án.

**Ảnh hưởng Agent-Rules**: 01 §4 (Vehicles, Training/Drive, Editor), 03.

**Gợi ý cho người làm tiếp**: phần 2 nối dolly dùng `Hitch_Rear_Pin` và khoen dolly; vi phạm đọc `TractorController.Collided`, `ApronMap.SpeedLimitAt`; chưa có Esc thoát, đèn phanh / đèn lùi, âm thanh, đề máy.

### 2026-11-01 · ART-lvs-eq-02-dolly-v2 · Nâng cấp model 3D Dolly 5 feet (36.858 tam giác) & Container LD3 (878 tam giác)

**Đã làm**: Nhánh `/main/develop/ART-lvs-eq-02-dolly-v2` từ develop cs:122. Dựng lại hoàn toàn mô hình 3D `Dolly.fbx` (36.858 tam giác, tăng từ 7.492 tam giác bản v1) và `Container_LD3.fbx` (878 tam giác) bằng Blender 5.2.3 LTS Headless (`AGVS_Model_3D/Equipment/Dolly/02_Blender/build_dolly.py`):
- Giữ nguyên 100% quy ước đặt tên 39 object, pivot khớp xoay, vật liệu URP (`M_Dolly_*`, `M_ContainerLD3_*`), `localRotation == identity`, `localScale == 1` và toàn bộ kích thước bao theo giáo trình M-095 Phụ lục 2.
- Bổ sung chi tiết cơ khí thực tế: dầm chữ C chấn mép có bản mã tam giác & cụm bu-lông lục giác, vòng bi mâm xoay 16 răng chia độ + vú bơm mỡ, 12 con lăn mạ kẽm có rãnh vòng chặn & cổ bạc đạn hai đầu, lối đi dập nổi vân tôn nhám kim cương 3D, càng chữ A hộp thép kèm cam truyền động phanh đỗ & tấm đỡ chống chạm đất, bàn đạp khoá xoay có mặt nhám & lò xo xoắn ốc hồi vị, chốt chặn sau kèm xích 9 mắt đan vuông góc, ngàm phễu móc sau tự động có lò xo trụ, nhíp lá 3 tầng + cùm chữ U, bánh cao su đặc có rãnh gai & vành 5 bu-lông, tang trống phanh có gân tản nhiệt.
- Container LD3 (AKE): bổ sung vách nhôm dập sóng đứng, đinh tán khung sườn, 2 hốc càng nâng xe nâng dưới đáy và rèm bạt xếp nếp kèm khoá gài.
- Chạy `AGVS.Editor.EquipmentExploreBuilder.BuildDollyOverwriteNoPrompt` để cập nhật collider bộ phận trong cảnh `Dolly_Explore.unity`.

**Cách test**:
1. Mở cảnh `Assets/_AGVS/Scenes/Training/Dolly_Explore.unity` ▸ Play ▸ kiểm tra ở cả 2 chế độ Xem 360° và Khám phá tự do (12 bộ phận).
2. Test Runner ▸ EditMode ▸ chạy `AGVS.Tests.EquipmentModelTests` (5/5 bài kiểm thử kích thước, tên object, khớp nối F4D và Container LD3).

**Ảnh hưởng Agent-Rules**: 03.


### 2026-10-31 · FIX-unity-align-sdd · Unity khớp SDD: sessionId, điểm theo mức độ lỗi, tham chiếu Networking

**Đã làm**: Nhánh `/main/develop/FIX-unity-align-sdd` từ develop cs:120. (1) `TelemetryBatch.attemptId` → `sessionId` (`TelemetryBuffer.SessionId`), comment bỏ MongoDB, route `/sessions/{id}/telemetry`. (2) `StepEngine`: `MistakeSeverity` (Minor 5 / Major 10 / Critical 25 điểm trừ), `Mistake(message, severity = Minor)`, `Score` = 100 trừ theo từng lỗi, `Passed` = xong + điểm ≥ 80 + không có lỗi nghiêm trọng (BR-17, BR-29: mọi lượt đều chấm). Chữ UI/comment "điểm tham khảo / không trừ điểm" sửa lại. (3) `AGVS.Training.asmdef` thêm `AGVS.Networking`. (4) Test `StepEngineScoringTests`; `TelemetryBufferTests` đổi sang `sessionId`.
**Quyết định**: Mức trừ (5/10/25) và ngưỡng 80 là mặc định của client; điểm chính thức do Backend chấm theo bảng quy tắc của bài. Lỗi hiện có đều là Minor nên điểm bài T-02 không đổi.
**Cách test**: Test Runner ▸ EditMode ▸ Run All (có `StepEngineScoringTests`, `TelemetryBufferTests`); mở `Apron_T02` ▸ Play, làm sai 1 lần → kết quả 95 điểm.
**Chưa kiểm**: chưa chạy Test Runner (Unity MCP RunCommand lỗi), chưa Play; chưa nối API `/sessions/*` (Backend chưa có).
**Ảnh hưởng Agent-Rules**: 01 §4 (Training → Networking), 03.

### 2026-10-31 · FEAT-ui-zone-icons · Icon cho nút "Ngoại thất" / "Trong cabin" (F4D + F16D)

**Đã làm**: Thêm 2 icon nét trắng (bộ icon Design System) `T_UI_Icon_car_exterior` (xe nhìn từ ngoài) và `T_UI_Icon_cabin_dashboard` (táp-lô + vô-lăng) vào `Art/Textures/UI/Icons`, gom vào `UiIcons.asset`. Nút khu vực ở dải ảnh bộ phận (Xem 360°) hiện icon đứng trước chữ; nút rộng 120 → 166 px; icon đổi màu cùng chữ khi chọn (accent). `ExploreUI.UiVersion` 8 → 9; chạy menu **AGVS ▸ Tìm hiểu xe ▸ Cập nhật UI…** dựng lại 2 cảnh `F4D_Explore`, `F16D_Explore` (cần kéo / dolly không có cabin nên không đổi).
**Cách test**: mở `F4D_Explore` (và `F16D_Explore`) ▸ Play ▸ "Xem 360°": phía trên dải ảnh có 2 nút với icon; bấm sang "Trong cabin" → nút đó và icon chuyển màu cam, dải ảnh đổi sang bộ phận trong cabin.
**Chưa kiểm**: chưa chụp ảnh Play để xem căn chỉnh icon / chữ trong nút.
**Ảnh hưởng Agent-Rules**: không.

### 2026-10-31 · MAP-02 (2), MAP-04 (2), MAP-05 (xa), MAP-07 · Chi tiết mặt đất, xe nền, cảnh nền xa, hiệu năng

Nhà ga T1, ống lồng, tàu bay A320: **chờ model do Duy gửi** (hiện là khối thô `*_Placeholder` trong `Apron_TSN_Buildings`) — không nằm trong mục này.

**Đã làm**
- `ApronLayout` v4: `serviceVehicles` (xe nền), `autoDetails` + `detailSeed`. `Upgrade` thêm cho asset cũ.
- **MAP-02 phần 2** (`ApronDetails`, shader `AGVS/ApronStain`): vết dầu (dưới càng, động cơ, điểm chờ thiết bị, ô GSE), vết lốp (trước vạch dừng tàu bay, sau đuôi, 2 phía chỗ cắt), gờ viền bãi GSE + khu hành lý (chừa lối đường nối), nắp cống dọc đường công vụ + hai bên stand. Mỗi loại gộp 1 mesh; vết bẩn nhân màu nền nên theo ngày / đêm / ướt.
- **MAP-04 phần 2** (`ApronServiceVehicles`): 6 xe dựng bằng khối (xe thang, băng chuyền, xe nâng ULD, GPU, tra nhiên liệu, buýt sân đỗ) + F4D, dolly, cần kéo từ prefab có sẵn. Mỗi xe gộp theo vật liệu thành 1 renderer, LODGroup, collider hộp layer Obstacle, Static Batching. Đặt ở bãi GSE-A ô 6–10, GSE-B, quanh stand 10 / 11, khu hành lý. F16D chưa đặt (347k tam giác, cần bản LOD thấp).
- **MAP-05 phần xa** (`ApronScenery`, cảnh con `Apron_TSN_Scenery`): ~1.400 nhà dân phía bắc nhà ga gộp theo ô 200 m, nhà ga hàng hoá + nhà chứa máy bay thứ hai (khối), đường chân trời có đồi + dải toà nhà thành phố.
- **MAP-07**: `ApronQuality` (Low / Medium / High: cascade 1 / 2 / 3, khoảng cách bóng, hệ số LOD, tầm nhìn xa, mật độ đồ vật; phím P đổi thử, màn Cài đặt S-08 gọi `ApronQuality.Apply`), menu **AGVS ▸ Map ▸ Kiểm tra LOD**, test PlayMode `ApronPerfTests` ghi `AGVS_Material/Map_TSN/Perf_Report_Auto.md`. Thêm LODGroup cho cột đèn, đồ vật, đèn tín hiệu; Static Batching cho đồ vật, biển, xe.
- Test EditMode mới: mức chất lượng + mật độ, xe nền / bố cục.

**Quyết định**
- Xe phục vụ dựng bằng khối, chưa tìm model ngoài (tránh tải khi chưa duyệt); prefab `PF_Svc_*` thay được bất cứ lúc nào.
- Số đo trong Editor trên máy phát triển, **chưa** phải máy cấu hình thấp nhất — báo cáo ghi rõ CPU / GPU; cần đo lại trên máy đó bằng bản build.
- Occlusion Culling chưa bake: chờ model nhà ga thật (hiện là khối đặc, bake không có ý nghĩa).

**Cách test**
1. AGVS ▸ Map ▸ Dựng sân đỗ TSN → Console in số biển / đồ vật / nhà dân; AGVS ▸ Map ▸ Kiểm tra LOD → "mọi renderer > 1 m đều có LODGroup".
2. Play `Apron_TSN`: bay tới bãi GSE (phím 2) thấy xe F4D đỏ, GPU, xe tra nhiên liệu, băng chuyền; tới stand 10 thấy xe thang + băng chuyền + GPU; nhìn xuống đất dưới tàu bay thấy vết dầu + vết lốp; nhìn về phía bắc thấy dải thành phố ở chân trời.
3. Bấm P đổi mức chất lượng: Low bóng gần hơn, ít đồ vật hơn.
4. Test Runner EditMode Run All; PlayMode chạy `ApronPerfTests`.

**Ảnh hưởng Agent-Rules**: 01 §3 (cảnh con `_Scenery`), §4 (`ApronQuality`), 05 (shader vết bẩn, material xe).

**Gợi ý cho người làm tiếp**
- Khi có model nhà ga / ống lồng / tàu bay: thay `*_Placeholder`, đảm bảo có LODGroup, sau đó bake Occlusion Culling và đo lại.
- Gắn `ApronQuality.Apply` vào màn Cài đặt S-08 (#30).

### 2026-10-31 · MAP-04 (phần 1) · Biển báo, đồ vật, đèn tín hiệu sân đỗ TSN

**Đã làm**
- Dữ liệu trong `ApronLayout` (layoutVersion 3, `ApronLayoutDefaults.Upgrade` thêm cho asset cũ): `signs` (`SignDef`: loại, giá trị, vị trí, hướng người đọc, gắn tường) và `props` (`PropDef`: loại, vị trí, hướng, số lượng, khoảng cách).
- 11 loại biển (`SignKind`): giới hạn tốc độ 5 / 10 / 20 / 25 (F16D), STOP, nhường tàu bay, cấm vào, khu vực hạn chế, vùng an toàn, luồng khí phản lực, chỉ hướng (bãi GSE, khu hành lý, cổng ra vào), số stand (cột + gắn tường nhà ga). Mặc định 41 biển: 7 biển tốc độ 20, 10 / 5 / 25 ở các chỗ vào, 4 biển STOP + nhường tàu bay ở X1, 16 biển số stand, cảnh báo và chỉ hướng.
- `ApronSignAtlas` (Editor): một atlas `T_Sign_Atlas.png` 2048 (8 × 8 ô 256 px) vẽ bằng camera trực giao + TMP Be Vietnam Pro Bold. Chữ tiếng Việt kèm tiếng Anh. Số ô theo bố cục: thêm stand là có ô mới.
- `ApronSigns` (Editor): 1 prefab `Prefabs/Environment/Apron/PF_Apron_Sign` (cột + mặt biển + collider hộp, layer `Obstacle`, LODGroup, material GPU Instancing). Mỗi biển chỉ đổi mesh mặt biển (UV tới ô atlas), kích thước và chiều cao cột. Mesh mặt: đĩa (tốc độ, cấm vào), bát giác (STOP), hình chữ nhật (còn lại), có lưng biển.
- Đồ vật dùng prefab kho sẵn có (`coneSmall`, `coneLight`, `coneBucket`, `steelBarrier`, `pallet`…): thêm hộp collider theo kích thước model, layer `Obstacle`; prefab gốc không sửa.
- Đèn tín hiệu nhấp nháy ở chỗ cắt X1 (`ApronBlinker`: hai đèn hổ phách xen kẽ 1 s, đổi phát sáng bằng MaterialPropertyBlock, không dùng Light).
- Cảnh con mới `Apron_TSN_Props` (thêm vào `ApronSceneSet` và Build Settings).
- Test `Bien_bao_TSN_du_bo_va_dat_ngoai_mat_duong_xe_chay`.

**Quyết định**
- Atlas 2048 thay vì 1024 như issue: 22 mặt biển × 256 px mới đọc rõ chữ ở 20–30 m (ô 128 px bị nhoè).
- Prefab chung, biển khác nhau chỉ khác mesh + UV: mọi biển cùng 1 material nên gộp batch.
- Xe chưa có (`MAP-06` ánh sáng đã có) nên biển ban đêm chỉ được đèn pha chiếu; chưa làm phản quang riêng cho biển.

**Chưa làm (MAP-04 phần 2)**
- Model còn thiếu: xe thang, băng chuyền hành lý, xe nâng ULD, GPU, xe tra nhiên liệu, xe buýt, ống lồng chi tiết (hiện chỉ khối thô ở `Apron_TSN_Buildings`). Cần tìm CC0 / CC-BY hoặc dựng bằng ProBuilder và ghi vào `SOURCES.md`.
- Xe F4D / F16D / dolly / cần kéo đỗ nền ở bãi GSE.

**Cách test**
1. AGVS ▸ Map ▸ Dựng sân đỗ TSN. Console in "Biển báo: 41 biển, … ô atlas, … đồ vật".
2. Mở `Apron_TSN` ▸ Play, bay tới X1 (60, 3, 175) nhìn về +Z: biển STOP đỏ + nhường tàu bay bên phải, đèn vàng nhấp nháy.
3. Đứng trên đường công vụ (200, 2, 238) nhìn về +X: biển 20 km/h bên phải.
4. Nhìn về nhà ga từ stand 12: biển "STAND 12" trên cột và trên tường.
5. Bấm N (đêm): biển đọc được dưới đèn pha.
6. Test Runner EditMode Run All.

**Ảnh hưởng Agent-Rules**: 01 §3 (cảnh con `_Props`, thư mục `Prefabs/Environment/Apron`), 05 (atlas biển, `M_Apron_Sign`).

**Gợi ý cho người làm tiếp**
- Danh sách chữ trên biển ở `ApronSignAtlas.Draw`; Duy duyệt rồi sửa tại đó (xoá `T_Sign_Atlas.png` hoặc đổi hậu tố `#v` để vẽ lại).
- Thêm biển: thêm dòng trong `signs` của asset bố cục rồi dựng lại, không cần code.

### 2026-10-29 · MAP-06 · Ánh sáng sân đỗ TSN: ngày / đêm, sương mù, đèn pha

**Đã làm**
- Cảnh con mới `Apron_TSN_Lighting` (dựng bằng `Editor/Apron/ApronLightingBuilder`):
  - Mặt trời realtime, bầu trời `M_Apron_Sky` (Skybox/Procedural).
  - 2 Volume `VP_Apron_Day` / `VP_Apron_Night`: ACES, Color Adjustments, Bloom, Vignette, White Balance.
  - Cột đèn pha 28 m: dãy trước nhà ga, bãi GSE, chỗ cắt X1, ven đường công vụ mỗi 90 m. Spot realtime, không bóng.
  - Đèn mép đường lăn màu xanh, gộp 1 mesh phát sáng (không phải Light).
  - Reflection Probe realtime, chỉ render lại khi đổi ngày / đêm.
- `AGVS.Scenarios.Apron.ApronLighting`:
  - `SetTimeOfDay(Day|Night)` và `SetFog(tầm nhìn m)`, chuyển dần trong 1 s.
  - Preset Ngày / Đêm chỉnh trên Inspector.
  - Sương mù exp², mật độ = 1,73 / tầm nhìn.
- `ApronFlyCamera`: phím thử N (ngày / đêm), F (sương mù tắt → 1000 m → 200 m), R (ướt).

**Quyết định**
- Không bake lightmap: đổi ngày / đêm tức thì, không phải bake lại khi sửa bố cục.
- Đèn pha không đổ bóng để giữ chi phí Forward+ thấp.
- Cường độ đèn pha 1500, tầm 120 m. Giá trị 9 ban đầu không đủ sáng vì cường độ giảm theo 1/d² từ độ cao 28 m.

**Cách test**
1. AGVS ▸ Map ▸ Dựng sân đỗ TSN.
2. Mở `Apron_TSN` ▸ Play ▸ bấm N: trời tối, sân đỗ trước nhà ga, bãi GSE, X1 và đường công vụ được đèn pha chiếu sáng, đèn mép đường lăn xanh.
3. Bấm F hai lần: sương mù dày; bấm R: mặt đường ướt; bấm N: về ngày.
4. Test Runner EditMode Run All.

**Ảnh hưởng Agent-Rules**: 01 §3 (cảnh con `_Lighting`), 05 (vật liệu, Volume sân đỗ).

**Gợi ý cho người làm tiếp**
- Kịch bản gọi `ApronLighting.SetTimeOfDay` ở đầu phiên và `SetFog` theo từng stage (#39).
- Đèn xe (#10) sẽ làm vạch sơn phản quang.

### 2026-10-29 · MAP-03 · Vạch sơn mặt đất sân đỗ TSN

**Đã làm**
- Dữ liệu vạch trong `ApronLayout`:
  - `autoMarkings`, `speedTextSpacing`.
  - `parkingRows`: dãy ô đỗ có đánh số.
  - `markings`: vạch thêm tay, kiểu liền / đứt / đôi / đỏ–trắng xen kẽ, khép kín được.
  - `paintTexts`: chữ sơn, có nền đen tuỳ chọn.
  - `layoutVersion` và `ApronLayoutDefaults.Upgrade`: nâng asset cũ, chỉ thêm phần mới. Bản v2 thêm 2 dãy ô đỗ GSE-A (10 ô 4,5 × 10 m) và GSE-B (6 ô 5 × 14 m), dời điểm xuất phát vào giữa ô.
- Shader `AGVS/ApronPaint`:
  - Sơn mòn theo nhiễu (alpha clip), không cần texture riêng cho từng vạch.
  - Chữ sơn dùng mặt nạ.
  - Ướt theo `_AGVS_Wetness`.
  - Phản quang khi đèn xe chiếu (đèn phụ).
  - Vẽ đè bằng Offset để không nhấp nháy.
- `Editor/Apron/ApronMarkings`: sinh vạch theo ICAO Annex 14 §5.2.
  - Đường công vụ: vạch mép trắng, vạch giữa nét đứt 3/3 m, chữ tốc độ "20" cho mỗi chiều.
  - Đường lăn: tim vàng; đường lăn chính có mép vàng đôi.
  - Đường cất hạ cánh: tim trắng nét đứt 30/20 m, mép trắng.
  - Chỗ cắt X1: vạch dừng đôi trắng 0,3 m + chữ STOP ở cả hai phía.
  - Mỗi stand: vạch dẫn vàng cong R 25 m từ tim đường lăn, vạch dừng mũi + chữ "A320", số stand vàng trên nền đen, viền ERA đỏ–trắng 0,2 m, ô chờ 7,5 m, mốc càng mũi.
  - PB-01: vàng nét đứt + vạch giới hạn đẩy.
  - Ô đỗ GSE có số.
  - Mỗi màu gộp 1 mesh; mỗi chữ 1 mesh + 1 material.
- `PaintTextBaker`: bake chữ bằng TMP Be Vietnam Pro Bold → `Art/Textures/Apron/Paint/T_Paint_*`. Chữ kéo dài 2,5 lần theo hướng lái.
- Bỏ vạch tạm của MAP-01. Xoá 33 mesh `Line_*` và 10 material khối thô không còn dùng.

**Quyết định**
- Dùng mesh mỏng thay cho nhiều URP Decal Projector: vài draw call cho cả sân, không cần bật Decal renderer feature, đọc độ ướt cùng mặt đường.
- Vạch được sinh lại từ dữ liệu, nên đổi bố cục là vạch đi theo, không vẽ tay.

**Cách test**
1. AGVS ▸ Map ▸ Dựng sân đỗ TSN. Console in "Vạch sơn: … đoạn vạch, … chữ".
2. Bay camera tới:
   - chỗ cắt X1 từ phía bãi GSE: thấy chữ STOP đọc xuôi và vạch dừng đôi;
   - stand 13 / 14: vạch dẫn cong, số stand trên nền đen, viền ERA đỏ–trắng, chữ A320 ở vạch dừng;
   - bãi GSE: ô số 1–10 và 11–16, đầu ô mở về phía lối đi.
3. Thêm 1 dòng `markings` trên asset (vd. 2 điểm, Yellow, Dashed), dựng lại → vạch mới xuất hiện.
4. Kéo Weather ▸ Wetness = 1 → vạch bóng lên, hơi tối.
5. Test Runner EditMode Run All: 112/112.

**Ảnh hưởng Agent-Rules**: 05 §1, §2 (shader `AGVS/ApronPaint`, vật liệu và texture sân đỗ).

**Gợi ý cho người làm tiếp**
- Thêm "GIVE WAY" / mũi tên làn nếu giáo trình yêu cầu.
- Trigger chấm điểm ở vạch dừng đã có trong vùng `CrossingStop` / `WaitPoint` (MAP-01).
- Phản quang chỉ thấy rõ khi có đèn xe (MAP-06 / #10).

### 2026-10-29 · MAP-02 (phần 1) · Vật liệu mặt đất sân đỗ + mặt ướt

**Đã làm**
- Texture CC0 từ ambientCG, bản 2K. Nguồn ghi ở `Art/Textures/Apron/SOURCES.md`.
  - Concrete034: bê tông sân đỗ, bãi thiết bị, khu hành lý.
  - Concrete042A: lớp bẩn trộn lên bê tông.
  - Asphalt026C: đường công vụ.
  - Asphalt031: đường lăn, đường cất hạ cánh.
  - Grass004: cỏ.
  - Chỉ giữ Color / NormalGL / Roughness / AO.
- Shader `AGVS/ApronSurface` (`Art/Shaders/Apron`, HLSL URP PBR):
  - Phá lặp: trộn lớp mẫu xoay 37° theo nhiễu.
  - Biến thể màu ở tầng lớn, lớp bẩn theo mặt nạ nhiễu.
  - Khe tấm bê tông kẻ bằng toán, kích thước tấm và bề rộng khe chỉnh trên material; mỗi tấm hơi lệch màu nhau.
  - Ướt theo biến toàn cục `_AGVS_Wetness` / `_AGVS_Puddles`: tối màu, bóng hơn, vũng nước phẳng.
  - Có pass DepthNormals và nhận decal DBuffer, chuẩn bị cho vạch sơn MAP-03.
- `ApronSurfaceMaterials` (Editor):
  - Import texture theo 05 §4: 2048, nén HQ, aniso 8, normal map, map tuyến tính.
  - Tạo 7 material `Art/Materials/Apron/M_Apron_{Concrete,GsePark,Baggage,Asphalt,Taxiway,Runway,Grass}`.
  - Menu **AGVS ▸ Map ▸ Đặt lại vật liệu mặt đất về mặc định**.
- `AGVS.Scenarios.Apron.ApronWeather`:
  - Thanh trượt độ ướt / vũng nước, chạy được cả trong Editor.
  - `Set(wet, puddles, immediate)` cho task thời tiết #39, chuyển dần khi đang chạy.
  - Đặt sẵn trong `Apron_TSN`.
- Builder sân đỗ dùng material mới cho mặt đất. Nhà ga và tàu bay vẫn là khối thô.

**Quyết định**
- Viết shader HLSL thay cho Shader Graph: kiểm soát được mọi biến thể, bản diff đọc được trên UVC.
- UV của mesh tính theo mét nên `_Tiling` = số lần lặp mỗi mét.
- Builder chỉ đặt giá trị cho material mới tạo. Chỉnh tay trên material được giữ khi dựng lại; muốn về mặc định thì dùng menu đặt lại.

**Cách test**
1. Mở `Scenes/Apron/TSN/Apron_TSN` (4 cảnh) → chọn `[Generated]/Weather`.
2. Kéo thanh Wetness lên 1, Puddles lên 0,8: mặt đường tối lại, bóng lên, có vũng phản chiếu bầu trời. Kéo về 0: khô như cũ.
3. Đặt camera ở cao 2 m trên đường công vụ: không thấy texture lặp ô vuông. Bê tông có khe tấm 5 m và mảng bẩn.
4. Test Runner EditMode Run All: 112/112.

**Ảnh hưởng Agent-Rules**: 05 (shader `AGVS/ApronSurface`, texture `Textures/Apron`) — ghi bổ sung khi xong MAP-02.

**Gợi ý cho người làm tiếp**
- MAP-02 phần 2: decal vết dầu / vết lốp ở stand, mép đường, gờ, nắp cống, chia ô 100 m.
- Ánh sáng và tonemapping (MAP-06) sẽ làm màu bê tông bớt chói.

### 2026-10-29 · MAP-01 · Sân đỗ TSN: bố cục dữ liệu, vùng hoạt động, khối thô

**Đã làm**
- `AGVS.Scenarios.Apron` (mới):
  - `ApronLayout`: ScriptableObject, là nguồn duy nhất của bản đồ. Chứa stand, đường (công vụ / nối / đường lăn / đường cất hạ cánh), vùng mặt bằng, chỗ cắt, điểm, tuyến, kích thước tàu bay, kèm `Validate()`.
  - `ApronGeometry`: logic thuần cho điểm trong đa giác, dải đường, ERA, điểm chờ 7,5 m, càng mũi.
  - `ApronZone`: vùng đa giác, không dùng collider; có ưu tiên khi các vùng chồng nhau.
  - `ApronMarker`, `ApronRoute`.
  - `ApronMap`: tra theo id, `ZonesAt`, `SpeedLimitAt`, `GoverningZoneAt`.
  - `ApronSceneSet`: nạp cộng dồn các cảnh con.
  - `ApronFlyCamera`: camera bay xem bản đồ (giữ chuột phải + WASD, phím 1–4 tới các góc chụp).
- Menu **AGVS ▸ Map ▸ Dựng sân đỗ TSN** (`Editor/Apron/ApronSceneBuilder`) dựng `Scenes/Apron/TSN/`:
  - `Apron_TSN`: mặt trời, camera bay, nạp cảnh con.
  - `Apron_TSN_Logic`: 25 vùng, 33 điểm, 3 tuyến.
  - `Apron_TSN_Ground`: cỏ, bê tông, đường; vạch tạm (tim đường, vạch dừng X1, vạch dẫn và vạch dừng stand, viền ERA).
  - `Apron_TSN_Buildings`: tàu bay A320 khối đúng kích thước thật, nhà ga, ống lồng, đài kiểm soát, hangar.
  - Mesh sinh ra lưu vào `Art/Models/Apron/Generated`; material khối thô ở `Art/Materials/Apron/Blockout`.
  - Thêm 7 layer va chạm vào TagManager. Thêm 4 cảnh vào Build Settings.
- Bố cục ban đầu `ApronLayoutDefaults` (asset `ScriptableObjects/Config/Apron/AL_TSN_T1`): 8 stand (10–17, 12/13 có ống lồng, 14 để trống), đường công vụ 12 m sau đuôi tàu, đường lăn 23 m, chỗ cắt X1, bãi GSE, khu hành lý, đường lăn chính, đường cất hạ cánh 25L ở xa.
- Tài liệu `AGVS_Material/Map_TSN/Map_TSN_Zones.md` + `.png` (ảnh sinh từ dữ liệu vùng).
- Test `ApronLayoutTests` (EditMode, 5 test).

**Quyết định**
- Vùng logic dùng đa giác + tra bằng code, không dùng trigger collider, vì MeshCollider trigger bắt buộc phải lồi.
- Khi các vùng chồng nhau, vùng **ưu tiên cao nhất** quyết định (đường công vụ thắng nền bê tông; đường nối thắng đường lăn ở chỗ cắt). Ngoài mọi vùng thì tính là cấm vào.
- Số đo bố cục là **prototype**, cần đối chiếu ảnh vệ tinh / AIP. Chỉnh trên asset, không chỉnh trong cảnh.

**Cách test**
1. AGVS ▸ Map ▸ Dựng sân đỗ TSN → mở 4 cảnh trong `Scenes/Apron/TSN`.
2. Scene view: thấy các vùng màu (Gizmos) và tên điểm. Sửa `stands[4].occupied = true` trên asset, dựng lại → stand 14 có tàu bay.
3. Mở `Apron_TSN` ▸ Play. Giữ chuột phải để nhìn, WASD / Q E để bay, phím 1–4 tới các góc chụp có sẵn.
4. Test Runner EditMode Run All.

**Ảnh hưởng Agent-Rules**: 01 §3 (Scenes/Apron/TSN), §4 (Scenarios/Apron, Editor/Apron, quy tắc sân đỗ và layer).

**Gợi ý cho người làm tiếp**
- MAP-02 thay material khối thô bằng material thật. Mesh đã có UV theo mét nên texture lặp đúng tỉ lệ.
- MAP-03 thay vạch tạm bằng decal.
- Kịch bản lấy vùng / điểm / tuyến qua `ApronMap.Current`.
### 2026-10-30 · merge LVS-ANIM-F16D-01 → /main/develop · Đầu ca / Cuối ca F16D, giữ UI develop (Thái Minh Hoàng)

**Đã làm**: Theo [Merge] của Thái Minh Hoàng ("lấy UI mới hết, đừng đè UI cũ"): merge `/main/develop` cs:96 vào nhánh
`FEAT-lvs-anim-f16d-01-nguon-dien` trước (cs:97), rồi đưa nhánh vào `/main/develop`. UI: mọi file UI chỉ develop sửa → giữ bản develop;
cảnh `F16D_Explore` lấy bản develop rồi chạy lại AGVS ▸ Tìm hiểu xe F16D (gắn công tắc cắt mát + 2 demo) — UI trong cảnh trước / sau
so 819 node, 0 khác biệt. Xung đột: nhánh đổi đuôi dòng sang CRLF → chuẩn hoá LF, ghép 3 chiều (catalog, PartDemo, PartDemoPlayer tự
ghép); `F16DExploreBuilder` giữ cả `PrepareVehicle` (cắt mát) + `AddDoors` (cửa cabin); 01 / 03 lấy develop + thêm phần của nhánh;
`F16DExploreCatalog.Power.cs` bỏ hằng `Edm`, `Illustrative` trùng với `.Lights.cs`. `F16DPartDemoSmokeTests`: thêm cat_mat, khoa_dien;
`Timeout` 420 s (demo liên quan chạy ở 6 bộ phận nên vượt 180 s mặc định).
**Cách test**: như mục LVS-ANIM-F16D-01 (27/10) + mở `F16D_Explore` thấy UI develop (thẻ 2 nút, tab có icon, cửa cabin). Test Runner
EditMode 109/109, PlayMode 50/50 (batchmode); AGVS ▸ Kiểm tra cấu trúc dự án hợp lệ.
**Gợi ý cho người làm tiếp**: `F16DEngineBayDemoTests` ("lọc gió sáng") chập chờn 1/5 lần khi chạy batchmode — đo emission nháy theo
khung hình; nên đo cực đại trong cả bước thay vì theo khung hình.

### 2026-10-30 · FEAT-ui-ds-v8 (bổ sung) · Vệt sáng đèn pha/cốt, đèn F16D tắt đèn xưởng như F4D, cửa F16D mở có hoạt cảnh, thẻ 2 nút, tab chế độ có icon (Thái Minh Hoàng)

**Đã làm**: Làm tiếp trong workspace `FEAT-ui-ds-v8` (chưa check-in).
(1) **Vệt sáng đèn nhìn thấy** (hình 1): shader `Art/Shaders/Training/LightBeam` (cộng sáng, mờ mép theo góc nhìn, nhạt dần theo
chiều dài, mềm chỗ cắt sàn bằng depth) + `LightBeamCone` (Training: dựng nón theo góc / tầm Spot cùng object, sáng / tắt theo Light).
Gắn vào prefab demo `PF_VFX_HeadlightBeam` (F4D), `PF_VFX_F16D_LowBeam_*` (cốt — nón ngắn, chúc xuống) và `PF_VFX_F16D_HighBeam_*`
(pha — nón dài, hẹp), material `Art/VFX/Training/M_VFX_LightBeam`; đèn cốt F4D ở Khám phá tự do (`F4DVehicleState`) tự thêm lúc chạy.
(2) **Ánh sáng F16D như F4D**: demo đèn F16D trước đây không tắt đèn nhà xưởng (đèn F16D bật bằng `MotionAction.Lamp` = màu gốc, bị
`PartDemoPlayer.LightsLamp` bỏ cùng đèn báo đồng hồ) → giờ chỉ bỏ `Dash_*`. Bước có chùm Spot (`CastsBeam`) tính lại 5 giây tối từ đầu
bước để phòng còn tối suốt lúc đèn chiếu (F4D + F16D). (3) **Cửa cabin F16D**: `CabinDoors` (Training) + `F16DCabinDoors` (Editor, gắn
qua `VehicleExploreSpec.AddDoors`): `door R` / `door L` (+ khung kính cửa L nằm ngoài nhóm trong FBX) quay quanh bản lề sau 75°, mép
trước ra ngoài thân xe. Khám phá tự do bấm F: camera đi từ chỗ đứng tới trước cửa gần nhất → cửa mở → camera qua khe cửa vào ghế →
cửa đóng; F lần nữa: cửa mở → camera ra đứng trước cửa → cửa đóng (không còn màn tối; xe không có cửa vẫn như cũ).
`ExploreController.ToggleSeatLikeKey()` cho test. (4) **Thẻ bộ phận**: nút "Xem chi tiết" tách thành **Thông tin** (R) + **Xem hoạt
động** (chỉ khi bộ phận có demo, mở thẳng tab Xem hoạt động; không có demo thì nút Thông tin kín bề ngang). (5) **Tab chế độ** thanh trên
có icon (`move` / `rotate-360`): đang chọn icon + chữ, chế độ kia chỉ icon, co / giãn có tween, cặp tab luôn căn giữa. (6) **Căn giữa
UI F16D như F4D** (hình 4): chép 2 chỉnh tay của Hoàng ở cảnh F4D vào code để mọi cảnh giống nhau — cột nút Tạm dừng dời phải 80 px
(x −280 → −200), thanh trên dùng biểu tượng `T_AGVS_Icon` + chữ `T_AGVS_Wordmark_White` (`ExploreUI.SetBrandMarks`).
`ExploreUI.UiVersion` = 8. Menu mới **AGVS ▸ Tìm hiểu xe ▸ Cập nhật UI, vệt sáng đèn, cửa cabin (F4D + F16D)** (`ExploreSceneRefresh`):
dựng lại UI 2 cảnh + nâng prefab đèn + gắn lại cửa, không chạy lại builder. Đã chạy: `F4D_Explore`, `F16D_Explore` lưu lại.
**Cách test**: mở `F16D_Explore` ▸ Play ▸ Khám phá tự do: thanh trên "✥ Khám phá tự do" có chữ, bên cạnh chỉ icon 360°; tới cửa trái
cabin, nhìn cửa ▸ F → camera đi tới trước cửa, cửa mở ra phía sau xe, camera vào ghế lái, cửa đóng; F → cửa mở, camera ra đứng
trước cửa, cửa đóng. Tab ▸ Xem 360° (tab đổi: 360° có chữ, Khám phá chỉ icon) ▸ bấm "Cụm đèn trước": chân thẻ 2 nút Thông tin / Xem
hoạt động; bấm Xem hoạt động → bảng chi tiết mở ở tab Xem hoạt động; bấm bộ phận không có demo (Cabin lái) → chỉ nút Thông tin. Chạy
"Đèn dừng đỗ & đèn cốt": từ bước đèn sáng phòng tối còn 20 %, bước đèn cốt thấy 2 vệt sáng ngắn chúc xuống sàn; "Đèn pha": 2 vệt dài
xa. Esc: cột nút Tạm dừng nằm giữa màn hình. Mở `F4D_Explore`: "Bật đèn pha" có vệt sáng; ngồi ghế lái K, L L (cốt) → ra ngoài
thấy vệt sáng. Test Runner EditMode 109/109, PlayMode 49/49.
**Ảnh hưởng Agent-Rules**: 01 §4 (Training: LightBeamCone, CabinDoors; Editor: F16DCabinDoors, ExploreSceneRefresh); 05 §1–2 (shader
LightBeam, M_VFX_LightBeam).
**Gợi ý cho người làm tiếp**: cảnh cần kéo / dolly chưa dựng lại UI (tự dựng lúc chạy, chưa có logo mới — chạy menu dựng cảnh của chúng).
Góc mở cửa 75°, độ sáng vệt (Strength) là giá trị minh hoạ. Collider bộ phận "Cửa cabin" đứng yên khi cửa mở (chỉ mesh quay).

### 2026-10-29 · FEAT-ui-ds-v8 · Áp tiếp Design System v8: làm mờ nền, mục menu icon, chip "Đã khám phá", bước demo (Thái Minh Hoàng)

**Đã làm**: Nhánh `/main/develop/FEAT-ui-ds-v8` từ develop cs:89. Soát UI so với Design System AGVS v8 rồi áp phần còn thiếu:
(1) **Làm mờ nền** sau hộp thoại Main Menu (Tham gia lớp, Cài đặt, Thoát), màn Tạm dừng và bảng Xem chi tiết: `UiBackdropBlur` gắn vào
scrim, bật một Volume toàn cục Depth of Field Bokeh (weight theo alpha scrim; canvas Overlay nên chữ không mờ), scrim nhạt hơn
(0,72 / 0,84 → 0,55 / 0,6). `AGVS.Training` tham chiếu thêm URP Core + Universal Runtime. (2) **Mục menu chính** (MenuItem v8):
icon 45 px trong vòng 60 px, bỏ số thứ tự và dòng phụ; dòng giải thích thành tooltip bên phải, hiện khi rê chuột / chọn bằng phím;
đang chọn: vòng đặc cam, icon on-accent; Thoát đỏ, không số. (3) **Chip "Đã khám phá x/35"** trên 2 thẻ S-02 (icon mắt, xám / cam /
xanh theo tiến độ): `ExploreProgressStore` lưu id bộ phận đã xem theo máy (PlayerPrefs `agvs.explore.<xe>`), cảnh tìm hiểu xe khôi phục
khi vào lại. (4) **Danh sách bước "Xem hoạt động"** (StepList v8): vòng tròn chứa icon trạng thái (xong = check xanh, đang chạy =
play cam, sắp tới = chấm), số bước nằm bên phải vòng. (5) `UiFactory.IconTile`: icon 64 % ô (46 → 29 px). `ExploreUI.UiVersion` = 6
(cảnh F16D / cần kéo / dolly tự dựng lại UI lúc chạy). Dựng lại `F4D_Explore`, `MainMenu`.
**Cách test**: mở `MainMenu` ▸ Play: cột trái icon to trong vòng, không số; rê chuột / ↑↓ → mục chọn có vòng cam + tooltip bên phải;
Thoát → hộp thoại, cảnh 3D phía sau nhoè. Tìm hiểu phương tiện → mỗi thẻ có chip "Đã khám phá 0/35". Mở `F4D_Explore` ▸ Xem 360°,
bấm vài bộ phận, về Main Menu ▸ S-02: chip F4D đổi số (cam). Trong `F4D_Explore` chạy một demo: danh sách bước trái có icon trong
vòng, số 01… bên phải; Esc → Tạm dừng, xe phía sau nhoè; R (Xem chi tiết) cũng nhoè nền. Test Runner EditMode 109/109, PlayMode 49/49 (thêm
`ExploreProgressStoreTests`); AGVS ▸ Kiểm tra cấu trúc dự án hợp lệ.
**Ảnh hưởng Agent-Rules**: 01 §4 (Training → URP; UiBackdropBlur, ExploreProgressStore).
**Gợi ý cho người làm tiếp**: camera tắt hậu kỳ thì chỉ còn scrim tối. Chưa áp: hàng icon điều hướng trên màn Tạm dừng, vòng cung màn
chọn chế độ (mockup v5), số bước trong `LearnUI` (T-02).
**Bổ sung (Thái Minh Hoàng)**: màn Tạm dừng — nút hẹp 360 px (cắt phần thừa bên phải, giữ mép trái), bỏ dòng chữ xám dưới tên;
chỉ dẫn thành tooltip bên phải nút như Main Menu (`UiHoverTip`: hiện khi rê chuột / chọn bằng phím, mờ dần theo thời gian thực).
`ExploreUI.UiVersion` = 7. Ảnh chữ AGVS riêng (không icon, không dòng phụ) cắt từ logo: `Art/Textures/UI/T_AGVS_Wordmark_White`, `T_AGVS_Wordmark_FullColor` (Sprite, Max 1024 như logo; bản gốc 4642 × 950 ở `Logo/05_AGVS_Wordmark_*`).

### 2026-10-29 · FEAT-lvs-f4d-den-chia-khoa-zoom (bổ sung) · Tắt đèn trần khi demo đèn: phòng còn 20 % thay vì tối đen

**Đã làm**: Thái Minh Hoàng báo lúc demo đèn tắt đèn trần thì phòng quá tối, không thấy xe. `RoomLights`: bỏ `AmbientDark` (12 %),
thêm `DarkLevel = 0.2` — trong 5 s tắt đèn trần, mọi Light của `Environment` và ambient + phản chiếu cùng hạ còn 20 % (trước: Light
về 0, ambient 12 %); thời gian hạ / bật dần giữ 0,4 s / 0,8 s. `Level` giờ đi từ 1 xuống 0,2. Test `F4DBeaconFlashTests`,
`F4DLightDemoTests` đổi theo (mức thấp nhất = `DarkLevel`, thời gian tối vẫn ≈ 5 s).
**Cách test**: mở `F4D_Explore` ▸ Play ▸ Xem 360° ▸ đèn nhận biết ▸ Xem hoạt động: phòng tối đi nhưng vẫn thấy rõ thân xe, cọc tiêu,
kệ; đèn nhận biết chớp vàng nổi rõ; ~5 s sau sáng lại. Test Runner PlayMode `F4DBeaconFlashTests` + `F4DLightDemoTests` 6/6, EditMode 106/106.
**Ảnh hưởng Agent-Rules**: không.

### 2026-10-29 · FIX-lvs-anim-f16d-06-can-xi-nhan · Camera phụ PiP cận cảnh đuôi xe, sửa kẹt đèn xi-nhan và nhấc bình cứu hoả

**Đã làm**:
- Khắc phục các phản hồi kiểm thử trên xe F16D:
  1. Camera phụ PiP (`DemoInsetCamera`): thêm tính năng khung nhìn phụ `DemoStep.Inset(...)` trong `PartDemo.cs`, `ExploreUI.Demo.cs` và `ExploreController.cs` (RenderTexture 896x504, FOV 32°). Đặt vị trí `CamRearClose` cận cảnh đít xe `(0, 0.75, -4.60)` nhìn thẳng vào `(0, 0.62, -2.78)` cho các bước xi-nhan trái, xi-nhan phải, khẩn nguy: khung hình vừa khít đít xe và hai cụm đèn hậu / xi-nhan 2 bên để quan sát đồng thời cả đầu xe và đuôi xe.
  2. Sửa lỗi kẹt sáng đèn xi-nhan trái khi chuyển nấc sang xi-nhan phải: trong `PartDemoPlayer.ApplyEmission`, sửa điều kiện kết thúc chu kỳ nháy `cycles < total - 1e-4f && MotionMath.BlinkOn(cycles)` để tránh kết thúc đúng frame nguyên beat bị giữ sáng ON.
  3. Sửa animation bình cứu hoả F16D (`Equip_FireExtinguisher`): nhấc thẳng đứng lên theo trục `+Y` (0,50 m) thoát khỏi miệng lồng chứa màu đỏ thay vì kéo ngang đâm xuyên lồng; đổi hướng xoay vòi `+60°` hướng ra ngoài tránh đâm xuyên thân bình.
  4. Cập nhật test `F16DLightDemoTests` (kiểm tra góc quay cụm cần `Dash_ColumnLevers`) và `F16DSafetyDemoTests` (hành trình nhấc bình 0,50 m).
  5. Nạp lại nội dung và cấu trúc cảnh `F16D_Explore.unity` bằng builder, ghép với `/main/develop` cs:87 (`FEAT-ui-glass-v5`).

**Cách test**:
1. Mở cảnh `Assets/_AGVS/Scenes/Training/F16D_Explore.unity`, bấm Play.
2. Chọn "Công tắc trên trục lái" (F16D-030), bấm R mở Xem hoạt động, chạy "Xi-nhan trái / phải (cần trên trụ lái)".
   - Bước 2: Cam chính chiếu đầu xe bên trái chớp, cam phụ PiP góc trên phải chiếu cận cảnh đít xe thấy xi-nhan sau trái chớp.
   - Bước 4: Xi-nhan phải chớp, xi-nhan trái tắt hoàn toàn (không còn kẹt sáng).
3. Chọn "Bình cứu hoả" (F16D-033), chạy "Dùng bình cứu hoả": bình nhấc thẳng đứng lên khỏi lồng đỏ, vòi xoay ra ngoài không xuyên thân bình.
4. Test Runner: EditMode qua; PlayMode qua (`F16DLightDemoTests` 7/7, `F16DSafetyDemoTests` 3/3, `F16DPartDemoSmokeTests` 3/3).

**Kết quả mong đợi**:
- Demo chạy mượt, cam phụ hiển thị rõ đít xe và đèn xi-nhan, không lỗi animation xuyên vật thể hay kẹt trạng thái đèn.
- Test: Toàn bộ test F16D PlayMode và EditMode đều Passed.

**Ảnh hưởng Agent-Rules**: Không.

### 2026-10-29 · FEAT-ui-glass-v5 · Áp UI mockup v5 + Design System v8 (Thái Minh Hoàng)

**Đã làm**: Nhánh `/main/develop/FEAT-ui-glass-v5` từ develop cs:84. `UiFactory` đổi token theo Design System (Glass / GlassStrong / GlassDeep / GlassDialog / GlassSlate, Fill, Stroke, AccentTint…), panel bo 4 góc 18 px, nút lá (`UiSprites.Leaf`), `Block / Icon / IconTile / NumberCircle / PrimaryButton / DefaultButton`. 42 icon nét trắng `Art/Textures/UI/Icons/T_UI_Icon_*` + `UiIcons.asset` (`UiIconSet`, `UiIconSetBuilder`, menu AGVS ▸ UI ▸ Cập nhật bộ icon). `ExploreUI` viết lại theo 9 màn mockup: màn chọn chế độ (kính xanh đá, panel kính sau logo + tiêu đề), thanh trên, panel "Khám phá cấu tạo" (kính đen), thẻ, bảng chi tiết (khối chữ + lưới thẻ demo 2 cột), xem hoạt động (danh sách bước trái + cột tốc độ phải), Tạm dừng (+ trang Cài đặt, `SettingsRequested`). `MainMenuUI` viết lại: cột menu có icon + số, S-02 thẻ 4 ô thông số, S-09 có lọc Tất cả / F4D / F16D, 3 hộp thoại, panel kính sau tiêu đề + thanh trạng thái. `ExploreUI.UiVersion` (5): cảnh dựng bản cũ tự dựng lại UI lúc chạy. Dựng lại `F4D_Explore`, `MainMenu`. Commit này cũng mang phần đèn nhận biết chớp / RoomLights đang làm dở của phiên khác trong cùng workspace (BeaconFlash, RoomLights).
**Cách test**: mở `F4D_Explore` ▸ Play: màn chọn chế độ có panel kính sau logo + tiêu đề; Xem 360° ▸ chọn bộ phận ▸ Xem chi tiết (2 tab, lưới demo 2 cột) ▸ chạy demo (danh sách bước trái, cột tốc độ phải) ▸ Esc (Tạm dừng ▸ Cài đặt ▸ Quay lại). Mở `MainMenu` ▸ Play: cột menu, Tìm hiểu phương tiện (S-02), Học quy trình (S-09, lọc), Tham gia lớp, Cài đặt, Thoát. Test Runner EditMode 106/106; PlayMode 45/49 (4 test demo F16D lệch biên độ từ develop cs:84, không thuộc UI).
**Chưa áp**: làm mờ nền (uGUI), hàng icon điều hướng giữa trên màn Tạm dừng, vòng cung màn chọn chế độ, chip "Đã khám phá x/35" ở thẻ S-02; cảnh F16D / cần kéo / dolly chưa dựng lại (tự dựng UI lúc chạy).
**Ảnh hưởng Agent-Rules**: 01 §4 (UiIconSet, UiIcons, UiIconSetBuilder, token UiFactory).


### 2026-10-29 · FEAT-lvs-f4d-den-chia-khoa-zoom (bổ sung) · Đèn nhận biết chớp 4 lần / giây, tắt đèn trần 5 s khi xem demo đèn

**Đã làm**: Theo yêu cầu của Thái Minh Hoàng: (1) đèn nhận biết F4D **chớp tại chỗ, không xoay** — `BeaconFlash` (logic thuần):
[bật 0,08 s · tắt 0,08 s] × 4 + nghỉ dài 0,36 s = 1,00 s / chu kỳ, lặp tới khi tắt công tắc, bắt đầu bằng nhịp bật. Khám phá tự do:
`F4DElectrics.BeaconLit` (đồng hồ riêng, bật lại thì chạy lại từ nhịp bật), `F4DVehicleState` bỏ quay `BeaconRotor`, Spot quét đổi sang
Point. Demo "Đèn nhận biết (công tắc 16)": `EmissionMode.Strobe` (mới) cho chóa + gương, 5 chu kỳ, bỏ Spin + vệt sáng quét. (2) Mọi demo
đèn (bước đầu tiên có bật đèn ngoài xe — tên object chứa "Light") **tắt đèn nhà xưởng 5 giây** rồi bật lại dần: `RoomLights` (tự gắn vào
nhóm `Environment`, tắt mọi Light trong đó, ambient + phản chiếu còn 12 %; tắt dần 0,4 s, bật dần 0,8 s; dừng demo giữa chừng thì bật lại
ngay). Dùng chung F16D (demo F16D vẫn để đèn xoay như cũ). Dựng lại `F4D_Explore`.
**Cách test**: mở `F4D_Explore` ▸ Play ▸ Xem 360° ▸ bấm đèn nhận biết (nóc cabin) ▸ Xem hoạt động: bấm công tắc 16 → nhà xưởng tối, đèn
chớp vàng 4 lần nhanh rồi nghỉ, đều mỗi giây, không xoay; ~5 s sau đèn trần sáng lại. Chạy "Bật đèn pha", "Đèn khẩn nguy": cũng tối 5 s.
Khám phá tự do ▸ ghế lái ▸ K, J: đèn nhận biết chớp cùng nhịp tới khi bấm J lần nữa. Test Runner: `BeaconFlashTests` (EditMode),
`F4DBeaconFlashTests` (PlayMode, đo nhịp ở 50 khung / giây; `AGVS_CAPTURE` lưu khung hình), Run All.
**Ảnh hưởng Agent-Rules**: 01 §4 (BeaconFlash, RoomLights).
### 2026-10-29 · UI-SFX-03 (#98) · Chốt kiểm thử để check-in nhánh âm thanh

**Phạm vi**: chốt 11 cue / 18 MP3 nguyên bản, Mixer UI, bank có Cố định/Ngẫu nhiên, volume/mute, runtime UI theo yêu cầu cuối và tài liệu bàn giao 06. Thông báo khám phá lần đầu không ToastInfo; Complete vẫn phát. Hover xe/con lăn camera/bắt đầu/chuyển bước demo im lặng; Pause/toggle/slider dùng Click.

**Kiểm thử trước check-in**: chạy lại toàn bộ EditMode **120/120** và toàn bộ PlayMode **58/58**, không fail/skip. Xác minh 18/18 hash MP3 trùng nguồn và đủ .meta; kiểm tra cấu trúc hợp lệ, không cảnh báo cấu trúc, Console 0 lỗi. Console chỉ có cảnh báo Bootstrap chạy chế độ dev khi không có vé Launcher. So hash 191 file trước/sau test xác nhận không đổi code, scene, mixer, sound set hoặc tuning; scene/bank không dirty. Các mẫu API trong 06 đã được biên dịch riêng mà không chạy lệnh gắn scene.

**Rà Pending Changes**: diff F4D so với cs:79 chỉ thêm service/bảng âm lượng/cờ âm nút UI. Chỉ chọn file của task âm thanh và tài liệu; Packages/manifest.json, packages-lock.json, ProjectSettings.asset có trạng thái local trước task được giữ ngoài changeset. OrbitCameraController.cs có nội dung giống cs:79, không đưa vào thay đổi âm thanh.

**Review**: check-in theo yêu cầu trực tiếp của người dùng, trên `/main/develop/FEAT-ui-sfx-03`, dùng tài khoản UVC đang đăng nhập `quavipso1@gmail.com`. Không merge; người dùng tự nghe duyệt và merge. Các bước test tay ghi đầy đủ trong comment changeset và `Audio/UI_SFX_03_REVIEW.md`.

### 2026-10-29 · UI-SFX-03 (tài liệu) · Bàn giao âm thanh cho AI và scene mới

**Đã làm**: thêm `06_UI_AUDIO_GUIDE.md` làm hướng dẫn vận hành/bảo trì: bảng 11 cue / 18 MP3 và ID cố định, nơi phát âm, các âm đã bỏ/điểm im lặng, Fixed/Random/gain/pitch, import MP3 nguyên bản và credits/QA, giới hạn importer, API/assembly, priority/cooldown/nguồn pitch, mẫu gắn service vào scene mới và cài đặt volume/mute. Thêm liên kết ở 00, CLAUDE, 05 §9 và UI_SFX_03_REVIEW để AI sau tự tìm được.

**Xác minh**: đối chiếu 20 đường dẫn file, đủ 11 ID cue / 18 tên MP3 với code/asset hiện hành và schema tham số MCP run_tests. Unity CodeDom biên dịch các mẫu gắn scene/nút UI/API settings trong delegate không được gọi; không thực thi mẫu gắn scene. Kiểm tra các liên kết Markdown sau khi lưu. Đây là thay đổi tài liệu, không chạy lại Test Runner; kết quả runtime ở các mục trước vẫn thuộc phiên bản đã ghi.

**Phạm vi / review**: chỉ thêm/sửa Markdown, không đổi code runtime, scene, mixer, sound set, clip hoặc tuning. Vẫn `/main/develop/FEAT-ui-sfx-03` theo chỉ định gộp task; chưa check-in/merge, người dùng tự review và merge.

### 2026-10-29 · UI-SFX-03 (điều chỉnh) · Tắt âm thông báo khám phá lần đầu

**Đã làm theo yêu cầu**: OnDiscovered gọi Toast với playSound: false cho thông báo Đã khám phá và Hoàn thành. Thông báo chữ/tiến độ giữ nguyên; Complete vẫn phát trực tiếp khi đủ N/N. Không gỡ ToastInfo khỏi catalog vì các thông báo khác vẫn dùng, không đổi clip/gain/pitch/cách chọn âm.

**Kiểm thử**: PlayMode liên quan 2/2 qua: chọn bộ phận mới không phát ToastInfo, mở lại không phát thông báo mới, khám phá đủ vẫn Complete; ToastInfo_02 ở thông báo khác vẫn phát. Unity biên dịch thành công, Console không lỗi, kiểm tra cấu trúc đã chạy. Kết quả các bộ test rộng hơn ở mục trước thuộc phiên bản tương ứng, không ghi nhận là chạy lại toàn bộ.

**File / review**: ExploreController.cs, UiAudioInteractionTests.cs, 05 §9 và UI_SFX_03_REVIEW.md. Vẫn FEAT-ui-sfx-03, chưa check-in/merge.

### 2026-10-29 · UI-SFX-03 (tinh gọn tiếp) · Click cho Panel/zoom/slider, camera im lặng

**Yêu cầu đã chốt trong chat**: gỡ DemoPlay, SelectPart, PanelOpen/Close; Panel dùng Click. Người dùng làm rõ: bỏ âm con lăn camera, những chỗ khác từng dùng SliderTick đều chuyển Click. Đã gỡ thêm 5 asset Demo_Play_01, Select_Part_01, Panel_Open_01, Panel_Close_01, Slider_Tick_01 qua MCP sau khi sao lưu và kiểm tra không còn tham chiếu.

**Hành vi**: bắt đầu/chuyển bước demo không có âm riêng; hoàn tất vẫn DemoEnd, hủy dùng Click. Chọn bộ phận không còn SelectPart; thẻ/thông báo dùng cue còn giữ. Mở/đóng Pause, +/- tốc độ zoom trong Pause, thanh âm lượng/tốc độ demo dùng Click. Nút +/- vẫn Click ở giới hạn; slider chỉ phát khi đổi giá trị. Con lăn camera luôn im lặng ở ngoại thất/cabin/Khám phá tự do, giữ nguyên phép zoom, giới hạn, nội suy và chặn input khi cuộn UI.

**Asset / tuning**: hiện 11 cue / 18 MP3 nguyên bản, 18/18 hash trùng nguồn. Enum giữ ID của cue còn lại; builder whitelist bỏ cue đã gỡ, nhập lại không tạo lại chúng. So JSON live trước/sau xác nhận mọi cue còn dùng giữ cách chọn, clip cố định, gain/pitch. Nhập lại lần nữa JSON tuning giống hệt và vẫn 18 MP3. Bộ nguồn Downloads/sound được giữ nguyên.

**Kiểm thử**: toàn bộ EditMode 120/120; PlayMode âm thanh 10/10 đủ 4 cảnh. Test con lăn xác nhận không phát âm, FreeZoom vẫn thay đổi; test Pause/slider xác nhận Click, có cả +/- ở giới hạn. Test demo xác nhận bắt đầu/chuyển bước im. Test âm dài dùng DemoEnd thay DemoPlay đã gỡ; bản sao cấu hình pitch 0 kiểm tra nguồn chính mà không phụ thuộc tuning người dùng. Một lần test cũ giả định chỉ một AudioSource nên lỗi; đã sửa và chạy lại nhóm thành công. Không ghi nhận là chạy lại toàn bộ PlayMode dự án.

**Kiểm tra cuối**: cấu trúc hợp lệ; Console 0 lỗi/0 cảnh báo. Cảnh và UiSoundSet không còn thay đổi chưa lưu.

**Cách review / tài liệu**: UI_SFX_03_REVIEW.md, 05 §9, AUDIO_CREDITS/AUDIO_QA cập nhật. Vẫn FEAT-ui-sfx-03 theo yêu cầu gộp task, chưa check-in/merge.

### 2026-10-28 · UI-SFX-03 (điều chỉnh bộ âm) · Toast Info 02, Hover chỉ UI, Click thay Toggle, bỏ Progress/Step

**Đã làm theo yêu cầu**: nhập SFX_UI_Toast_Info_02.mp3 nguyên bản từ Downloads/sound, nguồn Pixabay Modern Digital Interface Click Sound (608396) lấy từ hyperlink Số 2 dòng Toast_Info trong bảng AUDIO_QA; giữ ToastInfo Ngẫu nhiên và list 01/02. Hover chỉ phát trong UiHoverFx của nút UI, bỏ ở ExploreController.SetHover cho xe/thiết bị. Các chỗ Toggle On/Off dùng Click (Đảo trục X, H, bỏ mute); bật mute vẫn im ngay. Toast kèm phím H hiển thị nhưng không phát ToastInfo để không che Click. Bỏ Progress cue, thông báo khám phá vẫn ToastInfo và hoàn tất N/N vẫn Complete. Demo chỉ phát DemoPlay ở bước đầu và DemoEnd khi xong; chuyển bước im lặng.

**Asset / tương thích**: gỡ 5 asset Toggle_On_01, Toggle_Off_01, Progress_01, Demo_Step_01/02 qua MCP manage_asset sau khi kiểm tra hết tham chiếu và sao lưu ngoài project. Giữ file nguồn Downloads/sound. UiSound gán ID tường minh cho 16 cue còn lại, để trống 8/9/11/14, không làm lệch liên kết cue. Builder dùng bảng mã và whitelist prefix, không nhập lại cue đã gỡ. Hiện có 23 MP3/16 cue, 23/23 hash trùng nguồn; đối chiếu JSON live xác nhận giữ lựa chọn Cố định/Ngẫu nhiên, clip cố định, gain và pitch của mọi cue còn dùng. Nhập lại lần nữa giữ JSON tuning giống hệt và vẫn chỉ 23 MP3.

**Kiểm thử**: toàn bộ EditMode 120/120; nhóm PlayMode âm thanh 10/10 qua đủ 4 cảnh, thêm test hover xe im / Hover nút vẫn phát, Toast_Info_02 phát đúng, toast phím H không che Click và bước demo không có âm Step. Giữ các test mixer/mute/slider/con lăn/MP3 đầy đủ. Console cuối 0 lỗi/0 cảnh báo, cấu trúc hợp lệ. Kết quả PlayMode toàn bộ 54/54 ở mục trước thuộc phiên bản trước lượt thay đổi này; lượt này chạy bộ âm thanh liên quan, không ghi nhận là chạy lại toàn bộ.

**Khôi phục**: MCP HTTP được nối lại khi công cụ không còn hiện trong phiên chat. Một lần compiler .NET dừng với 0xC00000FD (stack guard page), không có chẩn đoán C#; yêu cầu biên dịch lại thành công rồi mới nhập/xóa asset và chạy test.

**Cách test / ảnh hưởng**: xem UI_SFX_03_REVIEW.md bản hiện tại; 05 §9, AUDIO_CREDITS và AUDIO_QA cập nhật bộ mới. Vẫn nhánh FEAT-ui-sfx-03 theo chỉ định gộp task của người dùng, chưa check-in/merge.

### 2026-10-28 · UI-SFX-03 (runtime bổ sung) · Hoàn thiện âm thanh nút, toggle, slider và chống lặp

**Phạm vi**: Theo chỉ định trực tiếp trong chat, gộp phần runtime của task âm thanh tiếp theo vào task 3 trên `/main/develop/FEAT-ui-sfx-03`; người dùng nghe duyệt và tự merge. Không chuyển nhánh hoặc check-in các thay đổi local chưa review.

**Đã làm**: Thêm UiSoundPlaybackPolicy để gom cue theo ưu tiên và chống lặp theo mã sự kiện bằng thời gian unscaled (Hover/SliderTick 60 ms; còn lại 40 ms), không phát bù yêu cầu bị bỏ. UiHoverFx có Play Hover Sound / Play Click Sound độc lập; UiFactory.Button nhận hai tham số tương ứng. PrepareAudioControls gán sẵn vào 4 cảnh qua builder; InvertX, ZoomMinus/Plus, UiMute và nấc tốc độ demo chỉ dùng cue chuyên biệt. Toggle chọn âm theo trạng thái mới; bật mute/volume 0 dừng tiếng ngay, bỏ mute nghe ToggleOff và giữ mức âm lượng. Slider tốc độ demo phát SliderTick khi đổi nấc; tải/đồng bộ UI và bấm lại nấc hiện tại im lặng. Giữ con lăn zoom đã sửa.

**Quyết định phát âm**: Một AudioSource chính pitch 1 cho cue không dao động; cue có dao động pitch dùng nguồn rảnh riêng, cấp khi cần, tối đa 32 nguồn pitch. Đã đo trực tiếp trong Editor: thay pitch 1 → 2 trên cùng nguồn PlayOneShot làm tone 440 Hz đang chạy thành khoảng 879 Hz, nên một nguồn duy nhất không bảo toàn pitch độc lập. Thay cơ chế quay vòng 4 nguồn có Stop bằng mượn nguồn rảnh; MP3 trước được phát hết. Quá tải bỏ cue pitch mới; mute/disable/unload dừng mọi nguồn theo cảnh.

**Kiểm chứng**: Toàn bộ EditMode 119/119; toàn bộ PlayMode 54/54. Trong đó 5 test policy kiểm tra 20 ms, biên 40/60 ms và ưu tiên; 7 test PlayMode âm thanh kiểm tra cả 4 cảnh, mute/toggle/slider tốc độ, tùy chọn nút, giữ đuôi MP3 và pitch độc lập, Click cố định và con lăn camera. 27/27 MP3 trùng SHA-256 nguồn, không còn WAV. UiSoundSet, Packages/manifest.json, packages-lock.json và ProjectSettings.asset trùng hash trước lượt sửa, giữ tuning hiện có. Cấu trúc dự án hợp lệ, Console 0 lỗi code; cuối lượt có cảnh báo Account API của dịch vụ tài khoản Unity. Scene InitTestScene của lượt test bị hủy đã được xác minh không dùng/không có tham chiếu, sao lưu rồi xóa qua AssetDatabase.

**Phục hồi khi test**: Một lượt PlayMode bị Unity native crash với D3D11 E_OUTOFMEMORY; mở lại Editor và chạy lại. Một lượt toàn bộ bị hủy do PlayMode dừng, chưa có testcase thất bại; lượt chạy lại toàn bộ đã hoàn tất như kết quả trên. Test nhận diện cả tên nút cũ InvertY trong cảnh F16D và chức năng đảo trục X hiện tại.

**Cách test**: Theo Audio/UI_SFX_03_REVIEW.md mục Hoàn thiện runtime UI: Play 4 cảnh, Esc thử Đảo trục X/âm lượng/mute, đổi tốc độ demo bằng kéo hoặc bấm nấc; thử lại nấc hiện tại, thao tác nhanh lúc âm còn đuôi, bật/tắt riêng Hover/Click trong UiHoverFx. Nghe so tai để chốt âm lượng và độ êm.

**Ảnh hưởng Agent-Rules**: 01 §4 (policy), 05 §9, 03 và UI_SFX_03_REVIEW. Chưa check-in/merge.

### 2026-10-28 · UI-SFX-03 (sửa) · Slider_Tick khi lăn chuột phóng to/thu nhỏ camera

**Nguyên nhân**: Slider_Tick mới nối thanh âm lượng và nút đổi tốc độ zoom trong menu, chưa nối con lăn camera.

**Đã sửa**: OrbitCameraController.Tick phát SliderTick khi con lăn thực sự đổi khoảng cách đích (ngoại thất) hoặc FOV đích (cabin), không phát theo từng frame nội suy. ExploreController.UpdateFreeZoom phát cùng cue khi mức FreeZoom thực sự đổi. Dùng throttle 0,06 s hiện có của UiAudio; im khi chạm giới hạn, không có scroll hoặc input bị UI chặn. Không phát khi camera tự focus/reset. Dùng chung F4D/F16D/Towbar/Dolly; giữ MP3 gốc và cấu hình âm thanh.

**Cách test**: F4D_TimHieuXe ▸ Play ▸ Xem 360°: lăn tiến/lùi quanh xe, C vào cabin rồi lăn tiếp; mỗi thay đổi có Slider_Tick. Khám phá tự do: lăn từ x1 tới x4 và ngược lại; tới giới hạn lăn thêm không có tick. Chuột đang cuộn danh sách UI thì không đổi zoom/không có tick camera. Điều chỉnh âm riêng ở UiSoundSet ▸ SliderTick.

**Kiểm thử**: ZoomWheelAudioTests PlayMode 1/1 bằng InputSystem.QueueDeltaStateEvent: đủ ngoại thất, cabin, FreeZoom, giới hạn gần/xa, x1/x4 và input bị UI chặn. UiAudioSmokeTests 3/3 vẫn qua (4 cảnh, âm cố định, MP3 đầy đủ).

**Ảnh hưởng Agent-Rules**: 03, 05 §9; UI_SFX_03_REVIEW. Vẫn FEAT-ui-sfx-03, chưa check-in/merge.

### 2026-10-28 · UI-SFX-03 (điều chỉnh) · Dùng MP3 nguyên bản, bỏ cắt và chuyển WAV

**Đã làm**: Theo yêu cầu trực tiếp của người dùng sau khi nghe bản WAV bị ngắn/chói: thay 27 WAV đã cắt bằng 27 MP3 nguyên bản trong Downloads/sound. Đổi đường dẫn bằng AssetDatabase để giữ GUID từng clip, copy byte nguồn, cập nhật UiSoundSet. Không còn giới hạn thời lượng theo cue, cắt khoảng lặng/nội dung, fade, đổi gain hay xuất WAV trong importer. Unity import Force To Mono, Normalize tắt, Decompress On Load + PCM để không nén mất dữ liệu thêm; file trong Assets giữ MP3. Bảo toàn chế độ Cố định/Ngẫu nhiên, lựa chọn clip, gain/pitch và mixer/cài đặt UI.

**Kiểm chứng**: 27/27 MP3 có SHA-256 trùng nguồn; 27/27 GUID không đổi; thời lượng trùng nguồn, 0 WAV trong Audio/UI. Nhập lại và so cấu hình live UiSoundSet trước/sau: không đổi. EditMode 114/114, gồm kiểm tra hash, số mẫu/thời lượng và 20 sự kiện/27 clip. PlayMode UiAudioSmokeTests 3/3: phát đủ qua mốc 0,3 giây cũ, Click cố định và mixer/âm lượng ở 4 cảnh. Kiểm tra cấu trúc hợp lệ; Console cuối 0 lỗi/0 cảnh báo. Trong một lần refresh có worker import Unity dừng; đã import lại, xác minh asset và chạy test thành công.

**Cách test**: chọn Audio/UI/SFX_UI_Click_02.mp3 trong Project, nghe Preview đủ 0,48 s (WAV cũ 0,12 s). Demo_Play_01 dài 1,752 s (cũ 0,3 s), Hover_01 dài 1,032 s (cũ 0,08 s). Play F4D rồi 3 cảnh còn lại, nghe thao tác, thử Cố định/Ngẫu nhiên và Esc ▸ cài đặt âm lượng/mute. Menu Nhập bộ âm thanh và dựng mixer không tạo lại WAV.

**Ảnh hưởng Agent-Rules**: 01 §3, 05 §9, 03; AUDIO_CREDITS/AUDIO_QA/UI_SFX_03_REVIEW cập nhật MP3. Các mục lịch sử WAV phía dưới đã được thay thế bởi quyết định này. Vẫn nhánh FEAT-ui-sfx-03, chưa check-in/merge.

### 2026-10-28 · UI-SFX-03 (bổ sung) · Chọn Ngẫu nhiên / Cố định mà giữ nguyên danh sách âm

**Đã làm**: Theo yêu cầu tinh chỉnh âm thanh: mỗi Cue trong UiSoundSet có Cách phát Ngẫu nhiên/Cố định và Âm cố định chọn theo tên clip ngay trong list (UiSoundCueDrawer). Giữ tham chiếu AudioClip, không giữ số thứ tự nên đảo list vẫn đúng âm. Ngẫu nhiên vẫn là mặc định cấu hình cũ; tránh lặp âm vừa phát, bỏ qua ô trống. Âm cố định bị gỡ khỏi list dùng clip hợp lệ đầu tiên; list rỗng thì im lặng. Dao động cao độ riêng biệt: đặt 0 nếu muốn tiếng giống nhau hoàn toàn. Builder nhập lại clip giữ mode/âm cố định/gain/cao độ đã chỉnh. Không thay lựa chọn hiện có của asset thật.

**Cách test**: chọn ScriptableObjects/Config/UiSoundSet.asset ▸ Cues ▸ Click ▸ Cách phát = Cố định ▸ Âm cố định = SFX_UI_Click_02; giữ đủ 3 clip. Play và bấm nút nhiều lần: chỉ phát Click_02. Đảo thứ tự list: vẫn Click_02. Chọn lại Ngẫu nhiên: dùng các biến thể. Đặt Dao động cao độ = 0 để cố định cả cao độ. Inspector đã kiểm tra trực quan trên bản sao tạm, bản sao được dọn sau đó.

**Kiểm thử**: EditMode 113/113 (4 test mới về chọn âm, đảo list, ô trống/clip trùng và fallback), PlayMode UiAudioSmokeTests 2/2 (cả 4 cảnh + phát Click cố định 4 lần, giữ nguyên số clip). Console không lỗi biên dịch. Kiểm tra cấu trúc dự án chạy lại sau cập nhật.

**Ảnh hưởng Agent-Rules**: 05 §9; 03; Audio/UI_SFX_03_REVIEW.md. Vẫn trên FEAT-ui-sfx-03, chưa check-in/merge.

### 2026-10-28 · UI-SFX-03 (#98) · Âm thanh giao diện, mixer và cài đặt âm lượng

**Đã làm**: Nhánh `/main/develop/FEAT-ui-sfx-03` từ `/main/develop` cs:79. Nhập 27 MP3 nguồn thành WAV mono 16-bit (`Audio/UI/SFX_UI_*.wav`), cắt khoảng lặng, fade ngắn, giới hạn độ dài cue; không sửa nguồn trong Downloads/sound. Import Force To Mono, Normalize tắt, Decompress On Load, preload bật, background tắt; PCM <0,2 s, ADPCM cho clip dài hơn. `AGVS_Mixer.mixer`: Master → UI/Vehicle/Ambience, expose MasterVolume/UIVolume. `UiSoundSet.asset`: 20 sự kiện, biến thể + gain riêng + Hover/Click ±3%. `UiAudio` phát 2D qua UI, hạn nhịp và ưu tiên một cue chính/frame, dừng cùng cảnh. Nối các luồng giao diện trong ExploreController/ExploreUI/UiHoverFx. Menu Esc của F4D/F16D/Towbar/Dolly có slider 0–100% + Tắt tiếng, lưu PlayerPrefs `agvs.audio.ui` / `agvs.audio.mute`. Sprite UI lưu thành asset, không dựng lại xe/nhà xưởng. `AUDIO_CREDITS.md` có 27 link nguồn Pixabay + hash MP3, `AUDIO_QA.csv` có phép đo thực tế; `UI_SFX_03_REVIEW.md` có bước test.

**Phục hồi sau mất mạng**: Chỉnh cuối còn dùng nhầm property AudioImporter.normalize không tồn tại; đã thay bằng SerializedObject m_Normalize, Unity biên dịch lại và FinalizeAssets thành công. Kết nối MCP local đã phục hồi để xác minh. Dọn cảnh InitTestScene bị bỏ lại và 2 asset URP sinh trùng không dùng ở gốc Assets theo ghi chú 22/10 (bản đang dùng vẫn nằm Assets/Settings; có bản sao ở thư mục công việc phục hồi).

**Kiểm thử**: Trước gián đoạn: EditMode 109/109, PlayMode toàn bộ 48/48. Sau phục hồi: EditMode 109/109 và PlayMode UiAudioSmokeTests 1/1 (chạy cả 4 cảnh: routing UI, lưu volume, mute/unmute, ưu tiên cue, phát khi timeScale=0, một UiAudio/cảnh). Đã render kiểm tra bảng âm thanh ở Full HD. Chạy AGVS ▸ Kiểm tra cấu trúc dự án; Console rà riêng sau hoàn tất. Nghe duyệt trên loa/tai nghe vẫn do người review thực hiện.

**Cách test**: mở F4D_TimHieuXe ▸ Play ▸ chọn chế độ ▸ hover/chọn bộ phận, R, Esc; Esc ▸ Cài đặt âm thanh: 100% → 0% → 43%, bật/tắt Tắt tiếng; Play lại và chuyển sang F16D/Towbar/Dolly phải giữ mức cài đặt. F4D ▸ R ▸ Xem hoạt động: cue bắt đầu/chuyển bước/kết thúc, Esc hủy không báo hoàn tất. Test Runner EditMode + PlayMode; xem thêm Audio/UI_SFX_03_REVIEW.md.

**Ảnh hưởng Agent-Rules**: 01 §3/§4, 05 §9, 03. Âm xe/còi/môi trường không thuộc nhóm UI; âm lượng tổng Main Menu giữ cơ chế sẵn có. **Chưa check-in/merge**: để người giao việc nghe kiểm tra; workspace vẫn giữ các thay đổi local đã có trước task ở Packages/ProjectSettings/F4D, không tự gộp chúng vào changeset âm thanh.

### 2026-10-28 · merge FEAT-lvs-f4d-den-chia-khoa-zoom → /main/develop (sau khi lấy develop cs:76, Main Menu 1.9)

**Đã làm**: Theo yêu cầu của Thái Minh Hoàng: merge `/main/develop` cs:76 (1.9 Main Menu của Cao Thành Duy) vào nhánh trước. Xung đột:
`ExploreController.cs` (Duy: `Quit()` gọi `TrainingUI.QuitApplication()` → Esc ▸ Thoát về Main Menu; nhánh: Alt / phóng to / điều khiển xe /
`PlayDemo` — không chồng nhau, giữ cả hai), Agent-Rules 01 (Training: thêm `Training/MainMenu`) / 03 ghép tay. Sau đó merge nhánh vào
`/main/develop` — mang theo chìa khoá + hệ điện F4D, Alt / phóng to, độ sáng đèn F4D đồng nhất (`F4DLampLook`), "Đảo trục X chuột",
chuỗi F4D 06–11 / 09 v2 của Hoàng An (UI mới) và LRN-T02.
**Cách test**: Test Runner EditMode 103/103, PlayMode 48/48 (gồm `MainMenuSmokeTests`, `MainMenuCatalogTests`); AGVS ▸ Kiểm tra cấu trúc dự án
hợp lệ. Play từ `Bootstrap` → Main Menu ▸ Tìm hiểu phương tiện ▸ F4D → `F4D_Explore` (như các mục dưới) ▸ Esc ▸ Thoát → về Main Menu.
**Ảnh hưởng Agent-Rules**: 01 §4, 03.

### 2026-10-28 · FEAT-lvs-f4d-den-chia-khoa-zoom (bổ sung) · Cài đặt camera 360°: "Đảo trục X chuột" thay "Đảo trục Y"

**Đã làm**: Theo yêu cầu của Thái Minh Hoàng: menu Tạm dừng ▸ Cài đặt camera 360° đổi "Đảo trục Y chuột" thành **"Đảo trục X chuột"**
(Bật: kéo chuột sang trái thì xe quay ngược chiều cũ). `OrbitSettings.InvertX` / `YawSign` (PlayerPrefs `agvs.orbit.invertX`, mặc định Tắt)
thay `InvertY` / `PitchSign`; `OrbitCameraController` nhân `YawSign` vào góc quay ngang, kéo dọc không đảo nữa. Dùng chung F4D / F16D /
thiết bị: cảnh dựng trước còn chữ "Đảo trục Y" thì `ExploreUI.SetCameraSettings` sửa chữ lúc chạy. Dựng lại `F4D_Explore`.
**Cách test**: mở `F4D_Explore` ▸ Play ▸ Xem 360° ▸ Esc: mục "Đảo trục X chuột" (Tắt); kéo chuột sang trái → nhớ chiều xe quay; bấm "Tắt"
→ "Bật" (cam), Tiếp tục, kéo sang trái → xe quay ngược chiều; kéo lên / xuống không đổi. Thoát Play, Play lại: vẫn Bật. Test Runner
EditMode 99/99 (`OrbitSettingsTests`).
**Ảnh hưởng Agent-Rules**: không.

### 2026-10-28 · merge /main/develop (cs:72, LRN-T02) → FEAT-lvs-f4d-den-chia-khoa-zoom

**Đã làm**: Develop có cs:72 (Cao Thành Duy merge LRN-T02) sau khi nhánh tách → merge develop vào nhánh trước khi đưa nhánh lên
develop. Xung đột 01 (Training: thêm chế độ học `Training/Learn`; Editor → Scenarios) / 03 ghép tay. `AGVS.Vehicles.KeyPosition`
(F4DCabinLogic) trùng tên với `AGVS.Training.KeyPosition` của nhánh → bỏ enum của nhánh, `F4DElectrics` / `F4DVehicleState` dùng chung
`AGVS.Vehicles.KeyPosition` (cùng Off / On / Start). `F4DCabinControlsTests`: lấy mẫu xi-nhan theo đồng hồ thực (chập chờn khi bật chụp ảnh).
**Cách test**: Test Runner EditMode 99/99, PlayMode 46/46; AGVS ▸ Kiểm tra cấu trúc dự án hợp lệ; mở `Apron_T02.unity` ▸ Play như mục LRN-T02;
mở `F4D_Explore` như các mục dưới.
**Ảnh hưởng Agent-Rules**: 01 §4, 03.

### 2026-10-27 · FEAT-lvs-f4d-den-chia-khoa-zoom (bổ sung) · Độ sáng đèn F4D đồng nhất giữa mọi demo + Khám phá tự do

**Đã làm**: Thái Minh Hoàng báo đèn F4D sáng không đều giữa các animation. Nguyên nhân: mỗi phần tự đặt cường độ (demo đèn của An pha 3 /
xi-nhan 5 / hậu 3; demo phanh 10, đèn lùi 13; hệ điện Khám phá tự do xi-nhan 6, hậu 3; đèn báo 1,6 / 2 / 2,6) và kính đèn là
material trong suốt (trắng α 0,28, cam 0,629, đỏ 0,75) — phát sáng bị nhân alpha. Thêm `AGVS.Training.F4DLampLook` (bảng chuẩn
dùng chung): đèn ngoài xe mức 4 sau khi bù alpha kính, đèn phanh 8, gương đèn xoay 4, đèn báo đồng hồ = màu gốc × 2 (tắt × 0,06);
đỏ gần thuần (kênh xanh lá thấp, không ngả vàng khi tonemap). `F4DExploreCatalog` (mọi demo: đèn pha, xi-nhan, khẩn nguy, đèn
nhận biết, phanh, chọn số / đèn lùi, khởi động, móc kéo…) và `F4DVehicleState` (LightGroup.SetLook, `F4DLampLook.For` bù alpha theo
material) đều lấy từ đây. Test `F4DLampLookTests` (EditMode: hằng số khớp material), `F4DLampBrightnessTests` (PlayMode: chạy 6 demo
đèn + Khám phá tự do, đo phát sáng từng bóng mỗi khung hình, lệch > 3 % là hỏng; `AGVS_CAPTURE` lưu ảnh). Ảnh chụp tách ra
`PlayModeCapture` dùng chung; `ExploreController.PlayDemo` / `IsDemoRunning` cho test chạy demo như bấm thẻ.
**Cách test**: mở `F4D_Explore` ▸ Play ▸ Xem 360°: chạy "Bật đèn pha", "Bật xi-nhan", "Đèn khẩn nguy", "Đèn nhận biết", "Phanh",
"Chọn số" — cùng loại đèn sáng như nhau giữa các demo, đèn phanh sáng hơn đèn hậu, đỏ không ngả vàng. Khám phá tự do ▸ ghế lái ▸
K, H, L L, J: đèn ngoài xe sáng như trong demo. Test Runner EditMode 90/90, PlayMode 45/45.
**Ảnh hưởng Agent-Rules**: 01 §4 (F4DLampLook).

### 2026-10-27 · gộp chuỗi F4D của Hoàng An (06–11, 09 v2) vào FEAT-lvs-f4d-den-chia-khoa-zoom · UI F4D mới

**Đã làm**: Theo yêu cầu của Thái Minh Hoàng: merge `/main/develop/FEAT-lvs-anim-f4d-09-dong-co-v2` (cs:69 — đầu chuỗi
09/10 model + demo cs:33/36, 06 đèn cs:37, 08 móc kéo cs:38 (kèm dolly cs:23), 07 gạt mưa cs:39, 11 kiểm thử cs:40, 09 v2
cs:45/68/69) vào nhánh này (đã có develop cs:67 + cs:70), **không** merge thẳng vào `/main/develop`. Xung đột:
`F4DExploreCatalog.cs` — giữ cả demo 01–04 (develop) và 06–10 (An); demo của An chuyển sang `Demos = new[] { … }` (API mới, bỏ
`Demo =`); hằng `CamDash` trùng tên → phần của An đổi thành `CamLightDash`. `F4D_Explore.unity` — dựng lại bằng menu (UI mới:
tab Thông tin / Xem hoạt động, kéo giãn, tốc độ demo, demo liên quan; F4D.fbx bản cs:68 của An). 03 / 05 ghép tay. Bỏ
`Assets/_Recovery/0.unity` (cảnh khôi phục Unity tự tạo, lẫn vào cs:69). `F4DPartDemoSmokeTests`: danh sách thêm khoa_dien,
cong_tac_nguon, can_so, phanh_tay, ban_dap_ga, ban_dap_phanh; kiểm tra "có đủ" thay vì khớp tuyệt đối (demo liên quan tự thêm).
**Cách test**: mở `F4D_Explore` ▸ Play ▸ Xem 360°: icon ▶ ở nắp máy, móc kéo trước / sau, đèn pha, đèn nhận biết, gạt mưa, bình
cứu hoả…; bấm "Cần phanh tay" ▸ R ▸ tab Xem hoạt động: 7 thẻ (Nhả / Gài phanh tay, Nối dolly, Ga…). Chạy vài demo của An (Kiểm tra
khoang động cơ, Bật đèn pha, Gạt mưa): thanh tốc độ / tạm dừng dùng được. Khám phá tự do + ghế lái như mục dưới. Test Runner
EditMode 87/87, PlayMode 43/43; AGVS ▸ Kiểm tra cấu trúc dự án hợp lệ.
**Ảnh hưởng Agent-Rules**: 03, 05 (ghép phần của An).

### 2026-10-27 · FEAT-lvs-f4d-den-chia-khoa-zoom · F4D: chìa khoá thấy được, đèn theo khoá điện, Alt + phóng to (Thái Minh Hoàng)

**Đã làm**
- Nhánh `/main/develop/FEAT-lvs-f4d-den-chia-khoa-zoom` từ `/main/develop` cs:67.
- **Chìa khoá**: `Interior_Ignition` + `Interior_Key` dời −7 cm (sang trái) trong `F4DExploreBuilder.MoveIgnition` (vị trí FBX + offset,
  chạy lại không dời chồng; không sửa FBX). Trước đó chìa nằm sau vành phải vô-lăng khi nhìn từ mắt người lái; giờ lọt khoảng hở
  giữa vành và moay-ơ.
- **Hệ điện F4D khi ngồi ghế lái (Khám phá tự do)** — `F4DElectrics` (logic thuần) + `F4DVehicleState` (áp lên mesh / Light): vào cảnh chìa
  OFF, mọi đèn tắt (đèn báo tắt thì tối màu gốc). K: OFF → ON (kiểm tra đèn: nước làm mát, nhớt, sạc, phanh tay đỏ; nhiên liệu thấp, nước
  trong lọc nhiên liệu, lọc gió vàng; đèn xông vàng tự tắt sau 6 s; đèn số N) → K lần nữa đề 1,2 s (đèn xông còn sáng thì nhắc chờ) → máy
  nổ, đèn cảnh báo tắt, còn phanh tay + số → K: OFF, tắt hết. Z / X xi-nhan trái / phải, H khẩn nguy (1,5 Hz, mesh + Point light trước /
  sau + mũi tên trên đồng hồ + tiếng tích tắc tự tạo), L đèn (tắt → kích thước → cốt), J đèn xoay. Chưa có điện mà bấm đèn → nhắc bật khoá.
  Bảng "Bảng điều khiển F4D" góc dưới trái khi ngồi ghế lái. Phát sáng qua MaterialPropertyBlock (trước tạo material mỗi lần bật).
  Xem hoạt động: tắt hết trước demo, demo chạy xong trả như lúc bắt đầu.
- **Dùng chung (F4D + F16D + thiết bị)** — `ExploreController`: giữ Alt hiện / mở khoá chuột (đứng góc nhìn, vẫn đi được), thả ra khoá
  lại; con lăn phóng to ×1–×4 bước 0,5 bằng FOV (`FreeZoom`), độ nhạy chuột chia theo mức; về ×1 khi vào cảnh, vào / ra ghế, sang
  360°, xem hoạt động. Nhãn "Phóng to ×n" trên thanh gợi ý; thanh gợi ý thêm "Alt Hiện chuột", "Phóng to ×1–×4". `ExploreVehicleControls`
  (xe nào có thì tự nhận, F16D không có). Cảnh dựng trước (F16D, cần kéo, dolly) tự dựng lại thanh gợi ý lúc chạy, không sửa file cảnh.
- Test: `F4DElectricsTests`, `FreeZoomTests` (EditMode), `F4DCabinControlsTests` (PlayMode: tia từ mắt người lái trúng chìa khoá,
  đèn khi ON / sau khi nổ, xi-nhan nháy, ×1 / ×4, OFF tắt hết; `AGVS_CAPTURE` lưu 8 ảnh).

**Quyết định**: Màu / nhịp đèn không có giáo trình → quy ước của task (không ghi nguồn). Phanh tay coi như gài, số N (chưa nối với
cần số / phanh tay trong Khám phá tự do). Đèn hậu thêm 2 Point đỏ, xi-nhan thêm Point sau, hạ Light xi-nhan cũ (3 m / 3 → 2,5 m / 1,6) —
đều tạo lúc chạy, không đổ bóng.

**Cách test**: mở `Scenes/Training/F4D_Explore.unity` ▸ Play ▸ "Khám phá tự do": thanh dưới có Alt / con lăn; giữ Alt → hiện chuột, rê
không xoay góc nhìn, thả ra khoá lại; lăn chuột → "Phóng to ×1,5…×4", không quá ×4 / dưới ×1. Tới cửa trái, F vào ghế lái: bảng điều khiển
F4D góc dưới trái, nhìn xuống bên phải vô-lăng thấy chìa khoá. Đồng hồ tối. K → chìa xoay ¼ vòng, 7 đèn cảnh báo + đèn xông + N sáng; K
ngay → nhắc chờ đèn xông; ~6 s đèn xông tắt, K → đề, máy nổ, chỉ còn P + N. Z → xi-nhan trái nháy + tích tắc; X → sang phải; H → hai bên;
L hai lần → đèn cốt; J → đèn xoay quay; F ra ngoài xem đèn. K → tắt hết. Mở F16D_Explore: Alt, phóng to dùng được, không có bảng
điều khiển xe. Test Runner EditMode 74/74, PlayMode 29/29; AGVS ▸ Kiểm tra cấu trúc dự án hợp lệ.

**Ảnh hưởng Agent-Rules**: 01 §4 (FreeZoom, ExploreVehicleControls, F4DElectrics; PrepareVehicle dời ổ khoá).

**Gợi ý cho người làm tiếp**: nối phanh tay / cần số thật vào `F4DElectrics.ParkingBrake` / `Gear` khi có điều khiển lái; nhánh đèn F4D-06
(hoangan01, chưa merge) là demo "Xem hoạt động", không trùng — khi merge, `F4DVehicleState` vẫn tự tắt trước demo. Khi làm lại `.blend`
F4D: dời ổ khoá −7 cm trong đó rồi bỏ `MoveIgnition`.

### 2026-10-27 · 1.9 · Main Menu (S-01) + chọn phương tiện (S-02) theo vai trò (#7)

**Đã làm**
- Cảnh `Assets/_AGVS/Scenes/Core/MainMenu.unity` (`SceneNames.MainMenu`) dựng bằng menu **AGVS ▸ Main Menu ▸ Dựng cảnh Main Menu** (`MainMenuSceneBuilder`): nền 3D kho hàng với cả hai xe **BLISS-FOX F4D** và **BLISS-FOX F16D**, camera xoay chậm quanh hai xe (~60 s/vòng), cấu hình hậu kỳ `VP_MainMenu.asset`.
- `AppConfig.firstSceneName` mặc định đổi sang `MainMenu`; Build Settings xếp `Bootstrap` (0) → `MainMenu` (1) → các cảnh còn lại.
- `AGVS.Training/MainMenu`:
  - `MainMenuCatalog` (logic thuần): `MenuUserRole` (`Trainee`, `Instructor`, `TrainingManager`), `MenuEntry` dữ liệu 9 mục S-01 (Học viên hiển thị 8 mục kèm badge `3` ở Bài được giao, Giảng viên / Quản lý đào tạo hiển thị 5 mục có Bài đã duyệt; mục `Thoát` tách xuống dưới bằng vạch mảnh), `LearnScenarioItem` (19 kịch bản SRS Table 26, `T-02` mở `Apron_T02`, 18 kịch bản hiện "Sắp có"), `MainMenuSettings` (lưu `PlayerPrefs` âm lượng, chất lượng đồ hoạ, độ nhạy chuột).
  - `MainMenuUI`: dựng sẵn uGUI + TMP (`Build()` + `Wire()`) cho cột trái S-01 (~520 px, dải tối vignette, hiệu ứng hover/focus `UiTween` dải cam 4 px + dịch phải +6 px, fade từ đen + stagger 40 ms), thẻ tài khoản góc phải trên, thẻ "Tiếp tục" góc phải dưới (đọc `LearnSessionRecord.LoadLatest()`), thanh trạng thái dưới, màn S-02 Chọn phương tiện (2 thẻ F4D/F16D lấy thông số từ `PartInfo` + giáo trình M-095/M-096), màn S-09 tạm, popup Tham gia lớp P-15, hộp Cài đặt S-08, hộp xác nhận Thoát.
  - `MainMenuController`: điều phối S-01/S-02/S-09/modal, ô Mock Role trên Inspector đổi ngay khi Play, điều khiển đầy đủ bằng Chuột + Bàn phím (`↑`/`↓`/`←`/`→`/`Enter`/`Esc`) + Gamepad (D-pad/Stick/`A`/`B`), camera 3D bay tới xe tương ứng và xoay xe khi chọn thẻ ở S-02, ghi `%LOCALAPPDATA%\AGVS\client-status.json` với `screen = "MAIN_MENU"`.
- Sửa `TrainingUI.QuitApplication()` và `ExploreController.Quit()`: bấm `Esc` ▸ **Thoát** hoặc màn kết quả ▸ **Thoát** ở các cảnh con (`F4D_Explore`, `F16D_Explore`, `Apron_T02`) quay về `MainMenu` thay vì đóng ứng dụng.
- Test: `MainMenuCatalogTests` (EditMode) và `MainMenuSmokeTests` (PlayMode).

**Cách test**
1. Mở `Assets/_AGVS/Scenes/Core/Bootstrap.unity` ▸ bấm **Play** → tự động nạp `MainMenu`, thấy nhà xưởng 3D có 2 xe F4D + F16D, camera xoay chậm, menu cột trái, thẻ tài khoản và thẻ Tiếp tục.
2. Chọn `[MainMenuController]` trong Hierarchy (`Systems/[MainMenuController]`), đổi **Mock Role** giữa `Trainee` (8 mục) và `Instructor` / `TrainingManager` (5 mục) → danh sách mục và thẻ tài khoản cập nhật ngay.
3. Chọn **Tìm hiểu phương tiện** → mở S-02 với 2 thẻ F4D và F16D; di chuột/phím qua từng thẻ thấy camera 3D bay tới xe đó và xe xoay nhẹ; bấm **Tìm hiểu xe** ở thẻ F4D → mở `F4D_Explore`; bấm `Esc` ▸ **Thoát** → quay lại `MainMenu`. Tương tự thử thẻ F16D → `F16D_Explore`.
4. Chọn **Học quy trình** → mở danh sách 19 kịch bản; chọn **T-02 Khởi động động cơ F4D** → vào `Apron_T02`; bấm `Esc` ▸ **Thoát** → quay lại `MainMenu`.
5. Thử các mục "Sắp có" (hiện toast), **Tham gia lớp** (nhập mã → báo "Chưa nối máy chủ"), **Cài đặt** (chỉnh âm lượng/đồ hoạ/độ nhạy chuột), **Thoát** (hộp xác nhận) và điều hướng bằng bàn phím `↑`/`↓`/`Enter`/`Esc`.
6. Chạy **Window ▸ General ▸ Test Runner** (EditMode + PlayMode) và **AGVS ▸ Kiểm tra cấu trúc dự án**.

### 2026-10-27 · merge LRN-T02 → /main/develop · Học quy trình T-02 Khởi động động cơ F4D (#114)

**Đã làm**: Merge `/main/develop/LRN-T02-learn-engine-start` (cs:57, cs:61, cs:63) vào `/main/develop` theo yêu cầu của Cao Thành Duy. Hợp nhất `Agent-Rules/01_PROJECT_RULES.md`, `03_PROGRESS.md` và `VehicleExploreBuilder.cs`.
**Cách test**: Mở `Assets/_AGVS/Scenes/Apron/Apron_T02.unity` ▸ Play, chờ đếm ngược 3s, thực hiện 8 bước khởi động động cơ F4D và kiểm tra màn kết quả gom lỗi; Test Runner EditMode + PlayMode Run All.

### 2026-10-27 · LRN-T02 · Học quy trình T-02 Khởi động động cơ F4D (lát dọc chế độ học)

**Đã làm**
- `AGVS.Vehicles.F4DCabinLogic` (logic thuần): cần số R/N/D, phanh tay, nguồn chính, chìa OFF/ON/START, đèn xông (3 s, thực
  tế 5–10 s), đề (nổ sau 1,2 s nếu số N + đèn xông tắt), đề > 30 s = đề hỏng → chìa về OFF + nghỉ 5 s (thực tế ≥ 20 s);
  mọi thao tác qua `Guard` (chế độ học chặn + giải thích).
- `AGVS.Scenarios`: `StepEngine` + `LearnStep`/`LearnQuestion`/`LearnMistake` (bước theo thứ tự BR-13, ghi lỗi, quay lại
  bước, câu hỏi, điểm tham khảo 100 − 5/lỗi); `F4DEngineStartLesson` = bài học LEARN của T-02 (8 bước M-095 §3.1 + luật sai:
  bật nguồn/xoay chìa khi chưa N + phanh tay, xoay chìa khi chưa bật nguồn, đề khi đèn xông sáng, thả chìa khi máy chưa nổ,
  đề quá 30 s quay lại bước); `LearnSessionRecord` lưu `%LOCALAPPDATA%\AGVS\sessions\<sessionId>.json` (mode LEARN,
  `exerciseVersionId` mock) + đánh dấu Đã học (PlayerPrefs `agvs.learned.T-02`). `ScenarioDefinition` bỏ `isChallenge`,
  thêm `manualReference`, `Configure`; asset `ScriptableObjects/Scenarios/SC_T02`.
- `AGVS.Training/Learn`: `F4DCabinView`, `CabinControl`, `LearnController`, `LearnUI` (gom lỗi trùng thành 1 dòng sổ ra/thu lại).
- Menu **AGVS ▸ Học quy trình ▸ Dựng cảnh T-02 Khởi động động cơ F4D** (`LearnT02SceneBuilder`): `Scenes/Apron/Apron_T02.unity`.
- Test: `F4DEngineStartLessonTests` (EditMode), `LearnT02SmokeTests` (PlayMode).

### 2026-10-27 · merge chuỗi F16D (#106, #108, #107, #112, #111, #113) → /main/develop

**Đã làm**: Merge `/main/develop/FEAT-lvs-anim-f16d-13-kiem-thu` (cs:66) vào `/main/develop` (mang theo `LVS-ANIM-F16D-06` đèn cs:52, `08` móc kéo cs:53, `07` gạt mưa/còi cs:56, `12` an toàn cs:59, `11` khoang động cơ DEUTZ cs:65, `13` kiểm thử khói 28 demo / 13 bộ phận cs:62+66). Dựng lại cảnh `F16D_Explore.unity` với giao diện bảng Xem chi tiết 2 tab từ `cs:60`.
**Cách test**: Mở `Assets/_AGVS/Scenes/Training/F16D_Explore.unity` ▸ Play ▸ Xem 360° ▸ thử các bộ phận có ▶ (khoang động cơ DEUTZ, đèn, móc kéo, gạt mưa, bình cứu hoả, chèn bánh, thùng nhiên liệu); Test Runner ▸ EditMode (65 test) + PlayMode (`F16DPartDemoSmokeTests`).
### 2026-10-27 · LVS-ANIM-F16D-01 · Xem hoạt động F16D — nguồn điện & khởi động + UI F4D cho F16D (Thái Minh Hoàng)

**Đã làm**
- Nhánh `/main/develop/FEAT-lvs-anim-f16d-01-nguon-dien` tách từ `/main/develop` cs:60 (đã có UI F4D: tab chi tiết, kéo giãn, tạm
  dừng / tốc độ demo, "Esc Cài đặt", vạch ngăn dải ảnh, icon ▶).
- **UI F4D cho F16D**: `ExploreUI` / `ExploreUI.Demo` / `UiResizable` vốn dùng chung, không có phần gắn cứng F4D → không phải tách
  thêm; chạy lại `F16DExploreBuilder` để UI mới lưu sẵn vào cảnh `F16D_Explore` (35 bộ phận 19/16). F4D không đổi.
- Nền "Xem hoạt động": `MotionAction.ScreenPage` (`MotionKind.ScreenPage`) — gán texture vào `_BaseMap` của màn (EDM, SPICER) qua
  MaterialPropertyBlock, trả lại khi demo xong; màn tắt (Lamp Dark) thì số vòng tua vẽ chồng ẩn theo.
- 2 demo (`F16DExploreCatalog.Power.cs`, catalog thành `partial`) cho khoá điện (F16D-051) và công tắc cắt mát (F16D-053); EDM,
  SPICER, phanh tay, cần số tự nhận qua demo liên quan:
  - "Đầu ca — khởi động động cơ" (M-096 §2.5.1 tr. 2-20 – 2-21, §2.3.2.12–13 tr. 2-9; 6 bước ~19 s): đóng cắt mát (OFF → ON 90° theo
    chiều kim đồng hồ, nhãn "24 V — ON") → phanh tay ON, cần số N (sáng phụ, SPICER tắt) → khoá ON: EDM logo 0,8 s → trang chính,
    đèn nhớt / sạc / phanh tay / lỗi hệ thống sáng thử 1,5 s, SPICER "N", LED D/F → START: vòng tua 0 → ~800 v/ph, thân xe rung →
    thả tay về ON: đèn nhớt + sạc tắt, còn phanh tay → lưu ý khoá khởi động N + chờ 20 s.
  - "Cuối ca — tắt máy" (§2.5.5 tr. 2-22; 3 bước ~9 s): N + phanh tay ON → khoá OFF, vòng tua về 0, EDM / SPICER tắt → ra hông xe
    xoay cắt mát ngược chiều kim đồng hồ về OFF.
- Trang màn hình: `T_F16D_Screen_EDM_Boot`, `_LampTest`, `_Run`, `T_F16D_Screen_Spicer_N` (script
  `AGVS_Model_3D/Vehicle/F16D/03_Textures/make_screen_pages.py`, đi từ `T_F16D_Screen_EDM_Home`, bố cục ảnh EDM M-096 §2.4.5–2.4.7).
- Model: `F16D_BatteryIsolator.fbx` (05 §5) — `Body_BatteryIsolator_Knob` / `_Base` thay `Battery Isolatcor Main` / `Base`; builder
  ẩn object cũ. PartInfo `PI_F16D_cat_mat`, `PI_F16D_khoa_dien` nạp lại từ danh mục (góc, vị trí, nguồn).
- Test PlayMode `F16DEngineDemoTests`: chạy 2 demo một lần, đủ bước, chìa + tay xoay cử động, EDM đổi trang, mọi thứ về như cũ,
  không còn chữ vòng tua; tay xoay mới có +Z ra ngoài; `AGVS_CAPTURE=<thư mục>` lưu ảnh bảng chi tiết + 4 khung hình demo + cận ổ khoá.

**Kiểm tra model** (đo bằng Unity / Blender): công tắc cắt mát nằm **hông phải** thân xe, dưới nắp khoang (0,991; 1,331; −0,131), không
ở đuôi xe; pivot cũ đã đúng tâm trục nhưng trục Z dọc xe, mesh tỉ lệ 0,0171. Đế Ø 34 mm, tay chữ L nhô 95 mm, quét bán kính 88 mm.
Nhãn in cạnh công tắc: OFF hướng 3 giờ, ON hướng 6 giờ (tư thế model), OFF → ON theo chiều kim đồng hồ. Khoá điện: vạch in OFF −35° /
ON 0° / START +32° so với phương đứng; chìa model nghiêng 14° về OFF → góc OFF +21°, ON −14°, START −46° quanh +Z local (Z chìa
hướng vào bảng; Unity hệ tay trái). Màn EDM 120 × 67,5 mm, UV 0..1, nhìn từ +Z local.

**Quyết định / khác task (làm theo giáo trình hoặc model)**
- Cắt mát ở hông phải (model), không phải đuôi xe — M-096 vị trí 21 không có ảnh.
- Không nổ máy: giáo trình (§2.5.1 tr. 2-21) ghi xoay khoá ngược chiều kim đồng hồ **về ON** chờ ≥ 20 s (task ghi "về OFF").
- Khoá khởi động N lấy từ §2.3.2.13 tr. 2-9. Góc chìa theo vạch in (35° / 32°), không phải 45° / 90°.
- Giáo trình chỉ ghi "một số đèn tín hiệu sẽ sáng" → bộ đèn sáng thử (nhớt, sạc, phanh tay, lỗi hệ thống), vòng tua 800, rung,
  thời gian logo / kiểm tra đèn ghi "giá trị minh hoạ". Bước đóng cắt mát đầu ca suy từ §2.5.5 + §2.4.12 (§2.5.1 không ghi).
- `.blend` gốc F16D không có trên máy → FBX riêng thay vì xuất lại `F16D.fbx` (nhánh F16D-06… cũng sửa `F16D.fbx`, tránh xung đột nhị phân).
- Editor tắt → biên dịch, dựng cảnh, Test Runner bằng Unity batchmode.

**Cách test**: mở `Scenes/Training/F16D_Explore.unity` ▸ Play ▸ "Xem 360°": dải ảnh có vạch ngăn, thanh dưới "Esc Cài đặt"; danh
sách trái có icon ▶ ở "Công tắc cắt mát". Bấm công tắc cắt mát (hông phải) ▸ R: bảng chi tiết 2 tab, cột trái ảnh + thông số; tab
"Xem hoạt động 2" có 2 thẻ "Đầu ca…", "Cuối ca…". Bấm "Đầu ca": camera ra hông phải, tay xoay quay từ ngang (OFF) xuống (ON), nhãn
"24 V — ON"; camera vào cabin, phanh tay + cần số sáng phụ; chìa xoay tới vạch ON, EDM logo rồi trang chính có 4 đèn đỏ / vàng, SPICER
"N"; START: số vòng tua chạy lên ~800, xe rung; thả tay: đèn nhớt + sạc tắt; lưu ý vàng. Thử ‖, ×2, Esc giữa chừng → về như cũ.
C ▸ bấm ổ khoá điện ▸ R ▸ "Cuối ca — tắt máy": chìa về OFF, EDM / SPICER tắt, camera ra hông xe, tay xoay về ngang. Mở F4D_Explore:
như cũ. Test Runner EditMode 48/48, PlayMode 12/12; AGVS ▸ Kiểm tra cấu trúc dự án hợp lệ.

**Ảnh hưởng Agent-Rules**: 01 §4 (`ScreenPage`, `PrepareVehicle` F16D), 05 §5 (công tắc cắt mát F16D, trang màn hình, hướng xoay
Unity tay trái).

**Gợi ý cho người làm tiếp**: merge cùng các nhánh F16D-06/07/08/12/13 → `F16DExploreCatalog.cs` (cả hai thành partial) và cảnh
`F16D_Explore` sẽ xung đột: lấy bản của một bên rồi chạy lại menu AGVS ▸ Tìm hiểu xe F16D; cập nhật danh sách `Expected` trong
`F16DPartDemoSmokeTests` (nhánh 13) thêm 2 demo này. Khi làm lại `.blend` gốc: gộp `Body_BatteryIsolator_*`, đặt chìa thẳng ở ON.


### 2026-10-27 · merge FEAT-lvs-f4d-ui-detail-tabs → /main/develop · UI chi tiết + 02/03/04 + UI demo

**Đã làm**: Theo [Merge] của Thái Minh Hoàng: merge `/main/develop/FEAT-lvs-f4d-ui-detail-tabs` (cs:58) vào `/main/develop`.
Nhánh mang theo cả LVS-ANIM-F4D-02 (cần số), 03 (phanh tay), 04 (bàn đạp), FEAT-lvs-f4d-ui-demo-speed. Không xung đột.
**Cách test**: như các mục dưới (FEAT-lvs-f4d-ui-detail-tabs, LVS-ANIM-F4D-04, 03, 02, FEAT-lvs-f4d-ui-demo-speed).

### 2026-10-27 · FEAT-lvs-f4d-ui-detail-tabs (bổ sung) · Tab chỉ đổi cột phải, cột trái giữ nguyên (Thái Minh Hoàng)

**Đã làm**: Theo ảnh phác của Hoàng: cột trái bảng Xem chi tiết (ảnh + thông số) **luôn hiện, không đổi theo tab**; 2 tab chuyển
lên đầu **cột phải**, chia đôi bề rộng, dạng ô có viền + icon tròn ("i" Thông tin, ▶ Xem hoạt động + số demo); tab đang chọn
viền / chữ / icon màu nhấn, nền nhấn nhạt. Tab Thông tin = chữ (tác dụng, vị trí, cách dùng, kiểm tra, lưu ý); tab Xem hoạt động =
thẻ demo (tối thiểu 250 px / thẻ → 2 cột ở cỡ mặc định). Dòng nguồn giữ dưới đáy. Sprite viền tab `T_UI_ro4_1p5`.
**Cách test**: như mục dưới; thêm: bấm qua lại 2 tab → ảnh + bảng thông số bên trái đứng yên, chỉ cột phải đổi. Test Runner
EditMode 48/48, PlayMode 11/11.
**Ảnh hưởng Agent-Rules**: không.
**Bổ sung 2**: 2 tab cùng bề rộng + khe với 2 cột thẻ demo bên dưới (thẳng hàng); dòng thông số quá dài (vd. ổ khoá điện "Đèn xông
(hâm nóng)" — "Cuộn dây, cạnh đồng hồ nhiên liệu") thì giá trị xuống dòng dưới, căn phải. Sửa `LayoutDetail` tính bề rộng theo cả
vùng nội dung (trước lấy cột phải, tự co theo chính nó). Test `F4DDetailPanelTests` chụp thêm ổ khoá điện.

### 2026-10-27 · FEAT-lvs-f4d-ui-detail-tabs · Bảng Xem chi tiết có tab, kéo giãn, phóng to (Thái Minh Hoàng)

**Đã làm**
- Nhánh `/main/develop/FEAT-lvs-f4d-ui-detail-tabs` tách từ `FEAT-lvs-anim-f4d-04-ban-dap` (cs:50 — đã gồm 03, 02 và UI demo).
- Danh sách bộ phận (trái): tên dài **mờ dần** ở mép phải trước icon ▶ (khung cắt `RectMask2D` có softness ngang) thay vì chạy
  xuống dưới icon.
- Bảng Xem chi tiết (R): bỏ lưới nút "Xem hoạt động" dưới bảng thông số; thêm **2 tab** dưới tiêu đề — "Thông tin" (ảnh, thông số,
  nội dung, nguồn) và "▶ Xem hoạt động" (số demo; chỉ hiện khi bộ phận có demo). Tab Xem hoạt động: mỗi demo một thẻ (nút ▶, tên,
  số bước, thời lượng, danh sách bước, nguồn, phím V / B ở Khám phá tự do), lưới 1–3 cột theo bề rộng bảng, cuộn được. Mở bảng
  luôn ở tab Thông tin.
- Bảng **kéo giãn 8 hướng** (4 cạnh + 4 góc, vạch / chấm màu nhấn khi rê chuột) tới kín màn hình, tối thiểu 720 × 460; **kéo thanh
  tiêu đề để dời**; nút phóng to (cạnh nút ×) hoặc **bấm đúp thanh tiêu đề** → kín màn hình ↔ thu về đúng kích thước / vị trí
  trước đó (chưa chỉnh thì 1060 × 700). Kích thước giữ giữa các lần mở trong cảnh. Bố cục bên trong co giãn theo bảng (cột ảnh +
  thông số rộng 42 %, ảnh giữ tỉ lệ 420 : 236, cột trái cuộn được khi bảng thấp).
- `UiResizable` + `UiResizeHandle` (Training) dùng lại được cho bảng khác. Cảnh dựng trước (F16D, cần kéo, dolly) thiếu giao diện
  mới → `ExploreUI.Awake` tự dựng lại lúc chạy.
- Test PlayMode `F4DDetailPanelTests` (tab theo demo, phóng to / thu về, ép kích thước tối thiểu / màn hình). Biến môi trường
  `AGVS_CAPTURE=<thư mục>` thì test lưu ảnh bảng để rà giao diện.

**Quyết định**: Ảnh tham chiếu trong yêu cầu không mở được từ máy làm việc → làm theo mô tả chữ: "tab vàng phải" = tab Xem hoạt động
(màu nhấn khi chọn), "tab vàng trái" = tab Thông tin. Icon phóng to vẽ bằng 4 vạch (sprite viền bo góc ở cỡ 14 px bị lấp ruột).
Editor tắt → biên dịch, dựng cảnh, Test Runner bằng Unity batchmode.

**Cách test**: mở `Scenes/Training/F4D_Explore.unity` ▸ Play ▸ "Xem 360°": danh sách trái, dòng có icon ▶ (vd. "Bánh trước & nhíp")
tên dài mờ dần trước icon. C ▸ bấm "Cần phanh tay" ▸ R: bảng có tab "Thông tin" (đang chọn, gạch chân cam) và "▶ Xem hoạt động 6";
không còn nút demo dưới bảng thông số. Bấm "Xem hoạt động" → 6 thẻ demo 3 cột; bấm thẻ "Nhả phanh tay" → bảng đóng, demo chạy.
Mở lại R: rê chuột lên mép / góc bảng → vạch cam; kéo góc dưới phải → bảng to / nhỏ (không nhỏ hơn ~720 × 460, không ra ngoài màn
hình), lưới demo đổi số cột; kéo vùng tiêu đề → dời bảng. Bấm nút ô vuông cạnh × → kín màn hình, icon thành 2 ô chồng; bấm lại → về
đúng kích thước vừa kéo. Bấm đúp vùng tiêu đề cũng vậy. Đóng, mở bộ phận khác (vd. "Khung xe & thân vỏ"): giữ kích thước, không có
tab Xem hoạt động. Test Runner EditMode 48/48, PlayMode 11/11.

**Ảnh hưởng Agent-Rules**: 01 §4 (Training: UiResizable, UiResizeHandle).

**Gợi ý cho người làm tiếp**: chạy lại menu dựng cảnh F16D / cần kéo / dolly để giao diện mới được lưu sẵn vào cảnh (hiện tự dựng lúc chạy).

### 2026-10-27 · LVS-ANIM-F4D-04 · Xem hoạt động F4D — Bàn đạp ga & phanh (Thái Minh Hoàng)

**Đã làm**
- Nhánh `/main/develop/FEAT-lvs-anim-f4d-04-ban-dap` tách từ `FEAT-lvs-anim-f4d-03-phanh-tay` (cs:49 — đã gồm UI mới + 02).
- Demo "Phanh" (bàn đạp phanh F4D-020; M-095 §2.3.2.5 tr. 2-6, §3.2 Lưu ý, §3.4 tr. 3-2, 4-6; 5 bước): nhả ga, chuyển chân
  phải sang phanh (lưu ý vàng "chỉ dùng một chân phải") → đạp phanh tăng dần (20°, ease-in) → camera sau xe: đèn phanh sáng
  đỏ → thả phanh, bàn đạp tự hồi, đèn tắt → lưu ý "bàn đạp mềm, không hồi, phanh lệch → ngừng dùng; kéo moóc quãng dừng dài hơn".
- Demo "Ga" (bàn đạp ga F4D-019; §3.2–3.3; 4 bước): số D, nhả phanh tay và phanh chân (cần số, phanh tay sáng phụ) → đạp ga
  từ từ (15°), vòng tua LCD 800 → 1.800 v/ph (minh hoạ) → camera sau xe: hai bánh sau (cầu chủ động) quay nhanh dần, nhãn "Tốc
  độ tối đa 27 km/h" → nhả ga, bánh quay chậm dần rồi dừng, vòng tua về 800.
- `PressBrake` dùng chung: thay động tác đạp phanh tạm trong demo "Chọn số" (02) và "Gài phanh tay" (03), hành trình 20°.
- Demo liên quan tự hiện: bàn đạp phanh có Phanh · Ga · Chọn số · Gài phanh tay; bàn đạp ga có Ga · Phanh; bánh sau có Ga ·
  Gài phanh tay; đèn hậu có Phanh · Chọn số; màn hình có Ga · Khởi động · Tắt máy.
- Test PlayMode `F4DPedalDemoTests` (2 demo: đủ bước, bàn đạp đạp, bánh sau quay khi ga, mọi thứ về như cũ).

**Kiểm tra model** (không sửa FBX): `Interior_Pedal_01` (phanh) là bàn đạp **treo** — cần dài 0,34 m từ dưới táp-lô xuống, pivot
object ở mép dưới mặt đạp → xoay quanh bản lề đầu trên cần (0; 0,306; 0,208 local), trục X. `Interior_Pedal_02` (ga) là bàn đạp
**đặt sàn** — tấm gân 74 × 194 mm nghiêng ~25°, pivot ở tâm tấm → xoay quanh mép dưới – sau (gót) (0; −0,045; −0,095), trục X.
Đèn hậu: mỗi cụm 2 ô đỏ `Tail_01/02` cùng `M_F4D_Light_Red`, **không tách đèn phanh** → khi phanh cả 8 ô đỏ sáng mạnh (ghi trong
PartInfo bàn đạp phanh). `Wheel_RL/RR` pivot ở tâm trục (Ø 0,64 m).

**Quyết định**: Biểu tượng "chân phải" trong mô tả task chưa có asset → thay bằng lưu ý vàng trên bảng chú thích. Bánh sau quay
bằng `Rotate` có ease (nhanh dần / chậm dần) thay cho `Spin` (tốc độ không đổi).

**Cách test**: mở `Scenes/Training/F4D_Explore.unity` ▸ Play ▸ "Xem 360°" ▸ C ▸ "Bàn đạp phanh" ▸ Xem chi tiết ▸ "Phanh": bàn
đạp ga nhả, lưu ý vàng chân phải; bàn đạp phanh lún về trước (cam), nhãn "Phanh chân: ĐẠP"; camera ra sau xe, 8 ô đèn đỏ sáng;
thả phanh, đèn tắt. "Bàn đạp ga" ▸ Xem chi tiết ▸ "Ga": cần số D, phanh tay nhả; bàn đạp ga lún, vòng tua lên ~1.800; camera
ra sau, bánh sau quay nhanh dần, nhãn 27 km/h; nhả ga bánh dừng. "Cần số" ▸ "Chọn số": bàn đạp phanh lún (20°). Test Runner
EditMode + PlayMode Run All.

**Ảnh hưởng Agent-Rules**: không.

**Gợi ý cho người làm tiếp**: khi làm lại `.blend` gốc F4D: dời pivot hai bàn đạp về bản lề; tách đèn phanh (vd. `Tail_02` riêng
material) nếu muốn đèn kích thước và đèn phanh khác nhau.

### 2026-10-26 · LVS-ANIM-F4D-03 · Xem hoạt động F4D — Phanh tay + demo liên quan ở mọi bộ phận (Thái Minh Hoàng)

**Đã làm**
- Nhánh `/main/develop/FEAT-lvs-anim-f4d-03-phanh-tay` tách từ `FEAT-lvs-f4d-ui-demo-speed` (cs:48, UI mới) và **gộp nhánh
  `FEAT-lvs-anim-f4d-02-can-so` (cs:44)** — demo gài phanh tay cần bàn đạp phanh + cần số N. Merge mang cả hai nhánh đó.
- Demo "Nhả phanh tay" (M-095 §3.2 tr. 3-2, 4 bước): ấn nút đầu cần → hạ cần hết → thả nút, đèn phanh tay (vị trí 10) tắt →
  lưu ý "đèn vẫn sáng sau khi nhả → dừng, kiểm tra phanh". Demo "Gài phanh tay" (§3.4 tr. 3-2, Ch.7 tr. 7-2, 5 bước): đạp phanh
  chân, cần số N → ấn nút → kéo cần lên hết → thả nút, đèn phanh sáng, nhãn "Phanh tay: GÀI" → camera ra sau xe, hai bánh sau
  sáng phụ, lưu ý "Không dùng phanh tay để hãm xe hoặc khi xe chưa dừng hẳn".
- **Demo liên quan** (yêu cầu 26/10): `VehicleExploreBuilder.ShareRelatedDemos` — bộ phận có chuyển động (trừ chuyển động chỉ
  đặt trạng thái), được tô sáng hoặc có nhãn trong demo của bộ phận khác thì cũng có demo đó (demo của chính nó trước). Vd. cần
  số: Chọn số · Gài phanh tay · Khởi động động cơ · Tắt máy; phanh tay: 5 demo; đèn cảnh báo: 5 demo. Icon ▶ ở danh sách theo đó.
- Bảng Xem chi tiết: nút "Xem hoạt động" thành **lưới 2 cột, tối đa 6 nút**, bảng tự cao thêm khi nhiều nút (không đè dòng nguồn).
- `PartDemoPlayer`: xoay + dời trên **cùng một object ghép được** (trước đây phần sau ghi đè phần trước) — nút phanh tay vừa ấn
  vào vừa xoay theo cần.
- Test PlayMode `F4DHandBrakeDemoTests` (2 demo, cần xoay, nút ấn, về như cũ, cần số có demo gài phanh tay); sửa
  `F4DGearDemoTests` (demo đầu là "Chọn số"), `F4DEngineDemoTests` (≥ 2 demo, chạy 2 demo đầu).

**Kiểm tra model** (không sửa FBX): `Interior_HandBrake_Lever` pivot ở **giữa thân cần** (cao 0,930 m), không ở chốt → xoay quanh
chốt riêng ở đáy cần trong `_Base` (cao 0,818 m, z −0,687), trục X local; model để cần ở tư thế GÀI (ngả trước ~22° so với
phương đứng). Hạ 35° thì đầu cần chạm hộp cần số → dùng **30°** (giá trị minh hoạ). `Interior_HandBrake_Button` là object riêng ở
đầu cần (Ø ~14 mm), không phải con của cần → xoay cùng quanh chốt; ấn 8 mm dọc trục cần (0,057; 0,922; 0,385) (giá trị minh hoạ).
Cần dài ~18 cm.

**Quyết định**: Merge nhánh 02 thì cảnh `F4D_Explore` bị UVC ghép chữ thành 2 bộ `[Explore]` (70 VehiclePart) → lấy bản cs:48
rồi chạy lại builder. Unity Editor tắt giữa chừng → biên dịch, dựng cảnh, chạy Test Runner bằng Unity batchmode.

**Cách test**: mở `Scenes/Training/F4D_Explore.unity` ▸ Play ▸ "Xem 360°" ▸ C: danh sách trái có icon ▶ ở cần số, phanh tay,
bàn đạp phanh, đèn báo… Bấm "Cần phanh tay" ▸ Xem chi tiết: 5 nút (Nhả, Gài, Chọn số, Khởi động, Tắt máy) lưới 2 cột, bảng cao
thêm. "Nhả phanh tay": nút lún vào, cần hạ về trước (cam), nhãn "Phanh tay: NHẢ", camera từ trên thấy đèn phanh tay tắt. "Gài
phanh tay": bàn đạp phanh lún, cần số N sáng phụ, cần kéo lên, đèn sáng, camera ra sau xe bánh sau sáng phụ. Xong cần, nút về
như cũ. Bấm "Cần số" ▸ Xem chi tiết: có "Gài phanh tay". Test Runner EditMode + PlayMode Run All.

**Ảnh hưởng Agent-Rules**: không.

**Gợi ý cho người làm tiếp**: LVS-ANIM-F4D-04 (#88) thay bàn đạp phanh tạm (`BrakePivot`/`BrakePress`) bằng action chung; demo
mới tự hiện ở mọi bộ phận tham gia, nên đặt `.Silent()` cho chuyển động chỉ để dựng trạng thái (không muốn bộ phận đó nhận demo).

### 2026-10-26 · LVS-ANIM-F4D-02 · Xem hoạt động F4D — Cần số D/L/N/R (Thái Minh Hoàng)

**Đã làm**
- Demo "Chọn số" trên cần số (F4D-018, `F4DExploreCatalog.GearDemo`, 7 bước ~18,5 giây; M-095 §2.3.2.3 tr. 2-4, §3.2–3.4
  tr. 3-2, Ch.7 tr. 7-2): đạp phanh chân → N→D (đèn D) → D→L (đèn L) → về N rồi sang R (đèn R + 4 đèn lùi trắng) → camera
  ra sau xe xem đèn lùi → R→N, đèn lùi tắt, gài phanh tay (đèn phanh tay sáng, cần phanh tay sáng phụ) → lưu ý an toàn
  "Không đổi hướng khi xe còn đang chuyển động. Số hiển thị không đúng → không cho xe chạy." Máy coi như đang chạy (LCD
  800 v/ph như demo Tắt máy). Bước 4 trong mô tả task tách làm 2 (cabin + sau xe) vì đèn lùi không thấy từ cabin.
- Nhấn bàn đạp phanh `Interior_Pedal_01`: **tạm** trong demo này (LVS-ANIM-F4D-04 #88 chưa có) — xoay 10° quanh đầu trên cần
  bàn đạp, ghi "giá trị minh hoạ"; #88 làm xong thì thay bằng action chung.
- **Đèn báo số L** (model thiếu): script Blender `AGVS_Model_3D/Vehicle/F4D/02_Blender/build_dash_gear_l.py` đi từ `F4D.fbx`
  → `Art/Models/Vehicles/F4D/Src/F4D_DashGearL.fbx` (`Dash_Gear_L`, cùng kiểu chữ nổi D: cao 8,7 mm, nét 2,0 mm, dày 0,68 mm;
  bên trái D cách 17 mm như D–N, nâng 3,1 mm lên viền mặt đồng hồ vì ô kính D N R chỉ vừa 3 chữ). `VehicleExploreSpec.PrepareVehicle`
  (mới) → `F4DExploreBuilder` gắn `Dash_Gear_L` vào `F4D/Dashboard` trong cảnh mỗi lần chạy menu. Ghi chú + số liệu:
  `AGVS_Model_3D/Vehicle/F4D/04_Docs/F4D_DashGearL_Notes.md`, `F4D_DashGearL_parts.csv`.
- PartInfo `PI_F4D_can_so` (nguồn + minh hoạ), `PI_F4D_den_bao` (L, D, N, R; ghi chú đèn L) sửa bằng SerializedObject.
- Test PlayMode `F4DGearDemoTests` (chạy demo 1 lần: đủ 7 bước, cần tới ±17°, bàn đạp nhấn, cần/bàn đạp/đèn số/đèn lùi về
  như cũ).

**Kiểm tra model** (không sửa `F4D.fbx` — `.blend` gốc không có trên máy): `Interior_GearLever` pivot ở **núm** (cao 1,008 m),
không ở chân → demo xoay quanh tâm riêng = khớp chân cần trong `_Base` (cao 0,81 m, dưới mặt khe 0,10 m), trục X local. Khe trên
`_Base` dài 81 mm (trục Z, rộng 18 mm), tấm `_Plate` in L D N R từ trước ra sau; tâm chữ so với cần L +39 / D +14 / N −11 /
R −36 mm, cần Ø ~19 mm ở chân chỉ đi ±31 mm → **góc nấc: L +17°, D +8°, N −6°, R −17°** (L, R ở hai đầu khe). Model để cần giữa
khe (giữa D và N) → demo đặt về N lúc đầu. `Interior_Pedal_01` là bàn đạp treo nhưng pivot ở mép dưới → xoay quanh đầu trên
cần (0; 0,306; 0,208 local). Đèn lùi `Light_Rear*_Reverse` dùng `M_F4D_Light_White` (Lit, trong suốt alpha 0,28): phát sáng bật
được qua MaterialPropertyBlock nhưng bị nhân alpha → đặt cường độ 13.

**Quyết định**: Đèn L làm FBX riêng như bánh xẹp (không xuất lại `F4D.fbx` từ FBX). Không sửa nền `PartDemoPlayer` (tránh xung
đột với nhánh 06 đèn chưa merge).

**Cách test**: mở `Scenes/Training/F4D_Explore.unity` ▸ Play ▸ "Xem 360°" ▸ C (cabin) ▸ bấm cần số → thẻ F4D-018 có
"Xem hoạt động · Chọn số · 7 bước" ▸ bấm → bước 1 bàn đạp phanh cam lùi về trước, nhãn "Phanh chân: ĐẠP", bảng đồng hồ chỉ sáng
N; bước 2 cần ngả về trước tới D, đèn N tắt, D sáng; bước 3 tới L (đầu khe), đèn L (bên trái D) sáng; bước 4 cần về N rồi ra
sau tới R, đèn R sáng; bước 5 camera ra sau xe, 4 đèn lùi trắng sáng; bước 6 về cabin, cần về N, đèn lùi tắt, đèn phanh tay
sáng; bước 7 lưu ý vàng. Xong: cần, bàn đạp về như cũ, đèn tắt, quay lại cabin, thẻ mở lại. Esc giữa chừng → dừng, về như cũ.
Nhìn bảng đồng hồ từ ghế lái: hàng chữ L D N R. Test Runner PlayMode `F4DGearDemoTests` + Run All.

**Ảnh hưởng Agent-Rules**: 01 §4 (Editor: `PrepareVehicle`); 05 §5 (object còn thiếu → FBX riêng).

**Gợi ý cho người làm tiếp**: LVS-ANIM-F4D-04 (#88) thay `BrakePivot`/`BrakePress` tạm trong `F4DExploreCatalog` bằng action
bàn đạp chung; LVS-ANIM-F4D-03 (#87) làm cần phanh tay cử động (bước 6 hiện chỉ sáng đèn). Khi làm lại `.blend` gốc F4D: gộp
`Dash_Gear_L`, dời pivot cần số về chân + đặt ở N, pivot bàn đạp phanh lên đầu cần (xem `F4D_DashGearL_Notes.md`).

### 2026-10-26 · FEAT-lvs-f4d-ui-demo-speed · UI tìm hiểu xe F4D: tạm dừng + tốc độ demo, gợi ý gọn, dải ảnh có vạch ngăn (Thái Minh Hoàng)

**Đã làm**
- "Xem hoạt động": cụm nút bên phải bảng chú thích — **tạm dừng** (‖ ↔ ▶, phím Space cũng được) và **tốc độ** (icon đồng hồ
  + "×1"; bấm để ẩn / hiện thanh tốc độ), **thanh trượt dọc 4 nấc** ×2 (trên) · ×1,5 · ×1 · ×0,5 (dưới), bấm chữ nấc cũng
  chọn được. Vào cảnh luôn ×1; tốc độ giữ nguyên giữa các lần xem trong cùng cảnh, tạm dừng tự bỏ khi xem lần mới.
- `PartDemoPlayer`: `SetPaused` / `SetSpeed` (Sequence PrimeTween `isPaused` / `timeScale`), đồng hồ riêng của demo
  (`StepElapsed` không dùng `Time.time` nữa) → chú thích, nhãn, tiến độ, đếm ngược đứng yên khi tạm dừng và chạy theo tốc độ.
- Thanh gợi ý phím: "Esc Tạm dừng / cài đặt" (Xem 360°) và "Esc Tạm dừng" (Khám phá tự do) → **"Esc Cài đặt"**.
- Dải ảnh bộ phận (Xem 360°): bên phải chừa bằng bên trái (không tràn sang phải, thẳng hàng thanh gợi ý), thêm **vạch ngăn**
  hai đầu; ô cuộn tới vạch thì bị cắt.
- Dựng lại UI cảnh `F4D_Explore` (menu AGVS ▸ Tìm hiểu xe F4D).
- (bổ sung) Nút "Xem hoạt động" **chuyển từ thẻ bộ phận sang bảng Xem chi tiết** (R): dưới bảng thông số, xếp ngang (tối đa 2
  demo, phím V / B). Thẻ ngắn lại. Danh sách bộ phận bên trái có **icon ▶** (vòng tròn cam) ở dòng bộ phận có hoạt động.
  V / B vẫn chạy demo khi thẻ hoặc bảng chi tiết đang mở.

**Quyết định**: Chỉ dựng lại cảnh F4D (theo yêu cầu). `ExploreUI` dùng chung nên F16D / cần kéo / dolly sẽ có các thay đổi
này khi chạy lại menu dựng cảnh của chúng; trước đó cảnh cũ vẫn chạy bình thường (thiếu cụm nút thì bỏ qua). Sửa
`PartDemoPlayer` có thể đụng nhánh LVS-ANIM-F4D-06…11 chưa merge — xử lý khi merge.

**Cách test**: mở `Scenes/Training/F4D_Explore.unity` ▸ Play ▸ "Xem 360°": thanh dưới ghi "Esc Cài đặt"; dải ảnh có vạch
mảnh hai đầu, cuộn sang phải ô bị cắt ở vạch phải (không tràn tới mép màn hình). C ▸ bấm vô-lăng ▸ Xem hoạt động: bên phải
bảng chú thích có nút ‖ và nút đồng hồ "×1", thanh dọc ×2/×1,5/×1/×0,5 (núm ở ×1). Bấm ‖ → mọi thứ đứng yên, nút thành ▶,
thanh tiến độ dừng; bấm ▶ (hoặc Space) chạy tiếp. Kéo núm lên ×2 → demo nhanh gấp đôi, chữ dưới đồng hồ "×2"; bấm "×0,5" →
chậm lại. Bấm đồng hồ → thanh tốc độ ẩn / hiện. Xong demo, xem demo khác: vẫn tốc độ đã chọn, không bị dừng. Thoát Play, Play
lại: ×1. Esc khi đang tạm dừng → dừng demo, bộ phận về như cũ. Danh sách trái: vô-lăng, ổ khoá điện có icon ▶; bấm ổ khoá điện → thẻ không còn nút Xem hoạt động; R → bảng chi tiết có 2 nút
"Khởi động động cơ" / "Tắt máy" dưới bảng thông số, bấm nút → đóng bảng, demo chạy.

**Ảnh hưởng Agent-Rules**: không.

**Gợi ý cho người làm tiếp**: chạy lại menu dựng cảnh F16D / cần kéo / dolly để có giao diện mới; PlayMode test hiện có
(`F4DSteeringDemoTests`, `F4DEngineDemoTests`) đọc `StepElapsed` theo đồng hồ demo — vẫn đúng ở ×1.


### 2026-10-26 · LVS-ANIM-F4D-09 (#93) v2 · Vẽ lại khoang động cơ F4D theo ảnh M-095 tr. 4-5

**Đã làm**
- Nhánh `FEAT-lvs-anim-f4d-09-dong-co-v2` từ cs:40. Ảnh tham chiếu lấy từ M-095 (Drive), trang 4-5 "Xe đầu kéo BLISSFOX
  F4D": `AGVS_Model_3D/Vehicle/F4D/04_Docs/ref_M095_tr4-5_khoang_may.png`.
- Model (`f4d_patch_engine_v2.py`, đọc `stages/F4D_4_wipers.fbx` → `stages/F4D_5_engine_v2.fbx`): vẽ lại 9 bộ phận cũ (giữ tên)
  + thêm `Engine_ValveCover`, `_InjectorLines`, `_Alternator`, `_FuelFilter_1/_2`, `_BrakeBooster`, `_RadiatorCap`,
  `_IntakeHose`, `_Battery` — bố trí theo ảnh (trái ảnh = phải xe): két nhôm rộng gần hết khoang + nắp vàng trái xe; khối máy
  đen đặt dọc, 4 ống cao áp bạc toả sang trái; máy phát bạc trước – phải; vách lửa: 2 lọc nhiên liệu, bầu trợ lực phanh +
  bình dầu phanh, bình nước phụ trắng; ắc-quy đen phải xe; bình trợ lái tròn màu đồng trước – phải; lọc gió + ống hút gió đen
  trái xe. 6.244 tam giác. `Body_Hood_Prop` → 2 ty chống khí `Body_Hood_Strut_L/R` (+ `_Rod`, + giá `StrutMount`). Object khác
  không đổi (đối chiếu từng object).
- Material mới `M_F4D_Engine_Alu`, `M_F4D_Engine_Brass` (+ remap `F4D.fbx.meta`; Brass có `_EMISSION` để nháy);
  `M_F4D_Engine_Block` tối lại (0,05) như ảnh.
- `EngineBayDemo`: bước mở / đóng nắp có 2 ty chống đi theo (`HoodStruts`: thân −33,6°, cần trượt 0,259 m — đầu cần bám
  điểm bắt dưới nắp, lệch 0,3 mm ở 40°); camera bước que thăm / dây cua-roa theo vị trí mới.
- Test: `F4DEngineExtinguisherModelTests` (EditMode: đủ 18 bộ phận, nằm trong khoang ±0,72 / sàn / vách lửa / tấm trước;
  ty chống bám nắp mở 40° L + R), `F4DEngineExtinguisherDemoTests` (ty chống xoay, cần duỗi).
- Ảnh so sánh cùng góc: `04_Docs/F4D_engine_v2_vs_M095.png` (`02_Blender/render_engine_v2.py`).

**Quyết định**: Giữ 9 tên cũ để demo #93 không đổi luồng. Khoang model rộng hơn xe thật nên còn chỗ trống; chi tiết ống/dây nhỏ
lược bớt (ảnh nhỏ, mờ); lọc gió bị che trong ảnh — vị trí ở vách trái là suy đoán.

**Cách test**: EditMode 58/58, PlayMode 20/20. `F4D_Explore` ▸ Play ▸ Xem 360° ▸ bấm nắp máy ▸ "Xem hoạt động · Kiểm tra
khoang động cơ hằng ngày": nắp mở, 2 ty chống duỗi theo, khoang máy giống ảnh M-095 tr. 4-5; que thăm (phải khối máy) rút lên
2 lần; bình nước phụ, bình trợ lái (đồng), bình dầu phanh nháy lần lượt; dây cua-roa sáng, võng; đóng nắp, ty chống co lại.

**Ảnh hưởng Agent-Rules**: 05 §5 (khoang máy v2, ty chống khí, `M_F4D_Engine_Alu/Brass`).

**Gợi ý cho người làm tiếp**: giảng viên so ảnh `F4D_engine_v2_vs_M095.png`; muốn khớp hơn cần ảnh khoang máy độ phân giải cao
(nhiều góc) hoặc số đo khoang thật.

### 2026-10-26 · LVS-ANIM-F4D-11 (#95) · Kiểm thử khói mọi "Xem hoạt động" F4D

**Đã làm**: Nhánh `FEAT-lvs-anim-f4d-11-kiem-thu` từ cs:39 (gạt mưa #91). Test PlayMode `F4DPartDemoSmokeTests` (3): đủ 12
bộ phận có demo (danh sách cố định trong test), mỗi demo có tên, nguồn, chú thích từng bước, mọi object tìm thấy; chạy hết
12 demo liên tiếp ở 4× bằng `F4DDemoTestRunner` (thứ tự bước, transform / emission về như cũ, không còn hiệu ứng); dừng
giữa chừng từng demo (như bấm Esc) → Finished(false), mọi thứ về như cũ. `F4DDemoTestRunner.EmissionOf` mở `internal`.
05 §5 thêm bảng tổng hợp bộ phận cử động F4D. Việc kiểm thử tay + giảng viên rà: mục "Đang mở".
**Cách test**: Test Runner ▸ PlayMode ▸ `F4DPartDemoSmokeTests` ▸ Run (~45 giây) → 3/3; Run All: EditMode 56/56,
PlayMode 20/20.
**Ảnh hưởng Agent-Rules**: 03 (Đang mở), 05 §5.
**Gợi ý cho người làm tiếp**: thêm demo F4D mới → thêm id vào `ExpectedDemos` của `F4DPartDemoSmokeTests`.

### 2026-10-26 · LVS-ANIM-F4D-07 (#91) · Xem hoạt động: gạt mưa, phun nước rửa kính, quạt cabin

**Đã làm**
- Nhánh `FEAT-lvs-anim-f4d-07-gat-mua` từ cs:38 (móc kéo #92).
- Model (`f4d_patch_wipers.py`, đọc `stages/F4D_3_hitch.fbx` → `stages/F4D_4_wipers.fbx`): thêm `Body_Washer_Nozzle_L/R`
  (15 × 10 mm, dưới chân kính chắn gió, con của `Body`, pivot đầu vòi). 296 object; object cũ không đổi.
- Kiểm tra model (không sửa): mô-tơ gạt mưa ở **mép trên** kính, cần treo xuống, pivot `Wiper_Front_Arm` /
  `Wiper_Rear_Motor` (cần gạt sau) nằm trong hộp che = trục mô-tơ, lưỡi là con của cần; quét 90° quanh pháp tuyến kính
  không ra ngoài khung kính. `Equip_Fan_Blades` sẵn pivot tâm trục, quay +Z local.
- `F4DExploreCatalog` (4 nội dung của issue gom vào 3 bộ phận có sẵn — mỗi bộ phận 1 demo, giữ 35 bộ phận):
  **Gạt mưa kính trước & sau** (gat_mua, 4 bước: công tắc 19 · gạt trước 3 nhịp · tắt 19, bật 22 + gạt sau 3 nhịp · tắt 22);
  **Phun nước rửa kính** (cong_tac_gat_mua, 3 bước: giữ 20 · 2 tia nước + gạt 2 nhịp, lưu ý "Kiểm tra nước rửa kính trước
  ca" · nhả 20); **Bật quạt mát cabin** (quat_cabin, 3 bước: bật 21 · tăng tốc 1 s, chạy 3 s, giảm tốc 1 s · dừng). Góc quét
  ~90°, nhịp 1,2 s, tốc độ quạt ~2 vòng/s, thời gian phun ghi "giá trị minh hoạ" (M-095 §2.4.3 tr. 2-10 không ghi số).
- `F4DDemoAssets.WasherJet`: `Art/VFX/Training/PF_VFX_WasherJet` + `M_VFX_Water` (hạt kéo dài, tia lên dọc kính).
- Test: `F4DWiperFanDemoTests` (PlayMode, 3), `F4DWiperModelTests` (EditMode, 3: cần gạt trước/sau quét 0–90° vẫn trong
  khung kính, nghỉ ở nửa trên; 2 vòi đúng chỗ, đúng cỡ).

**Quyết định**: Issue ghi "vị trí nghỉ sát mép dưới kính" nhưng mô hình F4D đặt mô-tơ ở mép trên — giữ theo mô hình (nghỉ
sát mép trên, quét xuống), không dời mô-tơ. Vòi phun đặt ở chân kính (gờ khung cabin), tia hướng lên — khu vực cần gạt quét.

**Cách test**: EditMode 56/56, PlayMode 17/17. `F4D_Explore` ▸ Play ▸ Xem 360° ▸ bấm cần gạt mưa ▸ "Xem hoạt động · Gạt
mưa kính trước & sau": công tắc 19 lật → cần gạt trước quét xuống ~90° rồi về, 3 lần → ra sau xe: cần gạt sau quét 3 lần →
tắt. C (cabin) ▸ bấm cụm công tắc gạt mưa ▸ "Phun nước rửa kính": 2 tia nước từ chân kính lên kính, cần gạt quét 2 lần, ghi
chú vàng. Bấm quạt cabin ▸ "Bật quạt mát cabin": cánh quạt quay nhanh dần, đều, chậm dần rồi dừng. Xong mỗi demo mọi thứ về
như cũ; Esc giữa chừng → dừng, về như cũ.

**Ảnh hưởng Agent-Rules**: 05 §1 (VFX `PF_VFX_WasherJet`), §5 (gạt mưa, vòi phun F4D).

**Gợi ý cho người làm tiếp**: góc camera trong `WiperDemo`/`WasherDemo`/`FanDemo` chỉnh nếu xem thực tế bị che; giảng viên
xác nhận tốc độ gạt / chiều quét; nếu xe thật có mô-tơ ở mép dưới kính thì người làm model sửa rồi đổi `FrontWipeSign`.

### 2026-10-26 · LVS-ANIM-F4D-08 (#92) · Xem hoạt động: móc kéo trước / sau, nối dolly

**Đã làm**
- Nhánh `FEAT-lvs-anim-f4d-08-moc-keo` từ cs:37; merge cs:23 (dolly LVS-EQ-02: gốc tâm khoen, container LD3, builder,
  catalog, test) — chỉ Agent-Rules 03/05 xung đột, giữ bản nhánh rồi thêm lại quy ước dolly (05 §5) bằng tay.
- Model (`f4d_patch_hitch.py`, đọc `stages/F4D_2_lights.fbx`): `Hitch_Front_Handle` pivot mép dưới + con của
  `Hitch_Front_Pin`; `Hitch_Rear_Handle` pivot mép dưới. 294 object, chỉ 2 tay nắm đổi.
- `F4DExploreCatalog`: **Nối dolly vào móc sau** (moc_keo_sau, 5 bước): xe dừng, số N + phanh tay (cần số/phanh tay sáng
  phụ, đèn N + đèn phanh tay sáng) · nhấc tay gạt (−40°) + chốt (60 mm) · bản mờ càng dolly trượt vào họng móc · hạ chốt,
  "Đã khoá", càng lắc nhẹ · lưu ý an toàn (≤ 4 dolly, ≤ 12,2 m). **Nhấc – hạ chốt móc trước** (moc_keo_truoc, 2 bước).
- `DemoGhostMotion` (Training, runtime): bản mờ trượt về chỗ / rung nhẹ theo thời gian có tỉ lệ. `F4DDemoAssets`:
  `PF_VFX_DollyGhost_Slide/Engaged` (mesh càng + khoen + tay nắm từ `Dolly.fbx`, khoen đặt đúng trục `Hitch_Rear_Pin`,
  cao 0,29 m), `M_VFX_Ghost`. `M_F4D_Dash_Indicator_Red` bật `_EMISSION`.
- Test: `F4DHitchDemoTests` (PlayMode, 2), `F4DHitchModelTests` (EditMode, 2: cây + pivot tay nắm; khoen bản mờ trên trục chốt).

**Quyết định**: Dùng bản mờ chỉ càng kéo (không cả dolly) như issue; cần nối tay gạt – chốt sau thuộc thân móc nên đứng yên.

**Cách test**: EditMode 53/53, PlayMode 14/14. `F4D_Explore` ▸ Play ▸ Xem 360° ▸ bấm móc kéo sau ▸ "Xem hoạt động · Nối
dolly vào móc sau": camera ghế lái (số N, phanh tay) → ra sau xe: tay gạt lật, chốt nhấc; càng dolly mờ xanh trượt vào giữa
ngàm; chốt hạ, nhãn "Đã khoá", càng lắc nhẹ; lưu ý an toàn; xong mọi thứ về như cũ. Bấm móc kéo trước ▸ nhấc – hạ chốt.

**Ảnh hưởng Agent-Rules**: 05 §5 (móc kéo F4D, bản mờ thiết bị; quy ước dolly LVS-EQ-02).

### 2026-10-26 · LVS-ANIM-F4D-06 (#90) · Xem hoạt động: hệ thống đèn

**Đã làm**
- Model (`AGVS_Model_3D/Vehicle/F4D/02_Blender/f4d_patch_lights.py`, đọc `stages/F4D_1_engine.fbx`): `Interior_Stalk_01`
  pivot về gốc cần, `Interior_Stalk_02` thành con; thêm `Light_Beacon_Reflector` (gương nửa trụ Ø 96 mm + bóng trong chóa
  đèn xoay). 293 object cũ không đổi. Material mới `M_F4D_Light_BeaconReflector` (+ remap trong `F4D.fbx.meta`); bật
  `_EMISSION` cho `M_F4D_Light_White/Orange/Red`, `M_F4D_Dash_Indicator_Green/Blue`.
- `F4DExploreCatalog` 4 demo: **Bật đèn pha (17)** trên "Đèn pha & xi-nhan trước" — bấm công tắc · đèn kích thước + hậu
  + báo (5) · đèn pha (Spot chiếu sàn) + báo (6)/(9) · tắt; **Bật xi-nhan trái / phải** trên "Cần xi-nhan" — cần xuống:
  xi-nhan trái trước + sau + đèn báo nháy 4 nhịp 1,5 Hz · về giữa · cần lên: bên phải · về giữa; **Đèn khẩn nguy (18)** trên
  "Công tắc đèn" — mọi xi-nhan + 2 đèn báo nháy cùng nhịp; **Đèn nhận biết (16)** trên "Đèn nhận biết" — gương quay 450°/s,
  chóa sáng vàng, vệt sáng quét quanh xe. Nguồn M-095 §2.4.1–2.4.2 (tr. 2-8 – 2-10); số không có trong giáo trình ghi
  "giá trị minh hoạ".
- `F4DDemoAssets`: `PF_VFX_HeadlightBeam`, `PF_VFX_BeaconSweep` (Spot light, không bóng).
- Test: `F4DDemoTestRunner` (dùng chung: chạy demo, đo cử động + phát sáng, kiểm tra trả về transform + emission gốc,
  không còn hiệu ứng); `F4DLightDemoTests` (4 test); `F4DEngineExtinguisherDemoTests` chuyển sang dùng runner.

**Quyết định**: Mỗi bộ phận chỉ có một demo → đèn pha gắn vào "Đèn pha & xi-nhan trước", khẩn nguy vào "Công tắc đèn".
Cần xi-nhan: mô hình chỉ có một cần (2 mảnh) ở **bên phải** cột lái — dùng làm cần xi-nhan, chiều gạt lên = phải (quy ước
thông dụng, giáo trình không ghi). Đèn làm việc sau (`Light_RearTop_R_*`) giữ chỉ thông tin — chờ giảng viên xác nhận công
tắc.

**Cách test**: Test Runner EditMode 49/49, PlayMode 12/12. `F4D_Explore` ▸ Play ▸ Xem 360°: bấm đèn pha → "Xem hoạt
động · Bật đèn pha (công tắc 17)"; bấm đèn xoay trên nóc → gương quay, vệt sáng vàng quét sàn; C ▸ cabin: bấm cần
xi-nhan, bấm cụm công tắc đèn (khẩn nguy). Mỗi demo xong: đèn tắt, công tắc/cần về như cũ.

**Ảnh hưởng Agent-Rules**: 05 §5 (đèn F4D: object, material `_EMISSION`, prefab Spot, chuỗi vá F4D.fbx).

**Gợi ý cho người làm tiếp**: hỏi giảng viên công tắc của đèn làm việc sau + chiều gạt cần xi-nhan; người làm model có thể
dời cần xi-nhan sang trái cột lái cho đúng giáo trình (pivot giữ ở gốc cần).

### 2026-10-26 · LVS-ANIM-F4D-09/10 (#93, #94) · Xem hoạt động: kiểm tra khoang động cơ + dùng bình cứu hoả

**Đã làm**
- Nhánh `FEAT-lvs-anim-f4d-09-10-demo` tạo từ cs:35 (nền #84 của Thái Minh Hoàng), merge model cs:33 vào: F4D.fbx, 7
  material `M_F4D_Engine_*`, test model lấy từ cs:33; `F4DExploreCatalog.cs`, `F4D_Explore.unity`, Agent-Rules 03/05 giữ
  bản cs:34–35 rồi thêm lại phần của cs:33 bằng tay; cảnh dựng lại bằng menu Tìm hiểu xe F4D (35 bộ phận).
- `F4DExploreCatalog`: `EngineBayDemo` — "Kiểm tra khoang động cơ hằng ngày" (M-095 §4.1, tr. 4-1 – 4-2), 6 bước: mở nắp
  (−40°) + dựng thanh chống (+60°) · rò rỉ chất lỏng? (khối máy nháy) · rút/lau/cắm/rút que thăm (30 cm × 2) · bình nước làm
  mát, dầu trợ lực, dầu phanh lần lượt nháy + nhãn mức · dây cua-roa sáng + ấn võng 1 cm × 2 · hạ thanh chống, đóng nắp.
  `ExtinguisherDemo` — "Dùng bình cứu hoả" (M-095 xử lý sự cố cháy / chập điện), 5 bước: tháo bình khỏi giá (22 cm) · rút
  chốt · hướng vòi ra 60° · bóp cò 20° + bột phun 2 s · kiểm tra trước ca (thả cò, cắm lại chốt, đồng hồ nháy xanh). Mỗi
  bước có camera, nhãn 3D, nguồn; số không có trong giáo trình ghi "giá trị minh hoạ" (code + ghi chú demo).
- `F4DDemoAssets`: tạo `Art/VFX/Training/PF_VFX_ExtinguisherPowder` + `M_VFX_Powder` (hạt URP, tia theo −Y của loa phun).
- Material bật `_EMISSION` (màu phát sáng đen): `M_F4D_Engine_Block/Tank/Rubber/Yellow`, `M_F4D_FireExtinguisher` — để nháy.
- Test PlayMode `F4DEngineExtinguisherDemoTests`: mỗi demo chạy 1 lần, đủ bước theo thứ tự, nắp/thanh chống/que thăm/dây,
  bình/chốt/vòi/cò cử động đúng biên độ, bột phun xuất hiện rồi gỡ, mọi object về tư thế gốc; Console có lỗi là hỏng.

**Quyết định**: Làm ngay trên nền nhánh của Hoàng (người dùng chọn) thay vì chờ #84 merge; merge nhánh này SAU
`05-vo-lang`. Bước 5 bình cứu hoả thả cò + cắm lại chốt cho đúng nội dung "còn chốt". Highlight theo vai trò cả demo
(nền #84 chưa đổi màu theo từng bước): nắp, que thăm, bình, chốt, vòi, cò = màu chính; thanh chống, khối máy, 3 bình dầu/
nước, dây, đồng hồ = màu phụ.

**Cách test**: Test Runner EditMode 49/49, PlayMode 8/8. Mở `Scenes/Training/F4D_Explore.unity` ▸ Play ▸ "Xem 360°":
bấm nắp máy ▸ thẻ có "Xem hoạt động · Kiểm tra khoang động cơ hằng ngày · 6 bước" ▸ bấm: nắp lật lên quanh bản lề sát
kính, thanh chống dựng; khối máy nháy; que thăm rút ra/cắm lại 2 lần; 3 bình nháy lần lượt có nhãn; dây cua-roa sáng, võng;
nắp đóng, mọi thứ về như cũ. Bấm bình cứu hoả (sau cabin, phải) ▸ "Dùng bình cứu hoả · 5 bước": bình ra khỏi giá, chốt rút,
vòi chĩa ra, cò bóp + bột trắng phun 2 giây, cuối cùng chốt cắm lại, đồng hồ nháy xanh; xong bình về giá. Esc giữa chừng →
dừng, về như cũ.

**Ảnh hưởng Agent-Rules**: 05 §1 (Art/VFX/Training), §5 (bộ phận cử động F4D, `_EMISSION` cho bộ phận nháy).

**Gợi ý cho người làm tiếp**: góc camera mỗi bước chỉnh trong `EngineBayDemo`/`ExtinguisherDemo` (toạ độ local gốc xe)
nếu xem thực tế thấy bị che; PartInfo `khoang_dong_co` chưa ghi tên các bộ phận khoang máy mới (cần "Nạp lại… (ghi đè)"
hoặc giảng viên thêm tay).

### 2026-10-26 · LVS-ANIM-F4D-09/10 (#93, #94) · Model nắp máy + khoang động cơ, tách bình cứu hoả

**Đã làm**: (cs:33, nhánh `FEAT-lvs-anim-f4d-09-10-model`) script `AGVS_Model_3D/Vehicle/F4D/02_Blender/
f4d_patch_engine_extinguisher.py` sửa thẳng từ `Src/F4D.fbx` (không có `F4D_Unity.blend` trên máy), 273 object cũ không
đổi. `Body_Hood` pivot về trục bản lề sau, `Body_Hood_Hinge_L/R`, `Body_Hood_Prop`; nhóm `Engine` 9 bộ phận (2.084 tam
giác, vừa lòng khoang 0,70 × 1,05 × 0,65–0,85 m); bình cứu hoả tách `_Body/_Gauge/_Pin/_Handle/_Hose/_Nozzle/_Bracket`,
bình 2 kg cao ≈ 0,38 m. Test EditMode `F4DEngineExtinguisherModelTests`.
**Cách test**: chọn `Body_Hood` ▸ Rotation X = −40: nắp lật quanh bản lề sát kính, thấy khoang máy.
**Gợi ý cho người làm tiếp**: người giữ `F4D_Unity.blend` chạy script trên file của mình trước khi xuất lại.

### 2026-10-26 · LVS-ANIM-F4D-00 + LVS-ANIM-F4D-05 · Xem hoạt động F4D — nền + Đánh lái (Thái Minh Hoàng)

**Đã làm**
- Nền "Xem hoạt động" (LVS-ANIM-F4D-00, #84 — làm chung nhánh với 05 vì chưa có trong repo): `PartDemo` → `DemoStep` → `MotionAction`
  (`Rotate`, `Translate`, `Spin`, `Emission`, `SwapMesh`, `Vfx`; vai trò chính/phụ; trục + tâm xoay local; độ trễ) +
  `MotionMath` (logic thuần) trong `Training/PartDemo.cs`; `PartDemoPlayer` dựng PrimeTween Sequence, chạy theo thời gian
  có tỉ lệ, tự trả bộ phận về tư thế gốc (mượt) khi xong hoặc khi bấm Dừng. Khai báo demo trong danh mục xe
  (`ExploreCatalogEntry.Demo`), `VehicleExploreBuilder` gán object theo tên và gắn `PartDemoPlayer` vào `ExploreSystem`.
- UI (`ExploreUI.Demo.cs`, partial): khối "▶ Xem hoạt động" trong thẻ (phím V), bảng chú thích dưới màn hình (bước x/n,
  thanh tiến độ, nguồn giáo trình, lưu ý vàng, chú giải màu, nút Dừng/Esc), mũi tên cong theo trục xoay, nhãn 3D ngắn.
  HUD thường mờ đi khi demo chạy. `PartHighlighter`: bộ phận chính màu cam, chạy theo màu xanh, phần còn lại phủ tối
  (shader mới `AGVS/PartDim` + `M_PartDim`, bỏ qua kính để vẫn thấy vô-lăng qua kính chắn gió).
- Demo "Đánh lái" (F4D-021, M-095 §2.3.2.4 tr. 2-5): 4 bước — trái / về giữa / phải / ghi chú trợ lực thủy lực; vô-lăng
  quay 1 vòng, bánh trong ~35°, bánh ngoài ~30° (giá trị minh hoạ, ghi trong code + PartInfo vô-lăng, bánh trước).
  Demo luôn xem bằng camera 360° ngoại thất (mỗi bước có góc camera riêng), xong quay về đúng chế độ/khu vực cũ và mở lại thẻ.
- Test: `PartDemoTests` (EditMode, 11), `F4DSteeringDemoTests` (PlayMode: chạy demo 1 lần, đủ 4 bước, về tư thế gốc).

**Kiểm tra model** (không sửa FBX): `Interior_SteeringWheel` pivot trùng tâm vành lái (lệch 0 mm, đo bằng mặt vành lái);
cột lái nghiêng — trục xoay đo được (0,046; 0,628; −0,777) local, lệch 2° so với đường vô-lăng → `SteeringColumn_Link`;
object để rotation 0 theo quy ước F4D nên trục khai báo bằng véc-tơ. Vô-lăng Ø ≈ 0,37 m (vành ngoài 0,18–0,19 m bán kính).
`Wheel_FL/FR` pivot ở tâm trục bánh (Ø 0,58 m), xoay quanh trục đứng qua tâm bánh (đơn giản hoá). Mép trong lốp chạm vách
hốc bánh của khung từ ~20° (chỉ thấy từ dưới gầm, nhìn ngang/trên không thấy) → giữ 35°. `Wheel_FL` cách tâm xe 0,454 m,
`Wheel_FR` 0,516 m (model lệch sẵn ~6 cm, ghi lại cho người làm model).

**Quyết định**: Dựng nền tảng ngay trong nhánh này vì LVS-ANIM-F4D-00 chưa có; các task #90–#94 dùng lại. Demo không
chấm điểm, không tạo phiên tập. Mũi tên bánh phải tắt (bị cản trước che khi nhìn chéo trái).

**Cách test**: mở `Scenes/Training/F4D_Explore.unity` ▸ Play ▸ "Xem 360°" ▸ C (cabin) ▸ bấm vô-lăng → thẻ có khối
"Xem hoạt động · Đánh lái · 4 bước · ~11 giây" ▸ bấm → chuyển cảnh ra ngoài, vô-lăng cam + bánh trước xanh, phần xe còn
lại tối; bước 1 vô-lăng quay trái 1 vòng, bánh trước quay trái, nhãn "Vô-lăng: TRÁI 1 vòng", mũi tên cong; bước 2 về
giữa; bước 3 sang phải; bước 4 camera lùi ra, ghi chú vàng "Trợ lực thủy lực…"; xong bộ phận về thẳng, quay lại cabin, thẻ
mở lại. Bấm Esc giữa chừng → dừng, về như cũ. Khám phá tự do: ngồi ghế lái (F), nhắm vô-lăng, E → V cũng chạy demo.
Bộ phận khác không có khối này. Test Runner EditMode + PlayMode Run All.

**Ảnh hưởng Agent-Rules**: 01 §4 (Training: PartDemo, PartDemoPlayer, tham chiếu PrimeTween); 05 §2 (shader PartDim).

**Gợi ý cho người làm tiếp**: LVS-ANIM-F4D-01…04 (#85–#88, P0) và 06…11 (#90–#95) thêm `Demo = …` vào entry của `F4DExploreCatalog` rồi chạy lại menu Tìm hiểu xe
F4D (`Light` cho đèn, `Translate`/`Rotate` cho chốt móc). PartInfo đã có thì builder không ghi đè: thêm dòng "minh hoạ"
bằng tay hoặc menu Nạp lại (ghi đè). Mode LEARN dùng lại `MotionAction` làm bước người học tự bấm.

### 2026-10-26 · CHORE-primetween · Thêm PrimeTween 1.5.1

**Đã làm**: Check-in `Packages/com.kyrylokuzyk.primetween.tgz` (1,7 MB) + dòng `com.kyrylokuzyk.primetween` trong
`manifest.json` / `packages-lock.json` (`file:../Packages/com.kyrylokuzyk.primetween.tgz`). `ignore.conf` bỏ qua
`Assets/Plugins/PrimeTween` (trình cài + Demo 12 MB của bản Asset Store). Agent-Rules 01 §2 thêm dòng Tween.
**Quyết định**: Chọn PrimeTween thay DOTween / tự mở rộng `UiTween` (Duy chốt 26/10): đủ tween 3D, delay, lặp, tạm dừng,
`timeScale`; không sinh rác; gói `.tgz` trong repo nên cả nhóm cùng một bản, không ai phải tự tải. Giấy phép riêng: chỉ
chia sẻ trong repo private của nhóm. `UiTween` giữ cho UI hiện có.
**Cách test**: lấy `/main/develop` mới ▸ mở Unity, đợi Package Manager resolve ▸ Window ▸ Package Manager ▸ In Project
thấy **PrimeTween 1.5.1**; Console 0 lỗi; chạy thử `Tween.LocalRotation(transform, new Vector3(0, 90, 0), 1f)` trong một
script thử thì vật xoay 90° trong 1 giây.
**Ảnh hưởng Agent-Rules**: 01 §2.

### 2026-10-26 · DOCS-agent-rules-v65 · Agent-Rules khớp SRS v6.5

**Đã làm**: 01 §1 (19 kịch bản T-01…T-10 / G-01…G-09, chỉ A320, bỏ chế độ Thử thách / Lái tự do; hoạt động theo SRS:
LVS, học quy trình qua bài học LEARN, luyện tập, bài giao, demo, chạy thử; mọi phiên có enrollment và được chấm; thời
tiết theo stage; luồng vé → `/client/*` → `/sessions/*`; file trạng thái cho Launcher), §5 (hợp đồng chuẩn
`docs/api/openapi.yaml`, mã lỗi mới, `sessionId`, `exerciseVersionId` mọi mode, BR-32); 03 việc cần chốt.
**Thêm**: `hidden_changes.conf` ẩn thay đổi tự sinh của TMP `*SDF.asset` (đã check-in một lần, cả nhóm đã có).
**Ảnh hưởng Agent-Rules**: 01 §1, §5; 02 §3; 05 §1; 03.

### 2026-10-26 · merge ART-f4d-flat-tyre → /main/develop · bánh xẹp F4D + font Static

**Đã làm**: Merge `/main/develop/ART-f4d-flat-tyre` (cs:24–25) vào `/main/develop`. Không xung đột (develop không có
changeset mới sau cs:22). Thái Minh Hoàng yêu cầu [Merge].
**Cách test**: như 2 mục dưới.

### 2026-10-26 · ART-f4d-flat-tyre (bổ sung) · Font Be Vietnam Pro khoá Static, ignore file tạm UVC

**Đã làm**: 3 font `Art/Fonts/BeVietnamPro/BeVietnamPro-* SDF.asset` chuyển Atlas Population Mode **Static** + tắt Clear
Dynamic Data On Build (vẫn đủ 301–302 ký tự đã nạp). Để Dynamic thì Unity tự sửa file 8 MB trên mỗi máy → xung đột UVC
(máy Thái Minh Hoàng báo xung đột `BeVietnamPro-Bold SDF.asset` khi lấy `/main/develop`). `UiFontAssetBuilder` khoá Static
sau khi nạp ký tự. `ignore.conf` thêm `*.private.*` (file UVC tạo khi không ghi đè được file đang mở); xoá
`Assets/Settings.meta.private.0`.
**Cách test**: mở `F16D_Explore` ▸ Play: chữ tiếng Việt hiện đủ dấu như cũ; thoát Play ▸ UVC Pending Changes không có 3
file font; AGVS ▸ Kiểm tra cấu trúc dự án → hợp lệ.
**Ảnh hưởng Agent-Rules**: 05 §1 (Fonts: Static).

### 2026-10-25 · ART-f4d-flat-tyre · Bánh xe xẹp F4D cho kịch bản T-01 bước 2 (Thái Minh Hoàng)

**Đã làm**
- Script Blender `AGVS_Model_3D/Vehicle/F4D/02_Blender/build_flat_tyre.py` đi từ 4 bánh `Wheel_XX` của `F4D.fbx` → 
  `Art/Models/Vehicles/F4D/Src/F4D_FlatTyre.fbx`: gốc `F4D_FlatTyre` trùng gốc F4D, `Wheel_FL/FR/RL/RR_Flat` cùng x/z và
  pivot tâm trục với bánh gốc, thấp hơn đúng độ lún (trước 55 mm, sau 62 mm = 45 % hông lốp) → lốp xẹp vẫn chạm đất.
  Chỉ lốp biến dạng (mặt tiếp đất phẳng dài, hông gập sát mâm, phình ngang); mâm/moay-ơ giữ nguyên; material trỏ về
  `M_F4D_Tyre_Rubber/Wheel_Rim/Wheel_Hub`. Tài liệu + ảnh so sánh: `AGVS_Model_3D/Vehicle/F4D/04_Docs/F4D_FlatTyre_*`.
- `AGVS.Vehicles.FlatTyre`: gắn trên object bánh, `SetFlat(true/false)` đổi mesh + hạ/nâng bánh theo độ lún (gọi lặp không
  hạ hai lần); context menu "Xẹp lốp"/"Bơm lại lốp"; tuỳ chọn xẹp khi vào cảnh.
- Menu **AGVS ▸ Xe F4D ▸ Gắn bánh xẹp (lốp xẹp) vào prefab F4D** (`F4DFlatTyreBuilder`): đặt import FBX, gắn `FlatTyre`
  vào 4 bánh của `Prefabs/Vehicles/F4D.prefab` (mặc định không xẹp), độ lún lấy từ chênh lệch vị trí trong FBX.
- Test `F4DFlatTyreTests` (EditMode): vị trí/độ lún/chạm đất/phình hông; prefab bật–tắt trả bánh đúng chỗ.

**Quyết định**: Không hạ thân xe (xe F4D không có mesh trục/cầu nên hạ riêng bánh nhìn vẫn liền); kịch bản chọn bánh nào
xẹp thì gọi `SetFlat` trên bánh đó. Model xe gốc không có `.blend` trên máy nên script lấy thẳng từ `F4D.fbx`.

**Cách test**: mở `Scenes/Dev/Sandbox.unity`, kéo `Prefabs/Vehicles/F4D.prefab` vào cảnh ▸ chọn `F4D/Wheels/Wheel_FL` ▸
component Flat Tyre ▸ ⋮ ▸ "Xẹp lốp": lốp trước trái bẹp xuống, đáy vẫn chạm mặt đất cùng 3 bánh kia, hông phình; "Bơm lại
lốp" → như cũ. Làm tương tự với `Wheel_RR`. Hoặc tick "Flat On Start" rồi Play. Không lưu cảnh. (Cảnh `F4D_Explore` đặt
thẳng FBX F4D, không qua prefab, nên không có FlatTyre — chủ ý, cảnh tìm hiểu xe không cần lỗi.) Test Runner EditMode Run All (thêm 2 test `F4DFlatTyreTests`).

**Ảnh hưởng Agent-Rules**: 01 §4 (Vehicles: FlatTyre; Editor: F4DFlatTyreBuilder), 05 §5 (hư hỏng gài sẵn dạng model).

**Gợi ý cho người làm tiếp**: luồng T-01 gài lỗi "lốp hỏng" → `GetComponent<FlatTyre>().SetFlat(true)` trên bánh ngẫu
nhiên; PlayMode test chưa chạy được qua MCP — chạy tay trong Test Runner. `Assets/Settings.meta.private.0` là file tạm của
UVC (không check-in).

### 2026-10-25 · merge FEAT-lvs-equipment → /main/develop · thiết bị kết nối + icon chuột

**Đã làm**: Merge `/main/develop/FEAT-lvs-equipment` (cs:20–21) vào `/main/develop`; nhánh tách từ cs:19 nên mang theo
cả `ART-ui-mouse-icons` (cs:18–19). Không xung đột (develop không có changeset mới sau cs:17). Thái Minh Hoàng xác nhận
Cao Thành Duy giao merge.
**Cách test**: như 3 mục dưới (FEAT-lvs-equipment, ART-ui-mouse-icons ×2).

### 2026-10-25 · FEAT-lvs-equipment · Tìm hiểu thiết bị kết nối: cần kéo đẩy + dolly (Thái Minh Hoàng)

**Đã làm**
- Model cần kéo đẩy HYDRO TOWA320S20RH1 (A318–A321) chuẩn hoá từ `Green_Towbar.fbx` bằng script Blender
  `AGVS_Model_3D/Equipment/Towbar/02_Blender/build_towbar.py`: dài 5.270 mm, rộng 904 mm (mép ngoài 2 bánh), Ø trong
  vòng móc 76,2 mm, bánh 4.00-4 (Ø 305 mm); 20 object theo bảng tên của task (`04_Docs/Towbar_rename_map.csv`), gốc ở
  tâm vòng móc, vòng móc cao 0,55 m = chốt móc kéo sau F16D; tư thế mặc định: bánh hạ (khung xoay xuống tới chạm đất,
  xy lanh duỗi theo). Thêm mới: chốt cắt đỏ (thay 2 bu-lông), giá + 2 chốt dự phòng, thân bơm, ống dầu.
- Dolly hành lý 5 feet (chưa có model) dựng bằng script `AGVS_Model_3D/Equipment/Dolly/02_Blender/build_dolly.py` theo
  M-095 PL2: lọt lòng 1.560 × 1.575 mm, mặt sàn 508 mm, con lăn Ø 89 mm bước 254 mm, sàn xoay, chốt an toàn, càng chữ A
  + tay nắm + vòng kéo (cao 0,29 m = họng móc sau F4D), móc sau + chốt + xích, phanh, cầu trước chuyển hướng; 18 object.
- Unity: `Art/Models/Equipment/{Towbar,Dolly}/{Src,Material}`, prefab `Prefabs/Equipment/{Towbar,Dolly}.prefab`; mọi object
  rotation 0, pivot cử động đặt sẵn cho LVS-INT-01 (05 §5).
- Hệ thống tìm hiểu xe có chế độ **không cabin**: `VehicleExploreSpec.HasCabin/Noun`, `ExploreUI.SetSubject` (ẩn nút
  Ngoại thất/Cabin, bỏ phím F, C khỏi gợi ý và thẻ chọn chế độ, chữ "Tìm hiểu cấu tạo cần kéo đẩy/dolly"),
  `ExploreController` bỏ C/vùng cabin khi không có SeatAnchor. F16D/F4D không đổi.
- Menu **AGVS ▸ Tìm hiểu thiết bị ▸ Cần kéo đẩy / Dolly: dựng cảnh + gắn tính năng tìm hiểu** (`EquipmentExploreBuilder`):
  nhập model + material + prefab, cảnh chưa có thì chép nhà xưởng từ `F4D_Explore`, thay xe bằng thiết bị, gắn tính năng.
  Cảnh `Scenes/Training/Towbar_Explore.unity`, `Dolly_Explore.unity` (+ Build Settings, `SceneNames`), Volume
  `VP_Towbar_Explore`, `VP_Dolly_Explore`.
- Nội dung 12 + 12 PartInfo (`ScriptableObjects/Training/{Towbar,Dolly}`, mã nội bộ CK-xx, DL-xx vì danh mục chưa có
  mã): M-096 §8.3, §8.4, 12.3, 12.5, 12.6; M-095 PL2 + checklist bảo dưỡng hằng ngày, giới hạn ≤ 4 dolly / 12,2 m.
- Test: `EquipmentModelTests` (EditMode: tên, rotation 0, kích thước, vòng móc ngang chốt F16D, vòng càng ngang móc
  F4D), `EquipmentExploreSmokeTests` (PlayMode).

**Quyết định**: Chỉ xem thông tin (chốt 25/10), chưa có chuyển động. Hai cảnh riêng (mỗi cảnh một thiết bị) để dùng
nguyên `ExploreController`. +Z của cần kéo là phía vòng móc (đầu nối xe). Tên chốt F16D trong FBX là `Rear Tow Hook
Lock` (`Hitch_Rear_Pin` là của F4D). Tay dắt = 2 cụm quai trên ống (model gốc không có cần dắt riêng). Nhánh tách từ cs:19
của `ART-ui-mouse-icons` (chưa merge vào develop) để có icon chuột.

**Cách test**: mở `Scenes/Training/Towbar_Explore.unity` ▸ Play: màn chọn chế độ ghi "Tìm hiểu cấu tạo cần kéo đẩy", thẻ
không có phím F/C; "Xem 360°": tiến độ 0/12, không có nút Ngoại thất/Cabin, bấm chốt cắt đỏ → thẻ CK-07; "Khám phá
tự do": nhìn vòng móc → E → thẻ CK-02 (Ø 76,2 mm). Làm lại với `Dolly_Explore.unity` (bấm chốt an toàn vàng → DL-05).
`F16D_Explore`, `F4D_Explore` như cũ (C, F vẫn dùng). Test Runner EditMode 32/32, PlayMode 5/5.

**Ảnh hưởng Agent-Rules**: 01 §3 (Prefabs/Equipment, cảnh Training), §4 (EquipmentExploreBuilder); 05 §1, §5 (thiết bị).

**Gợi ý cho người làm tiếp**: LVS-INT-01 dùng pivot có sẵn (xoay quanh X local: ngàm, cần khoá, tay bơm, khung bánh;
dolly: càng kéo X, cầu trước/sàn xoay Y). Giảng viên rà nội dung 24 PartInfo. Thư mục `AGVS_Model_3D/Equipment` nằm ngoài
UVC (cạnh repo trên máy Thái Minh Hoàng) — đưa vào kho model chung của nhóm.

### 2026-10-24 · ART-ui-mouse-icons (bổ sung) · Icon chuột ở mọi hướng dẫn, chèn giữa chữ

**Đã làm**: Thêm icon "rê chuột" `T_UI_Mouse_Move` (thân trắng, 2 mũi tên cam hai bên) và atlas `T_UI_Mouse_Atlas` (4 ô
256 px: trái, phải, con lăn, rê) → TMP Sprite Asset `Art/Textures/UI/TMP_MouseIcons` do `UiMouseSpriteAssetBuilder` tạo
(builder cảnh gọi tự động). `UiFactory.UseIcons` gán sprite asset cho mọi chữ TMP → chèn icon giữa câu bằng
`ExploreUI.IconLeft/IconRight/IconWheel/IconMove` (`<sprite name="mouse_…">`); `ExploreUI.Mouse(icon, chữ thay thế)` khi
thiếu asset. Cập nhật mọi hướng dẫn chuột ở cả `F16D_Explore` và `F4D_Explore`: thanh gợi ý Khám phá tự do
("Chuột · Nhìn" → icon rê chuột "Nhìn quanh"), thẻ 2 chế độ ở màn chọn chế độ (icon trong câu + hàng phím), nhãn dưới tên
bộ phận khi rê chuột ở Xem 360° (icon chuột trái "Xem thông tin"), menu Cài đặt camera 360° (icon cạnh "Đảo trục Y chuột",
"Tốc độ zoom"). Dựng lại UI 2 cảnh.
**Quyết định**: Giữ chữ ("Giữ chuột", "cuộn", "bấm") đứng trước icon — người chưa quen icon vẫn đọc được. Icon trong câu
to 1,7 lần đường ascent của font (nhỏ hơn thì không thấy nút được tô màu).
**Cách test**: mở `F4D_Explore` ▸ Play: 2 thẻ ở màn chọn chế độ có icon chuột trong câu và hàng phím; Khám phá tự do:
thanh dưới có icon rê chuột "Nhìn quanh"; Xem 360°: rê chuột lên bộ phận → dưới tên có icon chuột trái "Xem thông tin";
Esc → mục cài đặt có icon. Làm lại với `F16D_Explore`. Test Runner EditMode + PlayMode qua hết.
**Ảnh hưởng Agent-Rules**: 05 §1 (TMP_MouseIcons, atlas icon chuột).

### 2026-10-24 · ART-ui-mouse-icons · Icon chuột + logo AGVS không dòng chữ

**Đã làm**: 3 sprite `Art/Textures/UI/T_UI_Mouse_Left`, `T_UI_Mouse_Right`, `T_UI_Mouse_Wheel` (256 px, thân trắng, nút
được bấm màu nhấn `UiTheme.Accent`, 3 vạch "nhấn"); `T_AGVS_Logo_White_NoTagline` (bản sao logo trắng, bỏ dòng "AIRPORT
GROUND VEHICLE SIMULATION", giữ khổ 8000 × 3047 để thay thẳng). `ExploreUI.SetIcons` + `KeyOrMouse`: thanh gợi ý 360°
đổi "Giữ chuột / Con lăn / Bấm" thành icon chuột phải (kéo để xoay), con lăn (phóng to), chuột trái (chọn bộ phận); thẻ
"Xem 360°" ở màn chọn chế độ đổi phím "Chuột, Con lăn" thành 3 icon; thanh trên dùng logo không dòng chữ (ở cỡ 64 px dòng
chữ không đọc được). Thiếu sprite thì vẫn hiện phím chữ. Builder nạp sprite (import Sprite, Max 1024); dựng lại UI
`F16D_Explore` + `F4D_Explore`.
**Quyết định**: Kéo xoay nhận cả chuột trái lẫn phải; gợi ý dùng icon chuột phải để không trùng với "bấm trái = chọn".
Thanh gợi ý chế độ Khám phá tự do giữ chữ "Chuột · Nhìn" (rê chuột, không bấm nút nào).
**Cách test**: mở `F4D_Explore` ▸ Play: thẻ "Xem 360°" có 3 icon chuột + C, H; vào Xem 360°: thanh dưới hiện icon chuột
phải "Kéo để xoay", con lăn "Phóng to", chuột trái "Chọn bộ phận"; thanh trên logo AGVS không dòng chữ. Tương tự với
`F16D_Explore`. Test Runner EditMode + PlayMode qua hết.
**Ảnh hưởng Agent-Rules**: không.

### 2026-10-24 · merge FEAT-lvs-f4d-explore → /main/develop · ghép builder dùng chung + UI TMP

**Đã làm**: Nhánh F4D (cs:14–15) tách từ cs:12 nên chưa có UI dựng sẵn / TextMeshPro / Hierarchy theo nhóm của cs:13.
Khi merge: `VehicleExploreBuilder` (của F4D) nhận thêm phần cs:13 — tìm xe trong nhóm `Vehicle`, xếp Hierarchy 6 nhóm,
`BuildUI` dựng sẵn Canvas + font Be Vietnam Pro + lưu sprite UI thành asset, LookVolume vào `Environment/Lighting`;
`F16DExploreBuilder` lấy bản chỉ có thông số (`VehicleExploreSpec`). "Cài đặt camera 360°" trong menu Tạm dừng chuyển
sang TMP, dựng sẵn (tham chiếu `[SerializeField]`, nối sự kiện ở `Wire()`). Dựng lại cả `F16D_Explore` và `F4D_Explore`.
**Cách test**: như 2 mục dưới; thêm: cả 2 cảnh có Hierarchy 6 nhóm, UI font Be Vietnam Pro; Esc → "Cài đặt camera 360°".

### 2026-10-24 · FEAT-lvs-f4d-explore · Tìm hiểu cấu tạo xe F4D + cài đặt camera 360° (Thái Minh Hoàng)

**Đã làm**
- Builder tìm hiểu xe dùng chung `VehicleExploreBuilder` + `VehicleExploreSpec` (thông số riêng từng xe: cảnh, danh mục,
  mắt người lái, chỗ ra xe, tâm/khoảng cách 360°, hộp khoang lái, chữ UI, biển thông tin). `ExploreCatalogEntry` tách
  khỏi `F16DExploreCatalog`. `F16DExploreBuilder` chỉ còn thông số + menu (kết quả F16D không đổi: 35 bộ phận 19/16).
- Menu **AGVS ▸ Tìm hiểu xe F4D ▸ Gắn tính năng tìm hiểu xe vào cảnh** (`F4DExploreBuilder` + `F4DExploreCatalog`):
  35 bộ phận (15 ngoại thất, 20 cabin), nội dung từ "Danh mục linh kiện xe kéo AGVS.xlsx" (F4D-001…043, F4D-QT-06) +
  giáo trình M-095; bảng đồng hồ theo vị trí 1–22. Hộp số, các-đăng, cầu sau, nhíp, ắc-quy, máy phát không có mesh →
  ghi vào thông số bộ phận gần nhất. Bộ phận chưa có trong danh mục (cabin, tay nắm, ghế, gương, bình cứu hỏa, đèn làm
  việc, tem/nhãn, cần xi-nhan) ghi rõ nguồn "theo mô hình 3D". PartInfo: `ScriptableObjects/Training/F4D/PI_F4D_*`
  (21 PartInfo cũ `PI_<id>` của `F4DTrainingSceneBuilder` giữ nguyên).
- Cảnh `F4D_Explore`: builder gỡ `TrainingUI`, `PlayerInteractor`, mọi `*Interactable` + collider gắn trên mesh xe
  (chặn tia ngắm), giữ nhà xưởng, `F4DVehicleState`, `PlanarMirror`; biển thông tin trỏ PartInfo tổng quan F4D;
  Volume riêng `ScriptableObjects/Config/VP_F4D_Explore`.
- Sửa `OrbitCameraController.BeginLook`: giới hạn góc quay tính theo góc atan2 thô trong khi góc camera đã "mở cuộn"
  → xe quay đầu về −Z (F4D xoay 180°) thì camera 360° trong cabin nhìn ra phía sau.
- Cài đặt camera 360° (Esc ▸ menu Tạm dừng ▸ "Cài đặt camera 360°"): **đảo trục Y chuột** (Bật/Tắt), **tốc độ zoom**
  0,5×–4× (bước 0,5, mặc định 2×). `OrbitSettings` (logic thuần, lưu PlayerPrefs `agvs.orbit.invertY`,
  `agvs.orbit.zoomSpeed`), áp dụng cho cả F16D và F4D.
- Test: `OrbitSettingsTests` (EditMode), `F4DExploreSmokeTests` (PlayMode).

**Quyết định**: Nhánh task tạo từ `FEAT-lvs-f16d-explore` (lúc đó chưa merge vào `/main/develop`). Bàn đạp:
`Interior_Pedal_01` (lớn, bên trái) = phanh, `Interior_Pedal_02` (nhỏ, bên phải) = ga — suy theo vị trí, model không ghi.
Công tắc `Dash_Switch_WorkingLamp` xếp vào vị trí 17 (đèn pha) vì danh mục F4D không có công tắc đèn làm việc.

**Cách test**: mở `Scenes/Training/F4D_Explore.unity` ▸ Play ▸ "Xem 360°": tiến độ 0/35, bấm móc kéo sau → thẻ
F4D-002; C → cabin: camera ở ghế lái nhìn về đầu xe; bấm bàn đạp, cần số, đồng hồ. Esc → "Cài đặt camera 360°": bật
Đảo trục Y, + tốc độ zoom 4×; thoát Play, Play lại → cài đặt vẫn giữ. "Khám phá tự do": nhắm tay nắm/cabin → F vào ghế
lái. Làm lại với `F16D_Explore`: như cũ. Test Runner EditMode + PlayMode qua hết.

**Ảnh hưởng Agent-Rules**: 01 §4 (Editor: VehicleExploreBuilder, F4DExploreBuilder; Training: OrbitSettings).

**Gợi ý cho người làm tiếp**: giảng viên rà nội dung 35 PartInfo F4D (nhất là mục ghi "theo mô hình 3D"); chạy lại
`F4DTrainingSceneBuilder` (dựng lại cảnh) thì phải chạy lại menu Tìm hiểu xe F4D.

### 2026-10-24 · FEAT-lvs-f16d-explore · UI dựng sẵn vào cảnh, TextMeshPro + Be Vietnam Pro, Hierarchy theo nhóm

**Đã làm**
- Chốt **uGUI + TextMeshPro** cho toàn bộ UI (đã thử UI Toolkit trong cảnh thử rồi bỏ — xoá cảnh thử, UXML/USS).
- `ExploreUI` tách `Build()` (dựng giao diện, chạy được trong Editor) và `Wire()` (nối sự kiện lúc chạy); tham chiếu
  `[SerializeField]`. `F16DExploreBuilder` dựng sẵn Canvas vào cảnh → thấy/chỉnh trong Hierarchy + Game view khi chưa
  Play. Bảng thẻ/chi tiết/tạm dừng/màn chọn chế độ để tắt (bật active để xem); danh sách bộ phận, dải ảnh, chấm tạo lúc chạy.
- Sprite UI vẽ bằng code lưu thành PNG `Art/Textures/UI/Generated/T_UI_*` (`UiSprites.Persist`) để cảnh giữ tham chiếu.
- Chữ: TextMeshPro, font **Be Vietnam Pro** Regular/SemiBold/Bold (Google Fonts, SIL OFL) → TMP SDF nạp sẵn 301 ký tự
  (ASCII, Latin-1, toàn bộ chữ tiếng Việt); dự phòng LiberationSans (TMP Essentials) cho ≤ ≥ ≈ →. Menu
  **AGVS ▸ UI ▸ Tạo font TMP tiếng Việt**. Hết lỗi font hệ thống bị huỷ khi Play lần 2 (Domain Reload tắt).
- Hierarchy `F16D_Explore`: `Environment` (Structure, Props, Lighting + LookVolume) · `Vehicle/F16D` ·
  `Interactables/InfoBoard_TongQuan` · `Player` · `Systems/ExploreSystem` · `UI` (EventSystem, ExploreUI = Canvas).
- TMP Essentials ở `Assets/TextMesh Pro`, **ignore trong UVC** (`ignore.conf`); kiểm tra cấu trúc chấp nhận thư mục này.

**Quyết định**: TMP Essentials không check-in theo yêu cầu (mỗi máy tự nhập; GUID trong gói cố định nên tham chiếu font
dự phòng vẫn khớp). Font mặc định của TMP Settings chỉ đặt trên máy đã chạy menu font — UI đã gán font tường minh nên
không phụ thuộc.

**Cách test**: (máy mới) Window ▸ TextMeshPro ▸ Import TMP Essential Resources → mở `Scenes/Training/F16D_Explore`:
Hierarchy đúng 6 nhóm, `UI/ExploreUI` có HUD/Modals; Game view (chưa Play) thấy thanh trên, bảng tiến độ, thanh phím
bằng Be Vietnam Pro. Play → màn chọn chế độ → Xem 360° → bấm bánh xe → thẻ + R chi tiết (dấu tiếng Việt đúng, "≤ →"
hiện được); thoát Play rồi Play lại: UI vẫn đủ, Console 0 lỗi. Test EditMode 24/24; AGVS ▸ Kiểm tra cấu trúc dự án hợp lệ.

**Ảnh hưởng Agent-Rules**: 01 §2, §4 (UI/TMP, assembly, Hierarchy, UI dựng sẵn), 05 §1 (Fonts, UI/Generated).

**Gợi ý cho người làm tiếp**: dùng `UiFactory` + font TMP cho UI mới (F4D, HUD lái); PlayMode test chưa chạy lại qua MCP.

### 2026-10-24 · FEAT-lvs-f16d-explore · Tìm hiểu cấu tạo xe F16D (Learn Vehicle Structure)

**Đã làm**
- Menu **AGVS ▸ Tìm hiểu xe F16D ▸ Gắn tính năng tìm hiểu xe vào cảnh** (`F16DExploreBuilder`): gắn vào cảnh
  `F16D_Explore` do nhóm bố trí, KHÔNG dựng lại nhà xưởng; chạy lại được (xoá `[Explore]` dưới xe + `[ExploreSystem]`
  rồi gắn lại). Bỏ `TrainingUI` cũ + `PlayerInteractor` ở cảnh này; biển thông tin trỏ PartInfo F16D, chữ F4D → F16D.
- 35 bộ phận (`F16DExploreCatalog`: 19 ngoại thất, 16 trong cabin), nội dung từ "Danh mục linh kiện xe kéo AGVS.xlsx"
  (mã F16D-0xx) + giáo trình M-096 (mục 2.3–2.5, Ch.7). Bộ phận chưa có trong danh mục (bình cứu hỏa, chèn bánh, bộ đàm,
  nút dừng khẩn cấp, camera sau) ghi rõ nguồn. PartInfo: `ScriptableObjects/Training/F16D/PI_F16D_*` (thêm trường mã,
  vị trí, cách dùng, kiểm tra trước ca, nguồn). Chạy lại builder không ghi đè nội dung đã sửa (menu "Nạp lại… (ghi đè)").
- **Khám phá tự do**: WASD, tâm ngắm lia tới đâu bộ phận sáng tới đó + chấm + tên; E thẻ thông tin, R chi tiết,
  F vào/ra ghế lái để xem cabin. **Xem 360°**: giữ chuột xoay, con lăn phóng to, bấm chọn → camera bay tới bộ phận,
  C ngoại thất/cabin, H hiện tên tất cả, dải ảnh bộ phận tự chụp từ mô hình. Màn chọn chế độ, tiến độ x/35, tạm dừng
  (Esc), chuyển cảnh mờ, mọi bảng có tween.
- Làm sáng: shader `Art/Shaders/Training/PartHighlight` + `M_PartHighlight` vẽ chồng mesh (không đổi material xe).
- Collider bộ phận: hộp bao cho chi tiết ≤ 35 cm / mảnh dài / mesh lưu tỉ lệ rất nhỏ (bánh xe: mesh ~5 cm × scale 10
  bị PhysX làm rỗng); còn lại MeshCollider. Cabin: builder dò sẵn điểm nhìn không bị che (vd. màn EDM sau vô-lăng).
- Người chơi: đi 1,8 m/s, chạy 3,6 m/s, mắt 1,65 m (xe cao 2,2 m, bánh Ø 1,04 m), FOV 62, near 0,03; camera bật hậu kỳ
  + SMAA. Ánh sáng: Volume riêng `ScriptableObjects/Config/VP_F16D_Explore` (ưu tiên 10: phơi sáng −0,2, bloom 0,3,
  vignette); ambient 1,0. Không sửa `Global Volume Profile` dùng chung với F4D.
- Logo `Art/Textures/UI/T_AGVS_Logo_White`, `T_AGVS_Icon`; `SceneNames.F16DExplore` + Build Settings.
- Test: `ExploreProgressTests` (EditMode), `F16DExploreSmokeTests` (PlayMode).

**Quyết định**: UI dựng bằng code (uGUI) như `TrainingUI`, font Segoe UI của Windows (đủ dấu, không kèm file font).
Dự án dùng Linear color space → nền UI để alpha ≥ 0,95 mới đủ tối. `FirstPersonController` thêm `Configure`, cờ tự xử
lý phím F, Toast tuỳ chọn — cảnh F4D không đổi hành vi.

**Cách test**: mở `Scenes/Training/F16D_Explore.unity` ▸ Play ▸ "Khám phá tự do": tới bánh xe → bánh sáng cam + chấm
+ "Bánh xe & lốp", E → thẻ (F16D-009, 8,27 bar), R → chi tiết, Esc đóng; nhắm cửa cabin → F → ghế lái; Tab → 360°:
kéo chuột xoay, bấm móc kéo trước → camera bay tới; C → cabin, bấm màn EDM → nhìn rõ qua vô-lăng. Test Runner EditMode
24/24, PlayMode 2/2; AGVS ▸ Kiểm tra cấu trúc dự án hợp lệ.

**Ảnh hưởng Agent-Rules**: 01 §4 (Training, Editor → URP Runtime), 05 §1, §2.

**Gợi ý cho người làm tiếp**: giảng viên rà nội dung 35 PartInfo (nhất là 5 bộ phận ghi nguồn "theo mô hình"/chung);
có thể gán ảnh thật vào PartInfo.Image; F4D dùng lại được cả hệ thống bằng một catalog + builder tương tự.

### 2026-10-22 · CHORE-structure-warnings · Dọn 4 cảnh báo "Kiểm tra cấu trúc dự án"

**Đã làm**: `Assets/Assets/Objects/large_container.fbx` (không asset nào dùng, khác bản `large_container_prefab.fbx` mà
prefab đang dùng) → chuyển vào `Art/Models/Warehouse/large_container.fbx` (giữ GUID), xoá thư mục rỗng `Assets/Assets`.
Xoá `Assets/UniversalRenderPipelineGlobalSettings.asset` + `Assets/DefaultVolumeProfile.asset` — bản trùng do Unity
tự tạo; GraphicsSettings vẫn dùng bản trong `Assets/Settings/` (đã kiểm tra trước và sau khi xoá).

**Cách test**: AGVS ▸ Kiểm tra cấu trúc dự án → "Cấu trúc dự án hợp lệ ✔"; Project Settings ▸ Graphics ▸ URP Global
Settings trỏ `Assets/Settings/UniversalRenderPipelineGlobalSettings.asset`; mở cảnh F4D_Explore, ánh sáng/hậu kỳ như cũ.

**Lưu ý**: nếu Unity tạo lại 2 file URP ở gốc `Assets/` thì xoá đi, không check-in.

### 2026-10-22 · (chờ mã task) · F16D: bảng điều khiển đối chiếu M-096, chuẩn bị màn hình cho code

**Đã làm** (Blender `F16D_Unity.blend` → xuất lại FBX, hình học cũ không đổi — lệch tối đa 1 µm):
- Thêm mặt hiển thị riêng UV 0..1: `Dash_EDM_Screen` (120 × 67,5 mm, nằm trong hốc màn EDM), `Dash_Spicer_Display`
  (cửa sổ LED 7 đoạn), `Dash_Spicer_LED_D/F`; material mới `M_F16D_Screen_EDM`, `M_F16D_Screen_Spicer` (URP Unlit),
  `M_F16D_Light_Indicator` (Lit, emission bật, mặc định tắt); texture tạm `T_F16D_Screen_EDM_Home` (bố cục theo ảnh EDM
  trong giáo trình) và `T_F16D_Screen_Spicer` ("01").
- Đổi tên 59 object bảng điều khiển theo chức năng (`Dash_EDM_Btn_L1…R7`, `Dash_Switch_Hazard`, `Dash_Knob_AC_Air`,
  `Dash_KeySwitch`…); pivot về tâm bộ phận, trục Unity local +Z hướng về người lái (xoay núm quanh Z, bập bênh quanh X).
- Tài liệu đối chiếu + bảng tên: `AGVS_Model_3D/Vehicle/F16D/04_Docs/F16D_Dashboard_Controls.md`; tên cũ → mới thêm
  vào `F16D_rename_map.csv`.

**Cách test**: kéo `Art/Models/Vehicles/F16D/Src/F16D.fbx` vào cảnh, nhìn từ ghế lái: màn EDM hiện trang chính tạm
(cầu trước/sau, BLISS-FOX, N, 2WS, đồng hồ km/h và nhiên liệu), cửa sổ SPICER hiện "01" đỏ; chọn `Dash_Knob_AC_Air`
→ Rotate quanh Z ở chế độ Local: núm xoay tại chỗ. Reimport FBX: Console 0 cảnh báo.

**Gợi ý cho người làm tiếp**: code màn hình gán `RenderTexture` (EDM 1280×720, SPICER 512×374) vào `_BaseMap` của
renderer `Dash_EDM_Screen` / `Dash_Spicer_Display`; LED D/F dùng `MaterialPropertyBlock` `_EmissionColor`. STATION
FRONT/REAR, các công tắc phụ 11–28, màn EATON/TDM DANA chưa có object 3D (xem file đối chiếu).

### 2026-10-22 · (chờ mã task) · Nhập model F16D (từ F16D.unitypackage, đã tối ưu)

**Đã làm**: Không import thẳng package (nó rải `F16D new.fbx`, `F16D Material/`, `F16D Texture/`, `TutorialInfo/` ra gốc `Assets/`). Xử lý ngoài Unity rồi đặt vào `Art/Models/Vehicles/F16D/{Src,Material,Texture}`:
- Tên: 68 material `M_F16D_*` (gộp 3 cặp trùng: bolt/bolt in, led/led.001, Glass refection/glass reflection), 47 texture `T_F16D_*` (sửa tên sai chính tả, tên tiếng Việt, `5117.jpg`, `Gemini_Generated_Image…`). GUID giữ nguyên nên material vẫn trỏ đúng texture. Bảng tên cũ → mới: `AGVS_Model_3D/Vehicle/F16D/04_Docs/F16D_rename_map.csv`.
- Logo Vietjet → logo AGVS: 3 chỗ trong `T_F16D_Body_Main_BaseColor` (2 dải đỏ: logo trắng, 1 tấm vàng: logo màu), 2 chỗ trong `T_F16D_Body_Panel_Mock_BaseColor`, decal kính 2 cửa (`T_F16D_Decal_AGVS_DoorGlass`). Logo Bliss-Fox (hãng xe) giữ nguyên.
- Tối ưu: texture 191,5 MB → 57,6 MB (8192 → 4096/2048, normal map 4096 → 2048 RGB, bỏ kênh alpha thừa; Max Size import = kích thước thật); FBX 122 MB → 11 MB (bỏ texture nhúng trong FBX, chia tam giác để Unity không bỏ mặt, xoá 1 mesh rỗng, gán material cho 3 object thiếu).
- FBX có gốc `F16D` (rotation 0), Y lên, đầu xe +Z, đơn vị mét; 506 object, ~347k tam giác; kích thước 2,3 × 2,2 × 5,95 m (không tính gương cần dài) — giáo trình M-096: 2,3 × 2,1 × 5,706 m.

**Cách test**: mở Project `Assets/_AGVS/Art/Models/Vehicles/F16D/Src/F16D.fbx` → kéo vào cảnh: xe đứng trên sàn, đầu xe hướng +Z, không có material hồng hay `Lit`, logo AGVS trên dải đỏ hai bên và kính cửa; Console không có cảnh báo "self-intersecting".

**Gợi ý cho người làm tiếp**: tạo `Prefabs/Vehicles/F16D.prefab` (Prefab Variant) và builder/cảnh `F16D_Explore`; tên object trong FBX vẫn là tên gốc của người dựng (có dấu cách, `.001`), chưa đổi (riêng bảng điều khiển đã đổi — xem mục trên); decal `T_F16D_Decal_BatteryIsolator` có chữ sai chính tả sẵn ("ISOLATCOR").

### 2026-10-22 · (chờ mã task) · F4D: model mới, prefab, builder, dựng lại cảnh tìm hiểu xe

**Đã làm**

- Model F4D làm lại trong Blender (nguồn `AGVS_Model_3D/Vehicle/F4D/02_Blender/F4D_Unity.blend`): tỉ lệ thật (rộng 1,44 m, cao cabin 2,0 m, dài 2,84 m — khớp ảnh xe thật; giáo trình ghi dài 3,295 m nhưng không khớp ảnh nên giữ theo ảnh), cây phân cấp Body/Glass/Lights/Mirrors/Wipers/Hitch/Equipment/Interior/Dashboard/Wheels, pivot đúng (bánh ở tâm trục, gốc ở mặt đất giữa hai trục), logo AGVS thay Vietjet, 40 material `M_F4D_*` + 22 texture `T_F4D_*`, đèn báo đồng hồ tô màu theo ảnh giáo trình VJC-VJAA-M-095 tr. 2-8, thêm màn LCD, lốp đen/mâm trắng.
- Xuất FBX không dùng "Apply Transform" của Blender (làm mọi object xoay 90° trong Unity); quy đổi trục làm sẵn trong dữ liệu → trong Unity mọi transform = 0, Y lên, đầu xe +Z.
- `Art/Models/Vehicles/F4D/Src/F4D.fbx` + `Material/` (40) + `Texture/` (22, decal Max Size 8192); kính, đèn Transparent.
- `Prefabs/Vehicles/F4D.prefab`: Prefab Variant của FBX mới (giữ GUID cũ; FBX cũ đã bị xoá nên prefab trước đó bị mất nguồn).
- `F4DTrainingSceneBuilder`: nhận bộ phận theo tên mới (`Classify`), tìm object ở mọi cấp (`FindDeep`), đơn vị mét (mắt người lái = đáy ghế + 0,78 m, điểm ra xe cách tay nắm 1 m, lún lốp 1 cm), nhóm đèn theo material `M_F4D_Light_*`, đèn báo đồng hồ theo tiền tố `Dash_Warn/Lamp/Icon/Turn/Gear`.
- `F4DVehicleState.LightGroup`: tuỳ chọn phát sáng theo Base Color (bật cho nhóm đèn báo đồng hồ) để đèn xanh/đỏ/cam không bị ánh trắng.
- Dựng lại `Scenes/Training/F4D_Explore.unity`: 259 mesh, đủ 21 nhóm bộ phận, đèn pha 2, xi nhan 5/5, hậu 8, xoay 1, đồng hồ 21.
- Gương phản chiếu thật: mặt gương (2 gương hông + gương chiếu hậu) có material riêng `M_F4D_Mirror` (trước dùng kính trong suốt nên nhìn xuyên được), shader `Art/Shaders/Vehicles/PlanarMirror.shader`, component `AGVS.Vehicles.PlanarMirror` (camera đối xứng qua mặt gương → RenderTexture nửa độ phân giải màn hình; chỉ render khi gương trong khung hình và camera cách < 25 m). Builder gắn component, tính mặt phẳng gương ở Editor. `AGVS.Editor` tham chiếu thêm `AGVS.Vehicles`.
- Quạt cabin: `Equip_Fan_Blades` (cánh) có pivot ở tâm trục, **trục local +Z = trục quay** (hướng gió thổi ra) → xoay bằng `transform.Rotate(0, 0, tốc độ * Time.deltaTime)`; `Equip_Fan_Spinner` là con của cánh (chỉ dịch dọc Z). Đây là object DUY NHẤT của F4D có localRotation ≠ 0. Đổi tên `Housing/Cover/Body/Cage` → `Blades/Spinner/Motor/Guard`; material `M_F4D_Fan_Blade` (xám đậm), `M_F4D_Fan_Guard` (lưới đen trong suốt 18 %, hai mặt), động cơ/giá đen.
- Tỉ lệ nhà xưởng: tường, cổng, góc tường, trần hạ 1,31 m — `wall_type_A_sub_01` là móng dưới mặt sàn (đáy cổng, ổ điện, công tắc tính từ mép trên của nó), trước đây bị dựng trên sàn làm cổng lơ lửng 1,31 m, công tắc cao 2,4–2,8 m. Bỏ đế, tường 0–9,17 m, đáy giàn trần 7,52 m. `shelfLarge` thu 0,83 (cao 7,24 m, hở trần 0,55 m), `barrel` thu về cao 0,88 m (phuy 200 L). `PlaceSolid` nhận scale, collider tính đúng khi vật bị thu nhỏ. Các vật khác (cọc tiêu, pallet, rào, thùng, kệ xe nâng) đã đúng cỡ thật.

**Quyết định**

- Tên material/texture đổi trong Blender (nguồn), không đổi trong Unity — xuất lại FBX là giữ được.
- Hai cánh bảng đồng hồ để đen trơn: icon đèn báo là mesh 3D riêng (đã tô màu); texture icon cũ của bản backup trùng chỗ nên bỏ.

**Cách test**

1. Mở `Assets/_AGVS/Scenes/Training/F4D_Explore.unity` (hoặc AGVS ▸ Dựng cảnh tìm hiểu xe F4D), bấm Play.
2. Xe đứng giữa xưởng, đầu xe quay về cổng (−Z), bánh chạm sàn, cao ~2 m (ngang tầm người).
3. Đến cửa bên trái xe, nhắm tay nắm (cao ~1,6 m) → E → vào ghế lái: nhìn qua kính chắn gió, thấy vô lăng, cụm công tắc, đồng hồ có đèn màu và màn LCD.
4. Bảng đồng hồ → E → bật đèn pha / xoay / xi nhan: đèn trước, đèn hậu, đèn xoay sáng đúng chỗ; đèn báo trên đồng hồ sáng đúng màu.
5. Ngồi trong xe nhìn gương hông trái/phải và gương chiếu hậu: thấy cảnh phía sau xe (cọc tiêu, tường) đúng chiều, di chuyển đầu thì ảnh trong gương đổi theo; gương không trong suốt.
6. F → ra khỏi xe, đứng cạnh cửa trái, không kẹt vào thân xe.
7. AGVS ▸ Kiểm tra cấu trúc dự án → chỉ 4 cảnh báo có sẵn (Assets/Assets…, DefaultVolumeProfile, UniversalRenderPipelineGlobalSettings).

**Ảnh hưởng Agent-Rules**: 01 §4 (Vehicles: PlanarMirror; Editor → Vehicles), 05 §1 (thư mục F4D), §2 (shader gương), §5 (đặt tên F4D).

**Gợi ý cho người làm tiếp**: tạo nhánh task rồi check-in (đang ở `/main/develop`); xoá 2 thư mục cũ `Art/Materials/Vehicles/F4D`, `Art/Textures/Vehicles/F4D` nếu không cảnh/prefab nào còn dùng; chưa chạy Test Runner; vùng cọc tiêu quanh xe vẫn theo kích thước xe cũ (13×17 m), có thể thu nhỏ.

### 2026-10-21 · (chờ mã task) · Asset kho hàng + cảnh tìm hiểu xe F4D

**Đã làm**

- Nhập 43 FBX kho hàng + F4D + Green_Towbar từ `Simulation stuffs_FBX_Export` vào `_AGVS/Art/{Models,Materials,Textures,Shaders}/{Warehouse,Vehicles}` (giữ GUID). 45 prefab chuẩn (Prefab Variant của FBX) ở `_AGVS/Prefabs/{Environment/Warehouse,Vehicles}`, dựng bằng `WarehousePrefabBuilder` (đối chiếu với prefab gốc: 42/43 khớp tuyệt đối về renderer, đèn, collider, kích thước).
- Module mới `AGVS.Training` (`Scripts/Runtime/Training`): `FirstPersonController` (camera, không nhân vật), `PlayerInteractor` (tâm ngắm), `PartInfo` (ScriptableObject nội dung), các `*Interactable`, `F4DVehicleState` (bình điện BẬT, động cơ TẮT/khoá, đèn pha/xoay/xi nhan/khẩn cấp), `TrainingUI` (tâm ngắm, bảng thông tin, bảng điều khiển, toast, menu tạm dừng Esc → Tiếp tục/Thoát).
- Cảnh `_AGVS/Scenes/Training/F4D_Explore.unity` dựng bằng menu **AGVS ▸ Dựng cảnh tìm hiểu xe F4D**: nhà xưởng 48×30 m từ asset kho, xe F4D ở giữa có vùng cọc tiêu, 21 nhóm bộ phận có tương tác, vào ghế lái qua tay nắm cửa. Thêm vào Build Settings + `SceneNames.F4DExplore`.
- 21 asset `PartInfo` placeholder ở `ScriptableObjects/Training/F4D` (chạy lại builder không ghi đè nội dung đã điền).
- `Agent-Rules/05_MATERIAL_CONVENTIONS.md` mới.

**Quyết định**

- Xe F4D giữ nguyên tỉ lệ FBX (thân ~13×8 m) theo yêu cầu; scale lại khi có số đo thật.
- Bình điện bật để học viên xem bảng đồng hồ/đèn, nhưng chìa khoá, bàn đạp, cần số, phanh tay chỉ hiện thông báo khoá — đúng mức bài làm quen xe.
- Model không có cửa rời → không có hoạt cảnh mở cửa; tay nắm cửa đưa thẳng vào ghế lái.
- Đọc phím bằng `Keyboard.current`/`Mouse.current` (chưa dùng `InputSystem_Actions`) vì action map chưa có; chuyển sang action map khi CB-4.2 tạo map.
- UI dựng bằng code (uGUI + font LegacyRuntime hỗ trợ tiếng Việt), màu từ `UiTheme`.

**Cách test**

1. Mở `Assets/_AGVS/Scenes/Training/F4D_Explore.unity`, bấm Play.
2. WASD đi, chuột nhìn: chấm trắng giữa màn hình; nhắm vào bánh xe → chấm chuyển cam, hiện "Bánh xe & lốp [E] Xem thông tin"; bấm E → bảng thông tin bên phải, E/Esc đóng.
3. Nhắm tay nắm cửa cabin (phía ghế lái, tay nắm ở cao ~6 m nên đứng sát xe) → E → camera vào ghế lái; nhắm bảng đồng hồ → E → bảng điều khiển: bật đèn pha, đèn xoay, xi nhan; "Khởi động động cơ" chỉ báo bị khoá.
4. Nhắm chìa khoá / bàn đạp → thông báo vàng "không được khởi động". F → ra khỏi xe.
5. Esc → menu Tạm dừng (game dừng), Tiếp tục / Thoát.
6. AGVS ▸ Kiểm tra cấu trúc dự án → chỉ còn 5 cảnh báo có sẵn từ trước (xem dưới).

**Ảnh hưởng Agent-Rules**: 05 mới; 00 (bảng), 01 §3 (Scenes/Training, ScriptableObjects/Training), 01 §4 (AGVS.Training, AGVS.Editor thêm tham chiếu), CLAUDE.md.

**Gợi ý cho người làm tiếp**: điền nội dung 21 PartInfo; cảnh báo cấu trúc có sẵn cần chủ project xử lý: `Assets/Assets/Objects/large_container.fbx`, `Assets/DefaultVolumeProfile.asset`, `Assets/UniversalRenderPipelineGlobalSettings.asset`, `Assets/Settings.meta.private.0`. Chưa chạy Test Runner.

### 2026-10-16 · CB-4.1 (bổ sung) · Thư mục Agent-Rules + nhánh /main/develop

**Đã làm**: Gom file quy tắc vào `Agent-Rules/`: 00_READ_FIRST (thứ tự đọc), 01_PROJECT_RULES (AGENTS.md cũ),
02_VERSION_CONTROL (§7 UVC cũ + luồng develop), 03_PROGRESS (PROGRESS.md cũ), 04_CHECKIN_TEMPLATE. Root chỉ còn
`AGENTS.md` + `CLAUDE.md` làm cổng vào. Tạo nhánh `/main/develop` từ cs:1.
**Quyết định**: Luồng nhánh task → `/main/develop` → `/main` giống 3 repo git; `/main` là bản demo, chỉ Cao Thành Duy
merge sau khi build + test (02 §5). Thư mục đặt ngoài `Assets/` nên Unity không import.
**Cách test**: mở `Agent-Rules/00_READ_FIRST.md` → các link 01–04 mở đúng file; trong Claude Code gõ `/memory`
thấy 5 file `Agent-Rules/` được nạp; UVC ▸ Branches có `/main/develop`.
**Ảnh hưởng Agent-Rules**: tạo thư mục; 01 §0, §7, §9 sửa; 02 mới.

### 2026-10-16 · CB-4.1 · Cấu trúc dự án Unity

**Đã làm**

- Thư mục `Assets/_AGVS/{Art,Audio,Prefabs,Scenes,ScriptableObjects,Scripts,Tests}` + `Assets/ThirdParty`; xoá
  TutorialInfo/Readme của template; SampleScene → `Scenes/Dev/Sandbox`.
- 9 assembly: `AGVS.Core`, `Networking`, `Telemetry`, `Vehicles`, `Scenarios`, `UI`, `Editor`, `Tests.EditMode`,
  `Tests.PlayMode` (phụ thuộc một chiều).
- Code nền: `GameBootstrap` (cảnh Bootstrap, đọc tham số Launcher, nạp cảnh tiếp), `AppConfig` (asset),
  `LaunchArgs`, `SceneNames`, `AgvsLog`, `ApiClient` + `ApiError` (lỗi chuẩn Backend), `AuthSession` (đổi vé —
  chờ endpoint), `TelemetryBuffer`, `IDrivableVehicle`, `ScenarioDefinition`, `UiTheme`.
- Build Settings: `Bootstrap` (0) → `Sandbox` (1). Player: company "AGVS Team", product "AGVS Simulator".
- Menu **AGVS ▸ Kiểm tra cấu trúc dự án**; 13 test EditMode + 1 test PlayMode.
- Bộ quy tắc `Agent-Rules/` + cổng vào `AGENTS.md`, `CLAUDE.md`, `README.md` (comment check-in bắt buộc có cách test).

**Quyết định**

- Assembly theo module để biên dịch nhanh và chặn phụ thuộc vòng; logic thuần tách khỏi MonoBehaviour để test EditMode.
- Unity không tự đăng nhập: Launcher đưa vé dùng một lần qua dòng lệnh (khớp thiết kế Backend).
- DTO dùng `JsonUtility` (không thêm package JSON) → field public camelCase trùng tên Backend.
- UVC: nhánh task → `/main/develop` → `/main` (bản demo, chỉ Cao Thành Duy merge); khoá cảnh/prefab trước khi sửa.

**Cách test**

1. Mở `Assets/_AGVS/Scenes/Core/Bootstrap.unity`, bấm Play → Console có `[AGVS/Boot] Khởi động AGVS Simulator 0.1.0 …`
   và cảnh báo "Không có vé từ Launcher → chạy chế độ dev", cảnh tự chuyển sang `Sandbox`.
2. Menu AGVS ▸ Kiểm tra cấu trúc dự án → Console "Cấu trúc dự án hợp lệ ✔".
3. Test Runner ▸ EditMode ▸ Run All → 13/13; PlayMode ▸ Run All → 1/1.

**Ảnh hưởng Agent-Rules**: tạo mới toàn bộ.

**Gợi ý cho người làm tiếp**: CB-4.2 — tạo action map "Vehicle" trong InputSystem_Actions, viết
`TowbarTugController : IDrivableVehicle` trong `AGVS.Vehicles`, prefab `Prefabs/Vehicles/F16D`, thử trong Sandbox.

---

## Mẫu mục nhật ký

```md
### YYYY-MM-DD · <TASK-ID> · <tên ngắn>

**Đã làm**: …
**Quyết định**: … (vì sao)
**Cách test**: các bước + kết quả mong đợi (giống comment check-in)
**Ảnh hưởng Agent-Rules**: không / file 01 §… / 02 / 04 đã sửa
**Gợi ý cho người làm tiếp**: …
```
