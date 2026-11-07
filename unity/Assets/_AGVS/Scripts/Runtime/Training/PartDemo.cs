using System;
using System.Collections.Generic;
using PrimeTween;
using UnityEngine;

namespace AGVS.Training
{
    /// <summary>Kiểu chuyển động của một <see cref="MotionAction"/>.</summary>
    public enum MotionKind
    {
        /// <summary>Xoay quanh trục local (độ, từ góc → góc so với tư thế gốc).</summary>
        Rotate = 0,
        /// <summary>Dời theo trục local (mét, từ → tới so với vị trí gốc).</summary>
        Translate = 1,
        /// <summary>Quay liên tục quanh trục local (To = độ/giây).</summary>
        Spin = 2,
        /// <summary>Bật / tắt / nháy phát sáng (_EmissionColor) trên renderer của object.</summary>
        Emission = 3,
        /// <summary>Đổi mesh (vd. lốp xẹp) — trả lại mesh gốc khi demo kết thúc.</summary>
        SwapMesh = 4,
        /// <summary>Hiệu ứng (prefab) đặt tại object trong thời gian của hành động.</summary>
        Vfx = 5,
        /// <summary>Số hiện trên màn hình (vd. vòng tua trên LCD): chữ 3D đặt trên mặt object, chạy từ From → To.</summary>
        Readout = 6,
        /// <summary>Rung nhẹ quanh vị trí gốc (To = biên độ m, From = tần số Hz) — vd. thân xe khi đề máy.</summary>
        Shake = 7,
        /// <summary>Đổi trang màn hình: gán texture vào _BaseMap của renderer (màn EDM, SPICER…) — trả lại khi demo kết thúc.</summary>
        ScreenPage = 8,
    }

    /// <summary>Bộ phận chạy chính sáng màu chính; bộ phận chạy theo sáng màu phụ.</summary>
    public enum MotionRole { Primary = 0, Secondary = 1 }

    /// <summary>
    /// On / Off / Blink: phát sáng (đèn báo). Dark: màn hình tắt (tối hẳn, không thấy chữ in trên màn). Strobe: chớp như đèn
    /// nhận biết (<see cref="BeaconFlash"/>, 1 chu kỳ / giây ở blinkHz = 1).
    /// </summary>
    public enum EmissionMode { On = 0, Off = 1, Blink = 2, Dark = 3, Strobe = 4 }

