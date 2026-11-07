using UnityEngine;
using UnityEngine.EventSystems;

namespace AGVS.Training
{
    /// <summary>
    /// Tooltip chỉ dẫn bên phải nút (Design System v8, MenuItem <c>hint</c>): hiện khi rê chuột hoặc khi nút được chọn bằng
    /// bàn phím / tay cầm, ẩn khi rời đi. Gắn lên nút, trỏ tới CanvasGroup của tooltip (tham chiếu lưu được vào cảnh, không
    /// cần nối sự kiện lúc chạy). Mờ dần theo thời gian thực vì màn Tạm dừng đặt timeScale = 0.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class UiHoverTip : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
    {
        private const float FadeSeconds = 0.15f;

        [SerializeField] private CanvasGroup _tip;
        private bool _hover, _selected;

        public void Setup(CanvasGroup tip)
        {
            _tip = tip;
            _tip.alpha = 0f;
            _tip.blocksRaycasts = _tip.interactable = false;
        }

        public void OnPointerEnter(PointerEventData e) => _hover = true;
        public void OnPointerExit(PointerEventData e) => _hover = false;
        public void OnSelect(BaseEventData e) => _selected = true;
        public void OnDeselect(BaseEventData e) => _selected = false;

        private void OnDisable()
        {
            _hover = _selected = false;
            if (_tip != null) _tip.alpha = 0f;
        }

        private void Update()
        {
            if (_tip == null) return;
            var target = _hover || _selected ? 1f : 0f;
            _tip.alpha = Mathf.MoveTowards(_tip.alpha, target, Time.unscaledDeltaTime / FadeSeconds);
        }
    }
}
