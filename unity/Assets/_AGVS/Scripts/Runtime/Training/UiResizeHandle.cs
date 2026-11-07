using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace AGVS.Training
{
    /// <summary>
    /// Tay kéo của <see cref="UiResizable"/>: cạnh / góc (hướng −1, 0, +1 theo X, Y) hoặc thanh tiêu đề (hướng 0, 0 = dời
    /// bảng; bấm đúp = phóng to / thu về). Rê chuột vào thì vạch sáng màu nhấn hiện lên để biết chỗ kéo được.
    /// </summary>
    public sealed class UiResizeHandle : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerEnterHandler,
        IPointerExitHandler, IPointerClickHandler
    {
        [SerializeField] private UiResizable _target;
        [SerializeField] private Vector2Int _direction;
        [SerializeField] private Graphic _glow;

        private Vector2 _pressLocal, _startMin, _startMax;
        private bool _dragging, _inside;

        public void Setup(UiResizable target, Vector2Int direction, Graphic glow)
        {
            _target = target;
            _direction = direction;
            _glow = glow;
        }

        private bool IsMove => _direction == Vector2Int.zero;

        private bool ToParent(PointerEventData e, out Vector2 local) =>
            RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)_target.transform.parent, e.position, e.pressEventCamera, out local);

        public void OnBeginDrag(PointerEventData e)
        {
            if (_target == null || e.button != PointerEventData.InputButton.Left || !ToParent(e, out _pressLocal)) return;
            _target.GetBounds(out _startMin, out _startMax);
            _dragging = true;
            RefreshGlow();
        }

        public void OnDrag(PointerEventData e)
        {
            if (!_dragging || !ToParent(e, out var p)) return;
            var d = p - _pressLocal;
            var min = _startMin;
            var max = _startMax;
            if (IsMove)
            {
                // dời cả bảng, không ra ngoài màn hình
                var size = max - min;
                d.x = Mathf.Clamp(d.x, _target.ParentMin.x - min.x, _target.ParentMax.x - max.x);
                d.y = Mathf.Clamp(d.y, _target.ParentMin.y - min.y, _target.ParentMax.y - max.y);
                min += d;
                max = min + size;
            }
            else
            {
                var minSize = _target.MinSize;
                if (_direction.x < 0) min.x = Mathf.Clamp(min.x + d.x, _target.ParentMin.x, max.x - minSize.x);
                if (_direction.x > 0) max.x = Mathf.Clamp(max.x + d.x, min.x + minSize.x, _target.ParentMax.x);
                if (_direction.y < 0) min.y = Mathf.Clamp(min.y + d.y, _target.ParentMin.y, max.y - minSize.y);
                if (_direction.y > 0) max.y = Mathf.Clamp(max.y + d.y, min.y + minSize.y, _target.ParentMax.y);
            }
            _target.ApplyBounds(min, max);
        }

        public void OnEndDrag(PointerEventData e)
        {
            if (!_dragging) return;
            _dragging = false;
            RefreshGlow();
            _target.NotifyUserResized();
        }

        public void OnPointerClick(PointerEventData e)
        {
            if (IsMove && _target != null && e.button == PointerEventData.InputButton.Left && e.clickCount == 2 && !e.dragging)
                _target.ToggleMaximize();
        }

        public void OnPointerEnter(PointerEventData e)
        {
            _inside = true;
            RefreshGlow();
        }

        public void OnPointerExit(PointerEventData e)
        {
            _inside = false;
            RefreshGlow();
        }

        private void RefreshGlow()
        {
            if (_glow == null) return;
            var c = UiFactory.Accent;
            c.a = _dragging ? 0.95f : _inside ? 0.7f : 0f;
            UiTween.Color(_glow, c, 0.15f);
        }

        private void OnDisable()
        {
            _dragging = _inside = false;
            if (_glow != null) _glow.color = new Color(UiFactory.Accent.r, UiFactory.Accent.g, UiFactory.Accent.b, 0f);
        }
    }
}
