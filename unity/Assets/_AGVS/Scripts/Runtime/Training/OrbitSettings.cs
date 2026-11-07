using UnityEngine;

namespace AGVS.Training
{
    /// <summary>
    /// Cài đặt chuột của chế độ xem 360° (người học tự chỉnh ở menu Tạm dừng, lưu theo máy bằng PlayerPrefs):
    /// đảo trục X khi kéo chuột (kéo sang trái → xe quay sang phải) và tốc độ zoom bằng con lăn. Logic thuần để test EditMode; lưu/đọc tách riêng.
    /// </summary>
    public sealed class OrbitSettings
    {
        public const float MinZoomSpeed = 0.5f;
        public const float MaxZoomSpeed = 4f;
        public const float ZoomStep = 0.5f;
        /// <summary>Mặc định 2× — bản đầu (1×, mỗi nấc con lăn đổi 12 % khoảng cách) bị góp ý là zoom chậm.</summary>
        public const float DefaultZoomSpeed = 2f;

        private const string InvertKey = "agvs.orbit.invertX";
        private const string ZoomKey = "agvs.orbit.zoomSpeed";

        public bool InvertX { get; set; }

        private float _zoomSpeed = DefaultZoomSpeed;
        public float ZoomSpeed
        {
            get => _zoomSpeed;
            set => _zoomSpeed = Mathf.Clamp(Mathf.Round(value / ZoomStep) * ZoomStep, MinZoomSpeed, MaxZoomSpeed);
        }

        /// <summary>Tăng/giảm tốc độ zoom một nấc (direction = +1 / −1).</summary>
        public void StepZoom(int direction) => ZoomSpeed = _zoomSpeed + Mathf.Sign(direction) * ZoomStep;

        /// <summary>Hệ số nhân góc quay ngang khi kéo chuột theo trục X (đảo trục → −1).</summary>
        public float YawSign => InvertX ? -1f : 1f;

        /// <summary>Số nấc zoom thực tế từ số nấc con lăn đã đọc.</summary>
        public float ScaleZoomSteps(float wheelSteps) => wheelSteps * _zoomSpeed;

        public static OrbitSettings Load()
        {
            var s = new OrbitSettings();
            s.InvertX = PlayerPrefs.GetInt(InvertKey, 0) == 1;
            s.ZoomSpeed = PlayerPrefs.GetFloat(ZoomKey, DefaultZoomSpeed);
            return s;
        }

        public void Save()
        {
            PlayerPrefs.SetInt(InvertKey, InvertX ? 1 : 0);
            PlayerPrefs.SetFloat(ZoomKey, _zoomSpeed);
            PlayerPrefs.Save();
        }
    }
}