    /// <summary>
    /// Một chuyển động của một object trong mô hình xe (tìm theo tên lúc builder gắn demo vào cảnh). Mọi góc/khoảng tính
    /// so với tư thế gốc của object, nên bước sau ("trả lái về giữa": −360° → 0°) không phụ thuộc bước trước kết thúc ở đâu.
    /// Trục và tâm xoay viết theo hệ toạ độ local của object ở tư thế gốc.
    /// </summary>
    [Serializable]
    public sealed class MotionAction
    {
        [SerializeField] private MotionKind _kind;
        [Tooltip("Tên object trong mô hình xe (builder tìm và gán vào Target)")]
        [SerializeField] private string _target;
        [SerializeField] private Transform _targetRef;
        [SerializeField] private MotionRole _role;
        [Tooltip("Trục local (Rotate/Translate/Spin)")]
        [SerializeField] private Vector3 _axis = Vector3.up;
        [Tooltip("Tâm xoay (local của object, mặc định = pivot)")]
        [SerializeField] private Vector3 _pivot;
        [Tooltip("Rotate: độ; Translate: m; Spin: góc bắt đầu")]
        [SerializeField] private float _from;
        [Tooltip("Rotate: độ; Translate: m; Spin: độ/giây; Emission nháy: lần/giây")]
        [SerializeField] private float _to;
        [SerializeField] private float _delay;
        [SerializeField] private float _duration = 1f;
        [SerializeField] private Ease _ease = Ease.InOutSine;
        [SerializeField] private EmissionMode _emission;
        [ColorUsage(false, true)] [SerializeField] private Color _color = Color.white;
        [SerializeField] private Mesh _mesh;
        [SerializeField] private GameObject _vfx;
        [Tooltip("ScreenPage: texture của trang màn hình")]
        [SerializeField] private Texture _texture;
        [Tooltip("Vẽ mũi tên chỉ hướng chuyển động")]
        [SerializeField] private bool _arrow = true;
        [Tooltip("Ghi chú cho người sửa nội dung, vd. \"giá trị minh hoạ\"")]
        [SerializeField] private string _note;
        [Tooltip("Emission: phát sáng theo màu gốc (Base Color) của material — đèn báo nhiều màu")]
        [SerializeField] private bool _useBaseColor;
        [Tooltip("Readout: chuỗi định dạng, {0} = giá trị (vd. \"{0:0} rpm\")")]
        [SerializeField] private string _format = "{0:0}";
        [Tooltip("Readout: hướng lên của chữ (local object)")]
        [SerializeField] private Vector3 _up = Vector3.up;
        [Tooltip("Readout: chiều cao chữ (m)")]
        [SerializeField] private float _size = 0.006f;
        [Tooltip("Chỉ đặt trạng thái (vd. tắt hết đèn lúc bắt đầu): không tô sáng, không mũi tên")]
        [SerializeField] private bool _silent;
        [Tooltip("Rotate: tư thế nền (euler local) áp SAU phép xoay của hành động — để ngả cần số theo 2 trục liên tiếp")]
        [SerializeField] private Vector3 _basePose;
        [Tooltip("true: tư thế nền nhân bên TRÁI phép xoay (nền · xoay); false: bên phải (xoay · nền)")]
        [SerializeField] private bool _baseOnLeft;

        public MotionKind Kind => _kind;
        public string TargetName => _target;
        public Transform Target => _targetRef;
        public MotionRole Role => _role;
        public Vector3 Axis => _axis.sqrMagnitude > 1e-8f ? _axis.normalized : Vector3.up;
        public Vector3 Pivot => _pivot;
        public float From => _from;
        public float To => _to;
        public float Delay => _delay;
        public float Duration => Mathf.Max(0f, _duration);
        public Ease Ease => _ease;
        public EmissionMode Emission => _emission;
        public Color Color => _color;
        public Mesh Mesh => _mesh;
        public GameObject Vfx => _vfx;
        public Texture Texture => _texture;
        public bool Arrow => _arrow && !_silent && _kind is MotionKind.Rotate or MotionKind.Translate or MotionKind.Spin;
        public string Note => _note;
        public bool UseBaseColor => _useBaseColor;
        public string Format => string.IsNullOrEmpty(_format) ? "{0:0}" : _format;
        public Vector3 Up => _up.sqrMagnitude > 1e-8f ? _up.normalized : Vector3.up;
        public float Size => _size > 0f ? _size : 0.006f;
        /// <summary>Có tô sáng object khi chạy không (rung cả thân xe, chữ trên màn hình thì không).</summary>
        public bool Highlights => !_silent && _kind is not (MotionKind.Shake or MotionKind.Readout or MotionKind.Vfx or MotionKind.ScreenPage);
        public bool IsSilent => _silent;
        public Vector3 BasePose => _basePose;
        public bool BaseOnLeft => _baseOnLeft;
        /// <summary>Thời điểm kết thúc tính từ đầu bước (giây).</summary>
        public float EndTime => _delay + Duration;

        /// <summary>Builder gán object tìm được theo tên.</summary>
        public void Bind(Transform target) => _targetRef = target;

        public static MotionAction Rotate(string target, Vector3 axis, float fromDeg, float toDeg, float duration, float delay = 0f,
            MotionRole role = MotionRole.Primary, string note = null) => new()
        {
            _kind = MotionKind.Rotate, _target = target, _axis = axis, _from = fromDeg, _to = toDeg, _duration = duration, _delay = delay, _role = role, _note = note,
        };

