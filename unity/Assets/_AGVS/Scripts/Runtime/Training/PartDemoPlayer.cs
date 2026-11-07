using System;
using System.Collections.Generic;
using AGVS.Core;
using PrimeTween;
using TMPro;
using UnityEngine;

namespace AGVS.Training
{
    /// <summary>
    /// Chạy "Xem hoạt động" của một bộ phận trên chính mô hình 3D: dựng một PrimeTween Sequence từ các bước của
    /// <see cref="PartDemo"/> (chuyển động trong bước chạy song song, bước nối tiếp), tô màu bộ phận chính / phụ của từng
    /// bước, rồi tự trả mọi object về trạng thái gốc (vị trí mượt; đèn, màn hình, mesh ngay). Dừng giữa chừng cũng trả về
    /// như cũ. Chỉ xem: không chấm điểm, không tạo phiên tập.
    /// Chạy theo thời gian có tỉ lệ (Time.timeScale = 0 khi tạm dừng thì demo đứng lại), nhân thêm tốc độ demo
    /// (<see cref="SetSpeed"/>, ×0,5…×2) và dừng tạm riêng của demo (<see cref="SetPaused"/>).
    /// </summary>
    public sealed class PartDemoPlayer : MonoBehaviour
    {
        [SerializeField] private PartHighlighter _highlighter;
        [Tooltip("Thời gian trả bộ phận về tư thế gốc sau demo (giây)")]
        [SerializeField] private float _restoreSeconds = 0.7f;

        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int BaseMapId = Shader.PropertyToID("_BaseMap");
        private const string ReadoutName = "[DemoReadout]";

        private sealed class Rest
        {
            public Vector3 Position;
            public Quaternion Rotation;
            public Mesh Mesh;
            public MeshFilter Filter;
            // xoay + dời cùng lúc trên một object (vd. nút phanh tay ấn vào trong khi cần đang hạ): ghép hai phần thay vì
            // phần sau ghi đè phần trước. Dời tính theo trục local của object sau khi đã xoay.
            public Quaternion SpinDelta = Quaternion.identity;
            public Vector3 SpinOffset;
            public Vector3 Shift;
        }

        private readonly Dictionary<Transform, Rest> _rest = new();
        private readonly Dictionary<Renderer, MaterialPropertyBlock> _savedBlocks = new();
        private readonly List<GameObject> _spawned = new();
        private readonly HashSet<Renderer> _primary = new(), _secondary = new();
        private readonly List<Renderer> _allRenderers = new();
        private Sequence _sequence;
        private Tween _restoreTween;
        // đồng hồ riêng của demo (giây, đã nhân tốc độ, đứng yên khi tạm dừng) — chú thích, nhãn, tiến độ đọc theo đồng hồ này
        private float _clock;
        private float _stepStart;
        private bool _restoring;
        private bool _roomDarkened;
        private string _highlightKey;

        public bool IsPlaying { get; private set; }
        /// <summary>Đang trả bộ phận về tư thế gốc (sau khi hết bước hoặc bị dừng).</summary>
        public bool IsRestoring => _restoring;
        public VehiclePart Part { get; private set; }
        public PartDemo Demo { get; private set; }
        public int StepIndex { get; private set; } = -1;
        public DemoStep CurrentStep => Demo != null && StepIndex >= 0 && StepIndex < Demo.Steps.Count ? Demo.Steps[StepIndex] : null;
        /// <summary>Giây đã chạy của bước hiện tại.</summary>
        public float StepElapsed => IsPlaying && StepIndex >= 0 ? _clock - _stepStart : 0f;
        /// <summary>Tốc độ demo (1 = bình thường); giữ nguyên giữa các lần xem, về 1 khi nạp lại cảnh.</summary>
        public float Speed { get; private set; } = 1f;
        /// <summary>Demo đang tạm dừng (nút ‖ trên bảng chú thích). Mỗi lần xem mới bắt đầu ở trạng thái chạy.</summary>
        public bool IsPaused { get; private set; }

        /// <summary>Tạm dừng / chạy tiếp demo đang xem (không ảnh hưởng lúc đang trả bộ phận về tư thế gốc).</summary>
        public void SetPaused(bool paused)
        {
            IsPaused = paused && IsPlaying && !_restoring;
            if (_sequence.isAlive) _sequence.isPaused = IsPaused;
        }

