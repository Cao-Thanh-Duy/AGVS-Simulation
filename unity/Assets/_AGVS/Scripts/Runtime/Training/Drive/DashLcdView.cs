using AGVS.Vehicles;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AGVS.Training
{
    /// <summary>
    /// Màn LCD trên bảng đồng hồ 3D: canvas thế giới đè lên Dash_LCD_Screen, hiện cùng số liệu với LCD trên HUD. Tắt
    /// nguồn thì ẩn, màn tối do <see cref="F4DCabinView"/> xử lý.
    /// </summary>
    public sealed class DashLcdView : MonoBehaviour
    {
        // Mặt màn dài rộng 56 × 53 mm, canvas 560 × 530 đơn vị
        private static readonly Vector2 Size = new(560f, 530f);
        private const float UnitsToMetres = 0.0001f;
        private static readonly Vector2 Center = new(0.5f, 0.5f);
        private static readonly Color Screen = new(0.04f, 0.09f, 0.13f, 1f);

        [SerializeField] private TractorController _vehicle;
        [SerializeField] private Canvas _canvas;
        [SerializeField] private TextMeshProUGUI _speed, _rpm, _volts, _hours, _odometer;

        public void Build(TractorController vehicle, TMP_FontAsset bold, Vector3 centerLocal, Vector3 faceLocal)
        {
            _vehicle = vehicle;
            transform.SetLocalPositionAndRotation(centerLocal + faceLocal * 0.0015f, Quaternion.LookRotation(-faceLocal, Vector3.up));
            transform.localScale = Vector3.one * UnitsToMetres;
            _canvas = gameObject.AddComponent<Canvas>();
            _canvas.renderMode = RenderMode.WorldSpace;
            ((RectTransform)transform).sizeDelta = Size;
            var back = UiFactory.Image(transform, "Back", null, Screen, false).rectTransform;
            back.Stretch();
            _volts = Label("Volts", bold, 52, new Vector2(-135f, 200f), new Vector2(260f, 70f));
            _hours = Label("Hours", bold, 52, new Vector2(135f, 200f), new Vector2(260f, 70f));
            _speed = Label("Speed", bold, 150, new Vector2(-135f, 30f), new Vector2(270f, 170f));
            _rpm = Label("Rpm", bold, 110, new Vector2(135f, 30f), new Vector2(270f, 170f));
            Label("SpeedUnit", bold, 42, new Vector2(-135f, -85f), new Vector2(270f, 50f)).text = "km/h";
            Label("RpmUnit", bold, 42, new Vector2(135f, -85f), new Vector2(270f, 50f)).text = "rpm";
            _odometer = Label("Odometer", bold, 56, new Vector2(0f, -195f), new Vector2(520f, 70f));
        }

        private TextMeshProUGUI Label(string name, TMP_FontAsset font, int size, Vector2 pos, Vector2 box)
        {
            var t = UiFactory.Label(transform, name, "", size, Color.white, font, TextAnchor.MiddleCenter, false);
            t.rectTransform.Place(Center, Center, pos, box);
            return t;
        }

        private void LateUpdate()
        {
            var cabin = _vehicle.Cabin;
            var model = _vehicle.Model;
            _canvas.enabled = cabin.Powered;
            if (!cabin.Powered) return;
            _speed.text = Mathf.RoundToInt(model.SpeedKmh).ToString();
            _rpm.text = Mathf.RoundToInt(model.Powertrain.Rpm).ToString();
            _volts.text = (cabin.Engine == EngineState.Running ? 27.6f : 24.2f).ToString("0.0") + "V";
            _hours.text = model.EngineHours.ToString("0.0") + "h";
            _odometer.text = model.OdometerKm.ToString("0.0") + "km";
        }
    }
}
