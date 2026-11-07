# 04_CHECKIN_TEMPLATE.md — Mẫu comment check-in (Unity Version Control) — BẮT BUỘC

Copy khung dưới vào ô comment khi check-in (cửa sổ Unity Version Control ▸ Pending Changes, hoặc `cm ci -c "…"`).
Người review (Cao Thành Duy) làm đúng theo phần **Cách test** để kiểm tra trước khi merge vào `/main/develop` — thiếu phần đó
thì changeset bị trả lại.

```
<type>(<TASK-ID>): <mô tả ngắn, tiếng Việt, ≤ 72 ký tự>

ĐÃ LÀM
- <việc 1: thêm/sửa gì, vì sao>
- <việc 2>

FILE / ASSET CHÍNH
- <Assets/_AGVS/...> — <vai trò>
- <cảnh/prefab đã sửa (đã khoá)>

CÁCH TEST
1. Mở cảnh <Assets/_AGVS/Scenes/...unity> (hoặc: Play từ cảnh Bootstrap)
2. <thao tác: phím / nút / menu cần bấm, giá trị cần chỉnh trong Inspector>
3. <thao tác tiếp theo>
4. Test Runner ▸ <EditMode|PlayMode> ▸ chạy <tên test / Run All>

KẾT QUẢ MONG ĐỢI
- <điều nhìn thấy/đo được ở bước 2–3: vd. xe dừng trong 0,5 m trước vạch, HUD hiện 0 km/h>
- <log trong Console: vd. [AGVS/Boot] Khởi động …>
- Test: <n>/<n> qua

ẢNH HƯỞNG / LƯU Ý
- <hợp đồng với Launcher/Backend có đổi không; package mới; cảnh/prefab người khác cần lấy lại>
- <việc còn dở, giới hạn đã biết>
```

**type** ∈ `feat` (tính năng) · `fix` (sửa lỗi) · `art` (mô hình/vật liệu/âm thanh) · `scene` (bố trí cảnh) ·
`refactor` · `test` · `docs` · `chore` (cấu hình, package).

## Ví dụ

```
feat(CB-4.2): bộ điều khiển xe F16D — ga, phanh, lái, phanh tay

ĐÃ LÀM
- Thêm TowbarTugController (AGVS.Vehicles) cài IDrivableVehicle: ga/phanh tuyến tính, giới hạn 25 km/h
- Phanh tay chặn xe khi đỗ; HUD tốc độ đọc qua IDrivableVehicle

FILE / ASSET CHÍNH
- Assets/_AGVS/Scripts/Runtime/Vehicles/TowbarTugController.cs
- Assets/_AGVS/Prefabs/Vehicles/F16D.prefab (đã khoá)
- Assets/_AGVS/Scenes/Dev/Sandbox.unity — đặt 1 xe F16D ở gốc toạ độ

CÁCH TEST
1. Mở Assets/_AGVS/Scenes/Dev/Sandbox.unity, bấm Play
2. Giữ W 3 giây → xe tiến; nhả W, giữ S → xe giảm tốc rồi dừng
3. Bấm Space (phanh tay), giữ W → xe không chạy
4. Test Runner ▸ EditMode ▸ Run All

KẾT QUẢ MONG ĐỢI
- Tốc độ trên HUD tăng dần, không vượt 25 km/h
- Bước 3: tốc độ giữ 0 km/h, Console không lỗi
- Test: 16/16 qua

ẢNH HƯỞNG / LƯU Ý
- Điều khiển xe bằng bàn phím + chuột qua InputSystem_Actions (Vehicle map)
```