        /// <summary>Đổi tốc độ demo; áp dụng ngay cho demo đang chạy.</summary>
        public void SetSpeed(float speed)
        {
            Speed = Mathf.Clamp(speed, 0.1f, 4f);
            if (_sequence.isAlive) _sequence.timeScale = Speed;
        }
        public float StepDuration => CurrentStep != null ? MotionMath.StepDuration(CurrentStep) : 0f;

        /// <summary>Bắt đầu bước (chỉ số bước) — điều phối đặt camera.</summary>
        public event Action<int> StepStarted;
        /// <summary>Demo kết thúc và bộ phận đã về tư thế gốc. true = chạy hết các bước, false = bị dừng giữa chừng.</summary>
        public event Action<bool> Finished;

        public void Setup(PartHighlighter highlighter) => _highlighter = highlighter;

        /// <summary>Chạy demo chính của bộ phận.</summary>
        public void Play(VehiclePart part) => Play(part, part != null ? part.Demo : null);

        public void Play(VehiclePart part, PartDemo demo)
        {
            if (part == null || demo == null || demo.IsEmpty) return;
            if (IsPlaying) StopImmediate();
            Part = part;
            Demo = demo;
            IsPlaying = true;
            _restoring = false;
            StepIndex = -1;
            _highlightKey = null;
            _roomDarkened = false;
            _clock = 0f;
            IsPaused = false;
            CaptureRest();

            _sequence = Sequence.Create();
            var t = 0f;
            for (var i = 0; i < Demo.Steps.Count; i++)
            {
                var step = Demo.Steps[i];
                var index = i;
                _sequence.InsertCallback(t, () => BeginStep(index));
                foreach (var a in step.Actions)
                {
                    if (a.Target == null) continue;
                    var tween = MakeTween(a);
                    if (tween.isAlive) _sequence.Insert(t + a.Delay, tween);
                }
                t += MotionMath.StepDuration(step);
            }
            _sequence.InsertCallback(t, () => BeginRestore(true));
            _sequence.timeScale = Speed;
            AgvsLog.Info("Training", $"Xem hoạt động: {part.DisplayName} — {Demo.Title}, {Demo.Steps.Count} bước, {t:0.0} giây");
        }

        /// <summary>Dừng giữa chừng: bộ phận trả về tư thế gốc (mượt) rồi phát Finished(false).</summary>
        public void Stop()
        {
            if (!IsPlaying || _restoring) return;
            if (_sequence.isAlive) _sequence.Stop();
            BeginRestore(false);
        }

        private void BeginStep(int index)
        {
            StepIndex = index;
            _stepStart = _clock;
            if ((!_roomDarkened && LightsLamp(Demo.Steps[index])) || CastsBeam(Demo.Steps[index]))
            {
                // demo đèn: tắt đèn trần 5 giây từ bước đèn xe bắt đầu sáng để thấy rõ tín hiệu, rồi tự bật lại; bước có chùm
                // sáng (đèn cốt / pha) tính lại 5 giây từ đầu bước để phòng còn tối suốt lúc đèn chiếu (F4D và F16D như nhau)
                _roomDarkened = true;
                RoomLights.Find()?.Darken();
            }
            StepStarted?.Invoke(index);
        }

        /// <summary>Bước có hiệu ứng là chùm sáng Spot (prefab có Light Spot, vd. PF_VFX_HeadlightBeam, PF_VFX_F16D_LowBeam_*).</summary>
        internal static bool CastsBeam(DemoStep step)
        {
            foreach (var a in step.Actions)
                if (a.Kind == MotionKind.Vfx && a.Vfx != null)
                    foreach (var l in a.Vfx.GetComponentsInChildren<Light>(true))
                        if (l.type == LightType.Spot) return true;
            return false;
        }

