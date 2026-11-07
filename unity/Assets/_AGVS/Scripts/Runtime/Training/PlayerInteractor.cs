using UnityEngine;
using UnityEngine.InputSystem;

namespace AGVS.Training
{
    /// <summary>Bắn tia từ tâm màn hình, báo vật đang nhắm cho tâm ngắm, bấm E / chuột trái để tương tác.</summary>
    public sealed class PlayerInteractor : MonoBehaviour
    {
        [Tooltip("Camera của người chơi")]
        [SerializeField] private Camera _camera;
        [Tooltip("Khoảng cách tương tác tối đa (m). Xe F4D cao ~8 m nên để rộng.")]
        [SerializeField] private float _maxDistance = 8f;

        public Interactable Current { get; private set; }

        public void Setup(Camera cam) => _camera = cam;

        private void Update()
        {
            var ui = TrainingUI.Instance;
            if (ui == null || _camera == null) return;
            if (ui.IsBlockingInput || ui.PanelChangedThisFrame)
            {
                SetCurrent(null);
                return;
            }

            Interactable found = null;
            var ray = _camera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            if (Physics.Raycast(ray, out var hit, _maxDistance, ~0, QueryTriggerInteraction.Collide))
            {
                var candidate = hit.collider.GetComponentInParent<Interactable>();
                var seated = FirstPersonController.Instance != null && FirstPersonController.Instance.Seated;
                if (candidate != null && candidate.isActiveAndEnabled && (seated ? candidate.AvailableFromCabin : candidate.AvailableOutside))
                    found = candidate;
            }
            SetCurrent(found);

            if (Current == null) return;
            var pressed = (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
                          || (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame);
            if (pressed) Current.Interact();
        }

        private void SetCurrent(Interactable value)
        {
            Current = value;
            TrainingUI.Instance.SetHover(value);
        }
    }
}
