using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AGVS.Training
{
    /// <summary>
    /// Điều khiển xe khi người học ngồi ghế lái ở chế độ Khám phá tự do (chìa khoá, xi-nhan, đèn…). ExploreController dùng
    /// chung cho mọi xe chỉ biết lớp này; xe nào không có (F16D, cần kéo, dolly) thì bỏ qua.
    /// </summary>
    public abstract class ExploreVehicleControls : MonoBehaviour
    {
        /// <summary>Thông báo ngắn cho người học (chữ, có phải cảnh báo không) — ExploreController hiện thành toast.</summary>
        public event Action<string, bool> Message;

        /// <summary>Đang "Xem hoạt động": demo tự điều khiển đèn / chìa → trạng thái xe không được ghi đè.</summary>
        public bool Suspended { get; set; }

        /// <summary>Bảng trạng thái + phím (chữ TMP có rich text); chỉ đổi chuỗi khi trạng thái đổi.</summary>
        public abstract string StatusText { get; }

        /// <summary>Đọc phím điều khiển xe — gọi mỗi khung hình khi đang ngồi ghế lái và không mở bảng nào.</summary>
        public abstract void HandleInput(Keyboard kb);

        /// <summary>Tắt hết, chìa về OFF ngay (trước khi Xem hoạt động, khi về màn chọn chế độ).</summary>
        public abstract void ResetState();

        protected void Say(string text, bool warning = false) => Message?.Invoke(text, warning);
    }
}