        /// <summary>
        /// Bước có bật đèn ngoài xe (Emission trên object tên chứa "Light"). Đèn báo đồng hồ (<c>Dash_*</c>) bỏ qua. Đèn F16D bật
        /// bằng màu gốc của kính (<see cref="MotionAction.Lamp"/>) vẫn tính — trước đây bị bỏ cùng đèn báo nên demo đèn F16D
        /// không tắt đèn nhà xưởng như F4D.
        /// </summary>
        internal static bool LightsLamp(DemoStep step)
        {
            foreach (var a in step.Actions)
                if (a.Kind == MotionKind.Emission && !a.IsSilent &&
                    (!a.UseBaseColor || (a.TargetName != null && !a.TargetName.StartsWith("Dash", StringComparison.OrdinalIgnoreCase))) &&
                    a.Emission is EmissionMode.On or EmissionMode.Blink or EmissionMode.Strobe &&
                    a.TargetName != null && a.TargetName.IndexOf("Light", StringComparison.OrdinalIgnoreCase) >= 0)
                    return true;
            return false;
        }

        private Tween MakeTween(MotionAction a)
        {
            var target = a.Target;
            switch (a.Kind)
            {
                case MotionKind.Rotate:
                    return Custom(a.From, a.To, a.Duration, a.Ease, v => ApplyRotate(target, a, v));
                case MotionKind.Spin:
                    return Custom(a.From, a.From + a.To * a.Duration, a.Duration, Ease.Linear, v => ApplyRotate(target, a, v));
                case MotionKind.Translate:
                    return Custom(a.From, a.To, a.Duration, a.Ease, v => ApplyTranslate(target, a, v));
                case MotionKind.Emission:
                    // nháy: giá trị = số chu kỳ đã qua; bật / tắt: giữ nguyên trong suốt thời gian
                    var total = Mathf.Max(a.To, 0.01f) * a.Duration;
                    return Custom(0f, total, Mathf.Max(a.Duration, 0.01f), Ease.Linear, v => ApplyEmission(target, a, v, total));
                case MotionKind.SwapMesh:
                    return Custom(0f, 1f, 0.01f, Ease.Linear, _ => ApplySwap(target, a));
                case MotionKind.Vfx:
                    return Custom(0f, 1f, Mathf.Max(a.Duration, 0.01f), Ease.Linear, v => ApplyVfx(target, a, v));
                case MotionKind.Readout:
                    return Custom(a.From, a.To, Mathf.Max(a.Duration, 0.01f), a.Ease, v => ApplyReadout(target, a, v));
                case MotionKind.Shake:
                    return Custom(0f, 1f, Mathf.Max(a.Duration, 0.01f), Ease.Linear, k => ApplyShake(target, a, k));
                case MotionKind.ScreenPage:
                    return Custom(0f, 1f, 0.01f, Ease.Linear, _ => ApplyScreenPage(target, a));
                default:
                    return default;
            }
        }

        private static Tween Custom(float from, float to, float duration, Ease ease, Action<float> apply)
            => Tween.Custom(new TweenSettings<float>(from, to, new TweenSettings(duration, ease)), apply);

        private void ApplyRotate(Transform target, MotionAction a, float degrees)
        {
            if (target == null || !_rest.TryGetValue(target, out var rest)) return;
            var turn = Quaternion.AngleAxis(degrees, a.Axis);
            var basePose = Quaternion.Euler(a.BasePose);
            rest.SpinDelta = a.BaseOnLeft ? basePose * turn : turn * basePose;
            rest.SpinOffset = a.Pivot != Vector3.zero
                ? MotionMath.RotatedPosition(rest.Position, rest.Rotation, a.Axis, a.Pivot, degrees) - rest.Position
                : Vector3.zero;
            Compose(target, rest);
        }

        private void ApplyTranslate(Transform target, MotionAction a, float meters)
        {
            if (target == null || !_rest.TryGetValue(target, out var rest)) return;
            rest.Shift = a.Axis * meters;
            Compose(target, rest);
        }

        private static void Compose(Transform target, Rest rest)
        {
            var rotation = rest.Rotation * rest.SpinDelta;
            target.localRotation = rotation;
            target.localPosition = rest.Position + rest.SpinOffset + rotation * rest.Shift;
        }

        private void ApplyShake(Transform target, MotionAction a, float k)
        {
            if (target == null || !_rest.TryGetValue(target, out var rest)) return;
            // rung ngẫu nhiên mượt (Perlin), biên độ lên rồi xuống theo sin để không giật ở hai đầu
            var t = k * a.Duration * Mathf.Max(a.From, 1f);
            var envelope = Mathf.Sin(Mathf.PI * Mathf.Clamp01(k));
            var offset = new Vector3(Mathf.PerlinNoise(t, 0.31f) - 0.5f, Mathf.PerlinNoise(0.73f, t) - 0.5f, Mathf.PerlinNoise(t, 1.97f) - 0.5f) * (2f * a.To * envelope);
            target.localPosition = rest.Position + offset;
            if (k >= 1f) target.localPosition = rest.Position;
        }

