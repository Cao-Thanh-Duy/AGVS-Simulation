using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace AGVS.Training
{
    /// <summary>
    /// Hiệu ứng rê chuột cho nút / ô trong UI dựng bằng code: đổi màu nền mượt, nhấc nhẹ (phóng 1,03) và bấm nảy.
    /// Gọi <see cref="SetSelected"/> để giữ trạng thái "đang chọn" (viền / nền nhấn).
    /// </summary>
    public sealed class UiHoverFx : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler
    {
        [SerializeField] private Graphic _background;
        [SerializeField] private Color _normal;
        [SerializeField] private Color _hover;
        [SerializeField] private Color _selectedColor;
        [SerializeField] private float _hoverScale = 1.03f;

        [Tooltip("Phát âm khi chuột đi vào nút; có thể tắt riêng mà giữ hiệu ứng hình ảnh")]
        [SerializeField] private bool _playHoverSound = true;
        [Tooltip("Phát Click chung; tắt cho nút đã có âm Toggle/Slider hoặc cue chuyên biệt")]
        [SerializeField] private bool _playClickSound = true;
        public bool PlayHoverSound { get => _playHoverSound; set => _playHoverSound = value; }
        public bool PlayClickSound { get => _playClickSound; set => _playClickSound = value; }

        private bool _inside;
        private bool _selected;

        public event Action Clicked;
        public event Action<bool> HoverChanged;

        public void Setup(Graphic background, Color normal, Color hover, Color selected, float hoverScale = 1.03f)
        {
            _background = background;
            _normal = normal;
            _hover = hover;
            _selectedColor = selected;
            _hoverScale = hoverScale;
            if (_background != null) _background.color = normal;
        }

        public void SetSelected(bool value)
        {
            _selected = value;
            Refresh();
        }

        public void OnPointerEnter(PointerEventData e)
        {
            if (!_inside && _playHoverSound) AGVS.UI.UiAudio.Play(AGVS.UI.UiSound.Hover);
            _inside = true;
            Refresh();
            HoverChanged?.Invoke(true);
        }

        public void OnPointerExit(PointerEventData e)
        {
            _inside = false;
            Refresh();
            HoverChanged?.Invoke(false);
        }

        public void OnPointerDown(PointerEventData e) => UiTween.Scale(transform, Vector3.one * 0.97f, 0.08f, UiTween.Ease.OutCubic);
        public void OnPointerUp(PointerEventData e) => UiTween.Scale(transform, Vector3.one * (_inside ? _hoverScale : 1f), 0.25f);

        public void OnPointerClick(PointerEventData e)
        {
            if (e.button == PointerEventData.InputButton.Left)
            {
                if (_playClickSound) AGVS.UI.UiAudio.Play(AGVS.UI.UiSound.Click);
                Clicked?.Invoke();
            }
        }

        private void Refresh()
        {
            if (_background != null) UiTween.Color(_background, _selected ? _selectedColor : _inside ? _hover : _normal, 0.15f);
            UiTween.Scale(transform, Vector3.one * (_inside ? _hoverScale : 1f), 0.22f, UiTween.Ease.OutCubic);
        }

        private void OnDisable()
        {
            _inside = false;
            transform.localScale = Vector3.one;
            if (_background != null) _background.color = _selected ? _selectedColor : _normal;
        }
    }
}
