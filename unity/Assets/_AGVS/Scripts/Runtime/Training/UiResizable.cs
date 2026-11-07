using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace AGVS.Training
{
    /// <summary>
    /// Bảng kéo giãn được theo 8 hướng (4 cạnh + 4 góc) tới tối đa kín màn hình, kéo thanh tiêu đề để dời, nút / bấm đúp
    /// thanh tiêu đề để phóng to kín màn hình ↔ thu về kích thước trước đó. Gắn trên RectTransform của bảng (neo 1 điểm,
    /// pivot giữa); cha của bảng là vùng giới hạn (lớp modal phủ kín Canvas).
    /// </summary>
    public sealed class UiResizable : MonoBehaviour
    {
        [SerializeField] private Vector2 _minSize = new(720, 480);
        [SerializeField] private Vector2 _defaultSize = new(1060, 700);

        // kích thước / vị trí trước khi phóng to — giữ suốt cảnh (bảng chỉ bị tắt, không bị huỷ)
        private Vector2 _restoreSize, _restorePos;
        private bool _hasRestore;

        /// <summary>Kích thước bảng đổi (kéo, phóng to, tween) → bố cục bên trong tính lại.</summary>
        public event Action SizeChanged;
        /// <summary>Đổi giữa phóng to kín màn hình và không (cập nhật icon nút).</summary>
        public event Action<bool> MaximizedChanged;

        private RectTransform Rt => (RectTransform)transform;
        private RectTransform Parent => (RectTransform)transform.parent;

        public Vector2 MinSize => _minSize;

        /// <summary>Bảng đang phủ kín vùng cha (sai số 1 px).</summary>
        public bool IsMaximized
        {
            get
            {
                var p = Parent.rect.size;
                return Rt.sizeDelta.x >= p.x - 1f && Rt.sizeDelta.y >= p.y - 1f;
            }
        }

        public void Setup(Vector2 minSize, Vector2 defaultSize)
        {
            _minSize = minSize;
            _defaultSize = defaultSize;
        }

        /// <summary>Phóng to kín màn hình ↔ thu về kích thước đã xem trước đó (không có thì kích thước mặc định).</summary>
        public void ToggleMaximize()
        {
            if (IsMaximized)
            {
                var size = _hasRestore ? _restoreSize : _defaultSize;
                var pos = _hasRestore ? _restorePos : Vector2.zero;
                AnimateTo(pos, size);
                MaximizedChanged?.Invoke(false);
            }
            else
            {
                _restoreSize = Rt.sizeDelta;
                _restorePos = Rt.anchoredPosition;
                _hasRestore = true;
                AnimateTo(CenterOfParent(), Parent.rect.size);
                MaximizedChanged?.Invoke(true);
            }
        }

        /// <summary>Mở bảng: giữ kích thước người học đã chỉnh, chỉ ép lại cho vừa màn hình (đổi độ phân giải giữa chừng).</summary>
        public void Fit()
        {
            UiTween.Kill(this);
            GetBounds(out var min, out var max);
            ApplyBounds(min, max, clampOnly: true);
            MaximizedChanged?.Invoke(IsMaximized);
        }

        private void AnimateTo(Vector2 pos, Vector2 size)
        {
            var fromPos = Rt.anchoredPosition;
            var fromSize = Rt.sizeDelta;
            UiTween.Value(this, "frame", 0.32f, UiTween.Ease.OutQuint, t =>
            {
                Rt.anchoredPosition = Vector2.LerpUnclamped(fromPos, pos, t);
                Rt.sizeDelta = Vector2.LerpUnclamped(fromSize, size, t);
            });
        }

        // điểm neo của bảng trong toạ độ local của cha (bảng neo 1 điểm)
        private Vector2 AnchorRef => Parent.rect.min + Vector2.Scale(Parent.rect.size, Rt.anchorMin);

        private Vector2 CenterOfParent() => Parent.rect.center - AnchorRef;

        /// <summary>Hình chữ nhật của bảng trong toạ độ của cha (bỏ qua scale lúc tween mở bảng).</summary>
        public void GetBounds(out Vector2 min, out Vector2 max)
        {
            var center = AnchorRef + Rt.anchoredPosition + Vector2.Scale(new Vector2(0.5f, 0.5f) - Rt.pivot, Rt.sizeDelta);
            min = center - Rt.sizeDelta / 2f;
            max = center + Rt.sizeDelta / 2f;
        }

        /// <summary>Đặt bảng theo hình chữ nhật (toạ độ cha), ép trong vùng cha và không nhỏ hơn MinSize.</summary>
        public void ApplyBounds(Vector2 min, Vector2 max, bool clampOnly = false)
        {
            UiTween.Kill(this);
            var pr = Parent.rect;
            var size = max - min;
            if (clampOnly)
            {
                // giữ kích thước, dời vào trong; lớn hơn màn hình thì co lại
                size = Vector2.Min(Vector2.Max(size, Vector2.Min(_minSize, pr.size)), pr.size);
                var c = (min + max) / 2f;
                c.x = Mathf.Clamp(c.x, pr.xMin + size.x / 2f, pr.xMax - size.x / 2f);
                c.y = Mathf.Clamp(c.y, pr.yMin + size.y / 2f, pr.yMax - size.y / 2f);
                min = c - size / 2f;
                max = c + size / 2f;
            }
            min = Vector2.Max(min, pr.min);
            max = Vector2.Min(max, pr.max);
            Rt.pivot = new Vector2(0.5f, 0.5f);
            Rt.sizeDelta = max - min;
            Rt.anchoredPosition = (min + max) / 2f - AnchorRef;
        }

        public Vector2 ParentMin => Parent.rect.min;
        public Vector2 ParentMax => Parent.rect.max;

        public void NotifyUserResized() => MaximizedChanged?.Invoke(IsMaximized);

        private void OnRectTransformDimensionsChange() => SizeChanged?.Invoke();
    }
}