        private void ApplyEmission(Transform target, MotionAction a, float cycles, float total = 0f)
        {
            if (target == null) return;
            var on = a.Emission switch
            {
                EmissionMode.On => true,
                EmissionMode.Off or EmissionMode.Dark => false,
                EmissionMode.Strobe => BeaconFlash.IsOn(cycles * BeaconFlash.Period),
                _ => cycles < total - 1e-4f && MotionMath.BlinkOn(cycles),
            };
            foreach (var r in target.GetComponentsInChildren<Renderer>())
            {
                if (!_savedBlocks.ContainsKey(r))
                {
                    SaveBlock(r);
                    EnsureEmissionKeyword(r);
                }
                var mat = r.sharedMaterial;
                var baseColor = mat != null && mat.HasProperty(BaseColorId) ? mat.GetColor(BaseColorId) : Color.white;
                var block = new MaterialPropertyBlock();
                r.GetPropertyBlock(block);
                var glow = a.UseBaseColor ? baseColor * a.Color.r : a.Color;
                block.SetColor(EmissionColorId, on ? glow : Color.black);
                // màn hình tắt: tối hẳn cả chữ in trên texture; bật lại thì về màu gốc
                block.SetColor(BaseColorId, a.Emission == EmissionMode.Dark ? baseColor * 0.06f : baseColor);
                r.SetPropertyBlock(block);
            }
            // màn hình tắt thì số vẽ chồng (vòng tua…) cũng tắt theo
            var readout = target.Find(ReadoutName);
            if (readout != null) readout.gameObject.SetActive(a.Emission != EmissionMode.Dark);
        }

        /// <summary>Giữ property block gốc của renderer (lần đầu demo chạm vào) để trả lại khi kết thúc.</summary>
        private void SaveBlock(Renderer r)
        {
            if (_savedBlocks.ContainsKey(r)) return;
            var saved = new MaterialPropertyBlock();
            if (r.HasPropertyBlock()) r.GetPropertyBlock(saved);
            _savedBlocks[r] = saved;
        }

        private void ApplyScreenPage(Transform target, MotionAction a)
        {
            if (target == null || a.Texture == null) return;
            foreach (var r in target.GetComponentsInChildren<Renderer>())
            {
                var mat = r.sharedMaterial;
                if (mat == null || !mat.HasProperty(BaseMapId)) continue;
                SaveBlock(r);
                var block = new MaterialPropertyBlock();
                r.GetPropertyBlock(block);
                block.SetTexture(BaseMapId, a.Texture);
                r.SetPropertyBlock(block);
            }
        }

        /// <summary>
        /// _EmissionColor chỉ có tác dụng khi material bật _EMISSION. Đèn báo đã được F4DVehicleState bật sẵn (bản sao
        /// material riêng); object khác (màn LCD…) thì bật trên bản sao riêng của renderer, phát sáng gốc đặt về đen.
        /// </summary>
        private static void EnsureEmissionKeyword(Renderer r)
        {
            var shared = r.sharedMaterials;
            var needs = false;
            foreach (var m in shared)
                if (m != null && m.HasProperty(EmissionColorId) && !m.IsKeywordEnabled("_EMISSION")) needs = true;
            if (!needs) return;
            foreach (var m in r.materials)
            {
                if (m == null || !m.HasProperty(EmissionColorId) || m.IsKeywordEnabled("_EMISSION")) continue;
                m.EnableKeyword("_EMISSION");
                m.SetColor(EmissionColorId, Color.black);
            }
        }

        private void ApplySwap(Transform target, MotionAction a)
        {
            if (target == null || a.Mesh == null || !_rest.TryGetValue(target, out var rest) || rest.Filter == null) return;
            rest.Filter.sharedMesh = a.Mesh;
        }