        public static MotionAction Translate(string target, Vector3 axis, float fromMeters, float toMeters, float duration, float delay = 0f,
            MotionRole role = MotionRole.Primary, string note = null) => new()
        {
            _kind = MotionKind.Translate, _target = target, _axis = axis, _from = fromMeters, _to = toMeters, _duration = duration, _delay = delay, _role = role, _note = note,
        };

        public static MotionAction Spin(string target, Vector3 axis, float degreesPerSecond, float duration, float delay = 0f,
            MotionRole role = MotionRole.Primary, string note = null) => new()
        {
            _kind = MotionKind.Spin, _target = target, _axis = axis, _to = degreesPerSecond, _duration = duration, _delay = delay, _role = role, _ease = Ease.Linear, _note = note,
        };

        public static MotionAction Light(string target, EmissionMode mode, Color color, float duration, float blinkHz = 1.5f, float delay = 0f,
            MotionRole role = MotionRole.Primary) => new()
        {
            _kind = MotionKind.Emission, _target = target, _emission = mode, _color = color, _to = blinkHz, _duration = duration, _delay = delay, _role = role, _arrow = false,
        };

        /// <summary>Đèn báo theo màu gốc của material (đỏ/cam/xanh) — bật, tắt hoặc nháy.</summary>
        public static MotionAction Lamp(string target, EmissionMode mode, float duration = 0.05f, float delay = 0f, float blinkHz = 1.5f,
            MotionRole role = MotionRole.Secondary, float intensity = 1.6f) => new()
        {
            _kind = MotionKind.Emission, _target = target, _emission = mode, _useBaseColor = true, _color = Color.white * intensity,
            _to = blinkHz, _duration = duration, _delay = delay, _role = role, _arrow = false,
        };

        /// <summary>
        /// Số trên màn hình: chữ 3D đặt tại localOffset trên object, mặt chữ nhìn về phía normal (local), chạy From → To.
        /// Chữ giữ nguyên sau khi chạy xong tới hết demo.
        /// </summary>
        public static MotionAction Display(string target, Vector3 localOffset, Vector3 normal, Vector3 up, string format, float from, float to,
            float duration, float delay = 0f, float size = 0.006f, string note = null) => new()
        {
            _kind = MotionKind.Readout, _target = target, _pivot = localOffset, _axis = normal, _up = up, _format = format, _from = from, _to = to,
            _duration = duration, _delay = delay, _size = size, _role = MotionRole.Secondary, _arrow = false, _note = note, _ease = Ease.OutCubic,
        };

        public static MotionAction ShakeFor(string target, float amplitudeMeters, float frequencyHz, float duration, float delay = 0f, string note = null) => new()
        {
            _kind = MotionKind.Shake, _target = target, _to = amplitudeMeters, _from = frequencyHz, _duration = duration, _delay = delay,
            _role = MotionRole.Secondary, _arrow = false, _note = note,
        };

        public static MotionAction SwapTo(string target, Mesh mesh, float delay = 0f, MotionRole role = MotionRole.Primary) => new()
        {
            _kind = MotionKind.SwapMesh, _target = target, _mesh = mesh, _duration = 0f, _delay = delay, _role = role, _arrow = false,
        };

        public static MotionAction Effect(string target, GameObject vfxPrefab, float duration, float delay = 0f) => new()
        {
            _kind = MotionKind.Vfx, _target = target, _vfx = vfxPrefab, _duration = duration, _delay = delay, _role = MotionRole.Secondary, _arrow = false,
        };

        /// <summary>
        /// Đổi trang màn hình (texture vào _BaseMap — màn hình dùng URP Unlit, UV 0..1). Muốn màn tối hẳn thì dùng Lamp(Dark);
        /// bật lại bằng Lamp(On).
        /// </summary>
        public static MotionAction ScreenPage(string target, Texture page, float delay = 0f, string note = null) => new()
        {
            _kind = MotionKind.ScreenPage, _target = target, _texture = page, _duration = 0f, _delay = delay, _role = MotionRole.Secondary, _arrow = false, _note = note,
        };

