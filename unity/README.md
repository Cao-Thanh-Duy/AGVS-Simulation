# AGVS-Simulation (Unity)

Bản mô phỏng 3D lái xe mặt đất sân bay (BLISS-FOX F16D, F4D) của hệ thống AGVS. Unity 6000.6.5f1 · URP ·
Input System · Unity Version Control.

## Bắt đầu

1. Cài **Unity 6000.6.5f1** qua Unity Hub (đúng bản này).
2. Unity Hub ▸ Add project from repository (Unity Version Control) ▸ `AGVS-Simuation-Unity@agvs-capstone-project`.
3. Mở cảnh `Assets/_AGVS/Scenes/Core/Bootstrap.unity` ▸ Play.
4. Tạo nhánh task từ `/main/develop` trước khi sửa: `/main/develop/<TASK-ID>-mo-ta`. `/main` là bản demo.

Chạy như khi Launcher mở (Build ▸ chạy file exe kèm tham số):

```
"AGVS Simulator.exe" --launch-ticket=<vé> --api=http://localhost:5000/api/v1 --exercise=<id>
```

## Trước khi làm

Đọc hết thư mục [`Agent-Rules/`](./Agent-Rules/00_READ_FIRST.md) (cấu trúc, assembly, quy tắc UVC, khoá file, tiến độ,
mẫu check-in) — **comment check-in phải có cách test từng bước**.