        private void ApplyVfx(Transform target, MotionAction a, float t)
        {
            if (target == null || a.Vfx == null) return;
            var name = "[DemoVfx] " + a.Vfx.name;
            var existing = target.Find(name);
            if (t < 1f && existing == null)
            {
                var go = Instantiate(a.Vfx, target, false);
                go.name = name;
                _spawned.Add(go);
            }
            else if (t >= 1f && existing != null)
            {
                _spawned.Remove(existing.gameObject);
                Destroy(existing.gameObject);
            }
        }

        private void ApplyReadout(Transform target, MotionAction a, float value)
        {
            if (target == null) return;
            var holder = target.Find(ReadoutName);
            TextMeshPro text;
            if (holder == null)
            {
                var go = new GameObject(ReadoutName);
                go.transform.SetParent(target, false);
                go.transform.localPosition = a.Pivot + a.Axis * 0.0008f; // nổi trên mặt màn hình một chút, không chìm vào mesh
                // chữ TMP 3D đọc được khi nhìn theo +Z của nó → Z hướng vào trong màn hình (ngược pháp tuyến nhìn ra)
                go.transform.localRotation = Quaternion.LookRotation(-a.Axis, a.Up);
                text = go.AddComponent<TextMeshPro>();
                text.font = UiFactory.Bold;
                text.alignment = TextAlignmentOptions.Center;
                text.textWrappingMode = TextWrappingModes.NoWrap;
                text.richText = true;
                // TMP 3D: cỡ chữ 10 ≈ 1 m chiều cao dòng → cỡ = chiều cao (m) × 10
                text.fontSize = a.Size * 10f;
                text.rectTransform.sizeDelta = new Vector2(a.Size * 8f, a.Size * 1.6f);
                text.color = new Color(0.85f, 0.95f, 1f);
                _spawned.Add(go);
            }
            else text = holder.GetComponent<TextMeshPro>();
            // nền tối che chữ in sẵn trên texture màn hình (vd. "0 rpm")
            text.text = $"<mark=#0A1424F2 padding=\"14,14,4,4\">{string.Format(a.Format, value)}</mark>";
        }

        private void Update()
        {
            if (IsPlaying && !_restoring && !IsPaused) _clock += Time.deltaTime * Speed;
        }

        // ------------------------------------------------------------------ tô sáng theo bước
        private void LateUpdate()
        {
            if (!IsPlaying || _restoring || _highlighter == null) return;
            var step = CurrentStep;
            if (step == null) return;
            var elapsed = StepElapsed;
            var duration = StepDuration;
            // khoá = bước + nhãn nào đang hiện → chỉ dựng lại danh sách khi đổi
            var key = StepIndex.ToString();
            for (var i = 0; i < step.Labels.Count; i++) key += MotionMath.LabelAlpha(step.Labels[i], elapsed, duration) > 0f ? "1" : "0";
            if (key == _highlightKey) return;
            _highlightKey = key;

            _primary.Clear();
            _secondary.Clear();
            foreach (var a in step.Actions)
                if (a.Target != null && a.Highlights) AddRenderers(a.Target, a.Role);
            foreach (var h in step.Highlights)
                if (h.Target != null) AddRenderers(h.Target, h.Role);
            foreach (var l in step.Labels)
                if (l.Target != null && MotionMath.LabelAlpha(l, elapsed, duration) > 0f) AddRenderers(l.Target, l.Role);
            if (_primary.Count == 0 && _secondary.Count == 0)
                foreach (var r in Part.Renderers)
                    if (r != null) _primary.Add(r);
            _secondary.ExceptWith(_primary);
            var dim = new List<Renderer>();
            foreach (var r in _allRenderers)
                if (r != null && !_primary.Contains(r) && !_secondary.Contains(r)) dim.Add(r);
            _highlighter.SetDemo(_primary, _secondary, dim);
        }

        private void AddRenderers(Transform t, MotionRole role)
        {
            foreach (var r in t.GetComponentsInChildren<Renderer>(true))
                (role == MotionRole.Primary ? _primary : _secondary).Add(r);
        }

