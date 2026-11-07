# 00_READ_FIRST.md — Bộ quy tắc AGVS-Simulation (Unity)

> **AI Agent (Claude Code, Unity AI, Cursor, Copilot, Codex, Gemini…) và thành viên nhóm: ĐỌC HẾT mọi file trong thư
> mục `Agent-Rules/` theo đúng thứ tự dưới đây TRƯỚC khi sửa bất cứ thứ gì.** Không bỏ file nào. Chưa đọc đủ →
> chưa được sửa asset, viết code, tạo nhánh hay check-in.

| Thứ tự | File                                                   | Nội dung                                                         |
| ------ | ------------------------------------------------------ | ---------------------------------------------------------------- |
| 00     | `00_READ_FIRST.md` (file này)                          | mục lục, thứ tự đọc                                              |
| 01     | [`01_PROJECT_RULES.md`](./01_PROJECT_RULES.md)         | bối cảnh, công nghệ, thư mục, assembly, hợp đồng API, quy ước, test |
| 02     | [`02_VERSION_CONTROL.md`](./02_VERSION_CONTROL.md)     | UVC: `/main` / `/main/develop` / nhánh task, khoá file, merge, phát hành |
| 03     | [`03_PROGRESS.md`](./03_PROGRESS.md)                   | tiến độ, việc đang mở, nhật ký (đọc "Đang mở" + 3 mục mới nhất)  |
| 04     | [`04_CHECKIN_TEMPLATE.md`](./04_CHECKIN_TEMPLATE.md)   | mẫu comment check-in — **bắt buộc có Cách test từng bước**       |
| 05     | [`05_MATERIAL_CONVENTIONS.md`](./05_MATERIAL_CONVENTIONS.md) | shader, bóng đổ giả, import texture/audio, đặt tên, prefab kho hàng |
| 06     | [`06_UI_AUDIO_GUIDE.md`](./06_UI_AUDIO_GUIDE.md)         | bàn giao âm UI: mapping, thay/thêm clip, tuning, tích hợp scene mới, kiểm thử |
| 07     | [07_VEHICLE_AUDIO_GUIDE.md](./07_VEHICLE_AUDIO_GUIDE.md) | âm xe F4D/F16D: bank, adapter, settings nhiều scene, nguồn và kiểm thử |

## Luật cứng (tóm tắt — chi tiết ở 01, 02, 04)

1. Làm đúng task ID trên nhánh `/main/develop/<TASK-ID>-…`. **Không check-in / merge vào `/main` hoặc
   `/main/develop`**; `/main` là bản demo, chỉ **Cao Thành Duy** merge.
2. Check-in dưới tài khoản UVC của người giao việc, không để AI làm tác giả.
3. Comment check-in theo 04: làm gì, file nào, **cách test từng bước**, kết quả mong đợi.
4. Trước check-in: Console 0 lỗi, Test Runner qua, AGVS ▸ Kiểm tra cấu trúc dự án sạch → cập nhật `03_PROGRESS.md`.

## Thêm / sửa quy tắc

- File mới đặt số tiếp theo (`05_…md`), thêm vào bảng trên **và** vào `CLAUDE.md` ở root (dòng `@Agent-Rules/…`).
- Root `AGENTS.md` + `CLAUDE.md` chỉ là cổng vào trỏ về thư mục này — không viết quy tắc ở đó.
