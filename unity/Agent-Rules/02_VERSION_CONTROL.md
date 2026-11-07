# 02_VERSION_CONTROL.md — Quy tắc Unity Version Control (UVC)

> Thuộc bộ [`Agent-Rules/`](./00_READ_FIRST.md). Repo: `AGVS-Simuation-Unity@agvs-capstone-project@unity` (UVC Cloud,
> không dùng git). Người duy nhất được merge vào `/main`: **Cao Thành Duy**.

## 1. Mô hình nhánh

```
/main/develop/<TASK-ID>-…  ── merge ──▶ /main/develop ── merge "release" (Cao Thành Duy) ──▶ /main  (bản DEMO)
                                              ▲                                              │
              /main/hotfix-<TASK-ID>-… ───────┴──────────────── merge ◀──────────────────────┘
```

| Nhánh                        | Vai trò                                                            | Ai đưa code vào                                       |
| ---------------------------- | ------------------------------------------------------------------ | ----------------------------------------------------- |
| `/main`                      | **Bản demo** — mở Bootstrap, Play, build đều chạy, không lỗi       | Chỉ **Cao Thành Duy**, chỉ merge từ `/main/develop` (hoặc hotfix) |
| `/main/develop`              | Bản tích hợp — mọi task merge vào đây trước, chạy ổn mới lên `/main` | Merge từ nhánh task; Cao Thành Duy (hoặc người Duy chỉ định) |
| `/main/develop/<TASK-ID>-…`  | 1 task = 1 nhánh, tạo từ changeset mới nhất của `/main/develop`    | Người làm task                                        |
| `/main/hotfix-<TASK-ID>-…`   | Lỗi gấp trên `/main` sát buổi demo, tạo từ `/main`                 | Người sửa; merge vào `/main` rồi vào lại `/main/develop` |

- **Không ai check-in thẳng lên `/main` hoặc `/main/develop`** (kể cả AI Agent).
- Tên nhánh không dấu, kebab-case, có mã task: `/main/develop/CB-4.2-f16d-controller`.
- Bắt đầu task: cửa sổ Unity Version Control ▸ Branches ▸ chuột phải `/main/develop` ▸ **Create child branch** ▸
  đặt tên ▸ Switch workspace. Hoặc dòng lệnh:
  ```
  cm branch create /main/develop/CB-4.2-f16d-controller
  cm switch br:/main/develop/CB-4.2-f16d-controller
  ```

## 2. Khoá file (tránh xung đột không merge được)

- Cảnh (`*.unity`), prefab lớn, `*.fbx`, `*.png/psd`, `ProjectSettings/*` gần như **không merge được** → trước khi
  sửa: **Checkout/Lock** trong cửa sổ Unity Version Control để người khác thấy bạn đang giữ.
- Mỗi người thử nghiệm trong cảnh `Scenes/Dev/<ten>_*.unity` của mình; chỉ sửa cảnh chung khi đã khoá.
- Bật **Smart Locks** cho `*.unity *.prefab *.fbx *.png *.psd` ở UVC Cloud (Organization ▸ Lock rules).

## 3. Check-in

- **Bỏ qua / ẩn file**: file **chưa** có trong repo → thêm vào `ignore.conf`; file **đã** có trong repo mà Unity tự ghi lại
  (vd. TMP `*SDF.asset`) → thêm vào `hidden_changes.conf` (đã check-in, cả nhóm dùng chung). Không check-in các thay
  đổi tự sinh đó; khi cần đưa lên có chủ ý thì bật "Show hidden changes" trong Pending Changes.

- Comment **bắt buộc** theo [`04_CHECKIN_TEMPLATE.md`](./04_CHECKIN_TEMPLATE.md): tiêu đề `<type>(<TASK-ID>): mô tả`,
  **Đã làm**, **File/asset chính**, **Cách test (từng bước)**, **Kết quả mong đợi**, **Ảnh hưởng / lưu ý**.
- Mỗi changeset một việc trọn vẹn, chạy được. Không check-in cảnh đang lỗi Missing Script / Missing Prefab.
- Luôn check-in **file + .meta cùng nhau**; đổi tên/di chuyển asset **trong Unity** (không trong Explorer) để giữ GUID.
- Tác giả changeset là tài khoản UVC của chính thành viên. AI Agent làm hộ → check-in dưới phiên đăng nhập UVC của
  người giao việc, không ghi tên AI làm tác giả.

## 4. Merge nhánh task → `/main/develop`

- Xong task: check-in trên nhánh của mình → báo Cao Thành Duy review (gửi tên nhánh + số changeset).
- Người merge làm đúng phần **Cách test** trong comment, qua hết mới: chuyển workspace sang `/main/develop` ▸
  Branches ▸ chuột phải nhánh task ▸ **Merge from this branch** ▸ check-in kết quả merge với comment
  `merge(<TASK-ID>): <tiêu đề changeset gốc>`.
- `/main/develop` có changeset mới khi nhánh mình chưa merge → merge `/main/develop` vào nhánh mình trước, xử lý xung
  đột ở nhánh mình.
- AI Agent **không tự merge** trừ khi Cao Thành Duy bảo rõ trong chat. Merge xong: đánh dấu/xoá nhánh task.

## 5. Phát hành `/main/develop` → `/main` (chỉ Cao Thành Duy)

`/main` là bản đem đi demo nên chỉ lên khi chắc chắn không lỗi:

1. Mọi task cần cho buổi demo đã merge vào `/main/develop`.
2. Trên `/main/develop` mới nhất: Console 0 lỗi; Test Runner EditMode + PlayMode qua hết; AGVS ▸ Kiểm tra cấu trúc
   dự án sạch; Play từ `Bootstrap` đi hết các kịch bản sẽ demo.
3. **Build Windows** (File ▸ Build Profiles ▸ Windows ▸ Build) và chạy thử bản build qua Launcher (`--launch-ticket`
   …) trên máy sạch.
4. Cập nhật `03_PROGRESS.md` + tăng `PlayerSettings.bundleVersion` nếu cần.
5. Merge `/main/develop` → `/main`, comment `release: vX.Y.Z — <tóm tắt>`; tạo label `vX.Y.Z` trên changeset đó
   (`cm label create lb:vX.Y.Z --changeset=<cs>`).

Hotfix: `/main/hotfix-<TASK-ID>-…` từ `/main` → Duy merge vào `/main` → merge `/main` vào lại `/main/develop` ngay.

## 6. Quyền trên UVC Cloud

Organization ▸ Repositories ▸ Permissions: chỉ Cao Thành Duy có quyền check-in/merge vào `/main`; `/main/develop`
chỉ nhận merge (Duy hoặc người được chỉ định). Thành viên khác chỉ check-in nhánh task.