        /// <summary>Dùng tâm xoay khác pivot của object (local).</summary>
        public MotionAction AroundPivot(Vector3 localPivot)
        {
            _pivot = localPivot;
            return this;
        }

        /// <summary>Xoay trên nền một tư thế euler local đã đạt trước đó (vd. cần số đã kéo xuống rồi mới gạt sang bên).</summary>
        public MotionAction WithBase(Vector3 eulerDegrees, bool baseOnLeft = false)
        {
            _basePose = eulerDegrees;
            _baseOnLeft = baseOnLeft;
            return this;
        }

        public MotionAction WithEase(Ease ease)
        {
            _ease = ease;
            return this;
        }

        public MotionAction NoArrow()
        {
            _arrow = false;
            return this;
        }

        /// <summary>Chỉ đặt trạng thái: không tô sáng, không mũi tên (bộ phận cần chú ý thì khai báo Highlight của bước).</summary>
        public MotionAction Silent()
        {
            _silent = true;
            return this;
        }
    }

    /// <summary>Nhãn 3D ngắn gắn vào object trong một bước (vd. "Phanh: GÀI").</summary>
    [Serializable]
    public sealed class DemoLabel
    {
        [SerializeField] private string _target;
        [SerializeField] private Transform _targetRef;
        [Tooltip("Dời nhãn khỏi object (m, theo trục của gốc xe)")]
        [SerializeField] private Vector3 _offset;
        [SerializeField] private string _text;
        [SerializeField] private MotionRole _role;
        [Tooltip("Hiện sau bao lâu tính từ đầu bước (giây)")]
        [SerializeField] private float _delay;
        [Tooltip("Hiện trong bao lâu (giây); 0 = tới hết bước")]
        [SerializeField] private float _duration;

        public DemoLabel() { }

        public DemoLabel(string target, Vector3 offset, string text, MotionRole role, float delay = 0f, float duration = 0f)
        {
            _target = target;
            _offset = offset;
            _text = text;
            _role = role;
            _delay = delay;
            _duration = duration;
        }

        public string TargetName => _target;
        public Transform Target => _targetRef;
        public Vector3 Offset => _offset;
        public string Text => _text;
        public MotionRole Role => _role;
        public float Delay => Mathf.Max(0f, _delay);
        public float Duration => Mathf.Max(0f, _duration);
        public void Bind(Transform target) => _targetRef = target;
    }

    /// <summary>Object chỉ tô sáng (không cử động) trong một bước, vd. cần số và phanh tay khi nhắc điều kiện khởi động.</summary>
    [Serializable]
    public sealed class DemoHighlight
    {
        [SerializeField] private string _target;
        [SerializeField] private Transform _targetRef;
        [SerializeField] private MotionRole _role;

        public DemoHighlight() { }

        public DemoHighlight(string target, MotionRole role)
        {
            _target = target;
            _role = role;
        }

        public string TargetName => _target;
        public Transform Target => _targetRef;
        public MotionRole Role => _role;
        public void Bind(Transform target) => _targetRef = target;
    }