        // ------------------------------------------------------------------ trạng thái gốc
        private void CaptureRest()
        {
            _rest.Clear();
            _savedBlocks.Clear();
            foreach (var a in Demo.AllActions())
            {
                var t = a.Target;
                if (t == null || _rest.ContainsKey(t)) continue;
                var filter = t.GetComponent<MeshFilter>();
                _rest[t] = new Rest { Position = t.localPosition, Rotation = t.localRotation, Filter = filter, Mesh = filter != null ? filter.sharedMesh : null };
            }
            // renderer có thể phủ tối: cả xe trừ kính / đèn trong suốt (phủ kính chắn gió thì không còn thấy bên trong cabin)
            _allRenderers.Clear();
            if (Part.VehicleRoot != null)
                foreach (var r in Part.VehicleRoot.GetComponentsInChildren<Renderer>())
                    if (r is MeshRenderer && !IsTransparent(r)) _allRenderers.Add(r);
        }

        private void BeginRestore(bool completed)
        {
            if (_restoring) return;
            _restoring = true;
            IsPaused = false;
            if (!completed && _roomDarkened) RoomLights.Find()?.Restore();
            if (_highlighter != null) _highlighter.ClearDemo();
            // đèn, màn hình, mesh, chữ, hiệu ứng trả về ngay; vị trí / hướng trả về mượt
            RestoreInstant();

            var from = new List<(Transform t, Vector3 p, Quaternion r)>();
            foreach (var pair in _rest)
                if (pair.Key != null) from.Add((pair.Key, pair.Key.localPosition, pair.Key.localRotation));
            _restoreTween = Custom(0f, 1f, _restoreSeconds, Ease.InOutSine, k =>
            {
                foreach (var (t, p, r) in from)
                {
                    if (t == null || !_rest.TryGetValue(t, out var rest)) continue;
                    t.localPosition = Vector3.Lerp(p, rest.Position, k);
                    t.localRotation = Quaternion.Slerp(r, rest.Rotation, k);
                }
            }).OnComplete(() => EndDemo(completed));
        }

        private void RestoreInstant()
        {
            foreach (var pair in _savedBlocks)
                if (pair.Key != null) pair.Key.SetPropertyBlock(pair.Value.isEmpty ? null : pair.Value);
            _savedBlocks.Clear();
            foreach (var rest in _rest.Values)
                if (rest.Filter != null && rest.Mesh != null) rest.Filter.sharedMesh = rest.Mesh;
            foreach (var go in _spawned)
                if (go != null) Destroy(go);
            _spawned.Clear();
        }

        private void EndDemo(bool completed)
        {
            SnapToRest();
            IsPlaying = false;
            _restoring = false;
            StepIndex = -1;
            AgvsLog.Info("Training", completed ? "Xem hoạt động: xong, bộ phận đã về như cũ" : "Xem hoạt động: dừng giữa chừng, bộ phận đã về như cũ");
            Finished?.Invoke(completed);
        }

        private void SnapToRest()
        {
            foreach (var pair in _rest)
            {
                if (pair.Key == null) continue;
                pair.Key.localPosition = pair.Value.Position;
                pair.Key.localRotation = pair.Value.Rotation;
            }
        }

        /// <summary>Huỷ ngay (không tween) — đổi demo khác giữa chừng, rời cảnh.</summary>
        private void StopImmediate()
        {
            if (_sequence.isAlive) _sequence.Stop();
            if (_restoreTween.isAlive) _restoreTween.Stop();
            RestoreInstant();
            SnapToRest();
            if (_highlighter != null) _highlighter.ClearDemo();
            IsPlaying = false;
            _restoring = false;
            IsPaused = false;
            StepIndex = -1;
        }

        /// <summary>
        /// Tư thế gốc (thế giới) của object trong demo — mũi tên vẽ theo tư thế này để không quay theo bộ phận.
        /// </summary>
        public bool TryGetRestWorld(Transform t, out Vector3 position, out Quaternion rotation)
        {
            position = default;
            rotation = default;
            if (t == null || !_rest.TryGetValue(t, out var rest)) return false;
            var parent = t.parent;
            position = parent != null ? parent.TransformPoint(rest.Position) : rest.Position;
            rotation = parent != null ? parent.rotation * rest.Rotation : rest.Rotation;
            return true;
        }

        private static bool IsTransparent(Renderer r)
        {
            foreach (var m in r.sharedMaterials)
                if (m != null && m.renderQueue >= (int)UnityEngine.Rendering.RenderQueue.AlphaTest + 50) return true;
            return false;
        }

        private void OnDisable()
        {
            if (IsPlaying) StopImmediate();
        }
    }
}
