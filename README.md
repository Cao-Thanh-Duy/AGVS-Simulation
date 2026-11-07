# AGVS-Simulation — quản lý task Unity và bản sao mã nguồn để review

Mã nguồn Unity (AGVS Simulator) có **nguồn chính** trên **Unity Version Control**
(`AGVS-Simuation-Unity@agvs-capstone-project@unity`, nhánh `/main/develop`). Repo này dùng để quản lý **issue** cho mảng
Unity và các việc chung của dự án, gắn với board [AGVS System Task](https://github.com/users/Cao-Thanh-Duy/projects/4),
và giữ **bản sao chỉ đọc** của phần code Unity cho giảng viên và công cụ rà soát.

## Bản sao mã nguồn (thư mục `unity/`)

| | |
| --- | --- |
| Nguồn | Unity Version Control, label **`review-2`** = changeset **cs:139** của `/main/develop` |
| Tag ở repo này | **`review-2`** |
| Có | `Assets/_AGVS/Scripts` (runtime + editor, 10 assembly), `Assets/_AGVS/Tests` (EditMode, PlayMode), `Assets/_AGVS/ScriptableObjects` (kịch bản, cấu hình dạng text), `Packages/manifest.json`, `Packages/packages-lock.json`, `ProjectSettings`, `Agent-Rules` |
| Không có | Mô hình 3D, texture, âm thanh, scene và prefab (`Art`, `Audio`, `Scenes`, `Prefabs`), plugin bên thứ ba (`Assets/Plugins`, gói PrimeTween `.tgz`) — chỉ có trên UVC |

Không sửa code ở đây: mọi thay đổi check-in trên UVC; khi gắn label mới thì chép lại thư mục `unity/` và gắn tag cùng tên.

| Mảng | Nơi tạo issue |
| --- | --- |
| Unity (xe & mô phỏng, dữ liệu & logic, giao diện, scene & kịch bản) | repo này |
| Chung (tích hợp, kiểm thử, phát hành) | repo này |
| Backend API | [AGVS-Backend](https://github.com/Cao-Thanh-Duy/AGVS-Backend) |
| Web Portal | [AGVS-Web](https://github.com/Cao-Thanh-Duy/AGVS-Web) |
| Launcher | [AGVS-Launcher](https://github.com/Cao-Thanh-Duy/AGVS-Launcher) |

## Quy ước

- Mỗi task một issue, nằm trên board; người phụ trách = **Assignees** (GitHub tự gửi thông báo khi được gán).
- Nhánh UVC: `/main/develop/<MÃ-TASK>-<mô-tả>`; comment check-in ghi `Refs Cao-Thanh-Duy/AGVS-Simulation#<số>`.
- Xong việc: check-in + merge vào `/main/develop` (Cao Thành Duy duyệt) → đóng issue → board tự chuyển **Done**.