    /// <summary>
    /// Một bước của demo: chú thích (tiếng Việt, có nguồn giáo trình) + các chuyển động chạy song song (mỗi cái có độ
    /// trễ riêng) + nhãn 3D + góc camera. Bước kéo dài tới khi chuyển động cuối xong, cộng thời gian dừng để đọc.
    /// </summary>
    [Serializable]
    public sealed class DemoStep
    {
        [TextArea(1, 4)] [SerializeField] private string _caption;
        [Tooltip("Nguồn, vd. M-095 §2.3.2.4, tr. 2-5")]
        [SerializeField] private string _source;
        [Tooltip("Lưu ý hiện nổi bật dưới chú thích (tuỳ chọn)")]
        [TextArea(1, 3)] [SerializeField] private string _note;
        [SerializeField] private List<MotionAction> _actions = new();
        [SerializeField] private List<DemoLabel> _labels = new();
        [SerializeField] private List<DemoHighlight> _highlights = new();
        [Tooltip("Đếm ngược trên lưu ý (giây); 0 = không. Lưu ý chứa {0} = số giây còn lại")]
        [SerializeField] private float _countdown;
        [Tooltip("Dừng thêm sau chuyển động cuối để người học đọc (giây)")]
        [SerializeField] private float _hold = 0.8f;
        [Tooltip("Bước kéo dài ít nhất (giây) — bước chỉ có chú thích / camera")]
        [SerializeField] private float _minDuration = 1.5f;
        [SerializeField] private bool _hasCamera;
        [Tooltip("Vị trí camera 360° (local gốc xe)")]
        [SerializeField] private Vector3 _cameraPosition;
        [Tooltip("Điểm camera nhìn vào (local gốc xe)")]
        [SerializeField] private Vector3 _cameraTarget;
        [SerializeField] private bool _hasInset;
        [Tooltip("Camera phụ (khung nhỏ góc màn hình) — vị trí (local gốc xe), vd. xem đèn đầu và đuôi xe cùng lúc")]
        [SerializeField] private Vector3 _insetPosition;
        [SerializeField] private Vector3 _insetTarget;
        [SerializeField] private string _insetTitle;

        public DemoStep() { }

        public DemoStep(string caption, string source)
        {
            _caption = caption;
            _source = source;
        }

        public string Caption => _caption;
        public string Source => _source;
        public string Note => _note;
        public IReadOnlyList<MotionAction> Actions => _actions;
        public IReadOnlyList<DemoLabel> Labels => _labels;
        public IReadOnlyList<DemoHighlight> Highlights => _highlights;
        public float Countdown => Mathf.Max(0f, _countdown);
        public float Hold => Mathf.Max(0f, _hold);
        public float MinDuration => Mathf.Max(0f, _minDuration);
        public bool HasCamera => _hasCamera;
        public Vector3 CameraPosition => _cameraPosition;
        public Vector3 CameraTarget => _cameraTarget;
        public bool HasInset => _hasInset;
        public Vector3 InsetPosition => _insetPosition;
        public Vector3 InsetTarget => _insetTarget;
        public string InsetTitle => _insetTitle;

        public DemoStep Add(params MotionAction[] actions)
        {
            _actions.AddRange(actions);
            return this;
        }

        public DemoStep Label(string target, Vector3 offset, string text, MotionRole role = MotionRole.Primary, float delay = 0f, float duration = 0f)
        {
            _labels.Add(new DemoLabel(target, offset, text, role, delay, duration));
            return this;
        }

        /// <summary>Tô sáng object trong cả bước mà không cử động nó.</summary>
        public DemoStep Highlight(MotionRole role, params string[] targets)
        {
            foreach (var t in targets) _highlights.Add(new DemoHighlight(t, role));
            return this;
        }

        /// <summary>Đếm ngược trên lưu ý của bước (lưu ý chứa {0} = số giây còn lại); bước kéo dài ít nhất bằng thời gian đếm.</summary>
        public DemoStep CountDown(float seconds, string note)
        {
            _countdown = seconds;
            _note = note;
            _minDuration = Mathf.Max(_minDuration, seconds + 0.4f);
            return this;
        }

        /// <summary>Camera 360° bay tới vị trí (local gốc xe) nhìn về điểm đích ở đầu bước.</summary>
        public DemoStep Camera(Vector3 localPosition, Vector3 localTarget)
        {
            _hasCamera = true;
            _cameraPosition = localPosition;
            _cameraTarget = localTarget;
            return this;
        }

        /// <summary>Camera phụ: khung hình nhỏ ở góc màn hình nhìn từ vị trí (local gốc xe) về điểm đích — xem hai nơi cùng lúc.</summary>
        public DemoStep Inset(Vector3 localPosition, Vector3 localTarget, string title)
        {
            _hasInset = true;
            _insetPosition = localPosition;
            _insetTarget = localTarget;
            _insetTitle = title;
            return this;
        }

