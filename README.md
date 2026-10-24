# AGVS-Simulation — quản lý task Unity

Repo này **không chứa code**. Mã nguồn Unity (AGVS Simulator) nằm trên **Unity Version Control**
(`AGVS-Simuation-Unity@agvs-capstone-project`). Repo chỉ dùng để quản lý **issue** cho mảng Unity và các việc chung của
dự án, gắn với board [AGVS System Task](https://github.com/users/Cao-Thanh-Duy/projects/4).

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