        public DemoStep WithNote(string note)
        {
            _note = note;
            return this;
        }

        public DemoStep HoldFor(float seconds)
        {
            _hold = seconds;
            return this;
        }

        public DemoStep AtLeast(float seconds)
        {
            _minDuration = seconds;
            return this;
        }
    }

    /// <summary>
    /// "Xem hoạt động" của một bộ phận (UC Learn Vehicle Structure, L2-7): bộ phận tự chạy minh hoạ trên chính mô hình 3D
    /// theo các bước có chú thích rồi tự trả về như cũ. Chỉ xem — không chấm điểm, không tạo phiên tập.
    /// Khai báo trong danh mục bộ phận của xe (Editor, vd. F4DExploreCatalog); builder gắn vào <see cref="VehiclePart"/>.
    /// Các <see cref="MotionAction"/> dùng lại được cho bước người học tự bấm ở chế độ học quy trình (LEARN).
    /// </summary>
    [Serializable]
    public sealed class PartDemo
    {
        [Tooltip("Tên demo trên nút và bảng chú thích, vd. \"Đánh lái\"")]
        [SerializeField] private string _title;
        [Tooltip("Nguồn chung, vd. M-095 mục 2.3.2.4 (tr. 2-5)")]
        [SerializeField] private string _source;
        [Tooltip("Ghi chú số liệu, vd. góc/vòng là giá trị minh hoạ")]
        [TextArea(1, 3)] [SerializeField] private string _note;
        [SerializeField] private List<DemoStep> _steps = new();

        // Unity tạo object rỗng khi đọc cảnh cần hàm dựng không tham số
        public PartDemo() { }

        public PartDemo(string title, string source, params DemoStep[] steps)
        {
            _title = title;
            _source = source;
            _steps.AddRange(steps);
        }

        public string Title => _title;
        public string Source => _source;
        public string Note => _note;
        public IReadOnlyList<DemoStep> Steps => _steps;
        public bool IsEmpty => _steps.Count == 0;
        public float TotalDuration => MotionMath.TotalDuration(this);

        public PartDemo WithNote(string note)
        {
            _note = note;
            return this;
        }

        /// <summary>Mọi chuyển động + nhãn của mọi bước (builder gán object theo tên).</summary>
        public IEnumerable<MotionAction> AllActions()
        {
            foreach (var s in _steps)
            foreach (var a in s.Actions)
                yield return a;
        }

        public IEnumerable<DemoLabel> AllLabels()
        {
            foreach (var s in _steps)
            foreach (var l in s.Labels)
                yield return l;
        }

        public IEnumerable<DemoHighlight> AllHighlights()
        {
            foreach (var s in _steps)
            foreach (var h in s.Highlights)
                yield return h;
        }
    }

    /// <summary>Phép tính thuần của demo (test EditMode được): tư thế theo góc/khoảng, thời lượng bước, nháy đèn.</summary>
    public static class MotionMath
    {
        /// <summary>Hướng local sau khi xoay deg độ quanh trục (local của tư thế gốc).</summary>
        public static Quaternion Rotation(Quaternion restLocalRotation, Vector3 axis, float degrees)
            => restLocalRotation * Quaternion.AngleAxis(degrees, axis.normalized);

        /// <summary>
        /// Vị trí local khi xoay quanh tâm khác pivot: điểm tâm (local object) đứng yên, pivot của object quay quanh nó.
        /// Tâm = 0 thì vị trí không đổi.
        /// </summary>
        public static Vector3 RotatedPosition(Vector3 restLocalPosition, Quaternion restLocalRotation, Vector3 axis, Vector3 pivot, float degrees)
            => restLocalPosition + restLocalRotation * (pivot - Quaternion.AngleAxis(degrees, axis.normalized) * pivot);

        public static Vector3 TranslatedPosition(Vector3 restLocalPosition, Quaternion restLocalRotation, Vector3 axis, float meters)
            => restLocalPosition + restLocalRotation * (axis.normalized * meters);

        /// <summary>Nháy: nửa đầu mỗi chu kỳ sáng.</summary>
        public static bool BlinkOn(float cycles) => cycles - Mathf.Floor(cycles) < 0.5f;

        public static float StepDuration(DemoStep step)
        {
            var end = 0f;
            foreach (var a in step.Actions) end = Mathf.Max(end, a.EndTime);
            return Mathf.Max(end + step.Hold, step.MinDuration);
        }

        public static float TotalDuration(PartDemo demo)
        {
            var t = 0f;
            foreach (var s in demo.Steps) t += StepDuration(s);
            return t;
        }

        /// <summary>
        /// Điểm trên cung tròn quanh trục (thế giới) để vẽ mũi tên xoay: bắt đầu từ hướng start (chiếu lên mặt phẳng vuông
        /// góc trục), quét từ fromDeg tới toDeg; điểm cuối là đầu mũi tên. Ghi vào points (xoá trước).
        /// </summary>
        public static void ArcPoints(Vector3 center, Vector3 axis, Vector3 start, float radius, float fromDeg, float toDeg, int segments, List<Vector3> points)
        {
            points.Clear();
            axis = axis.normalized;
            var u = Vector3.ProjectOnPlane(start, axis);
            if (u.sqrMagnitude < 1e-6f) u = Vector3.ProjectOnPlane(Mathf.Abs(axis.y) < 0.9f ? Vector3.up : Vector3.forward, axis);
            u.Normalize();
            segments = Mathf.Max(1, segments);
            for (var i = 0; i <= segments; i++)
            {
                var a = Mathf.Lerp(fromDeg, toDeg, i / (float)segments);
                points.Add(center + Quaternion.AngleAxis(a, axis) * u * radius);
            }
        }

        /// <summary>Độ mờ của mũi tên theo thời gian trong bước: hiện ngay trước khi chuyển động, tắt dần sau khi xong.</summary>
        public static float ArrowAlpha(MotionAction a, float stepElapsed)
        {
            var start = a.Delay - 0.15f;
            var end = a.EndTime + 0.45f;
            if (stepElapsed < start || stepElapsed > end) return 0f;
            return Mathf.Min(Mathf.InverseLerp(start, a.Delay + 0.1f, stepElapsed), Mathf.InverseLerp(end, a.EndTime, stepElapsed));
        }

        /// <summary>Độ mờ của nhãn: hiện dần trong 0,3 s từ Delay, tắt dần 0,25 s trước khi hết (Duration hoặc hết bước).</summary>
        public static float LabelAlpha(DemoLabel l, float stepElapsed, float stepDuration)
        {
            var start = l.Delay;
            var end = l.Duration > 0f ? Mathf.Min(start + l.Duration, stepDuration) : stepDuration;
            if (stepElapsed < start || stepElapsed > end) return 0f;
            return Mathf.Min(Mathf.Clamp01((stepElapsed - start) / 0.3f), Mathf.Clamp01((end - stepElapsed) / 0.25f));
        }

        /// <summary>Số giây còn lại (làm tròn lên) của đếm ngược trong bước.</summary>
        public static int CountdownLeft(DemoStep step, float stepElapsed) => Mathf.Max(0, Mathf.CeilToInt(step.Countdown - stepElapsed));

        /// <summary>Bước đang chạy tại thời điểm t (giây từ đầu demo); -1 khi đã hết.</summary>
        public static int StepAt(PartDemo demo, float t, out float stepElapsed)
        {
            var start = 0f;
            for (var i = 0; i < demo.Steps.Count; i++)
            {
                var d = StepDuration(demo.Steps[i]);
                if (t < start + d)
                {
                    stepElapsed = Mathf.Max(0f, t - start);
                    return i;
                }
                start += d;
            }
            stepElapsed = 0f;
            return -1;
        }
    }
}
