using System;
using System.Collections.Generic;
using System.Linq;
using AGVS.Core;
using AGVS.Scenarios;
using AGVS.Vehicles;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace AGVS.Training
{
    /// <summary>
    /// Điều phối lượt học T-02 (SRS 3.10.1): người học ngồi sẵn ghế lái, rê chuột nhìn quanh, nhắm vào bộ điều khiển và
    /// bấm để thao tác; bước hiện tại được làm nổi bật, thao tác sai được giải thích (MSG-12) và không cho qua bước. Xong
    /// bước cuối → S-06 + bản ghi phiên LEARN cục bộ (<see cref="LearnSessionRecord"/>).
    /// </summary>
    public sealed class LearnController : MonoBehaviour
    {
        [SerializeField] private F4DCabinView _view;
        [SerializeField] private LearnUI _ui;
        [SerializeField] private PartHighlighter _highlighter;
        [SerializeField] private Camera _camera;
        [Tooltip("Mắt người lái theo toạ độ local của xe (ghế lái trái)")]
        [SerializeField] private Vector3 _eyeLocal = new(-0.336f, 1.56f, -0.72f);
        [Tooltip("Hướng nhìn ban đầu: yaw (độ, quanh trục đứng của xe) và pitch (độ, dương = nhìn xuống)")]
        [SerializeField] private Vector2 _startYawPitch = new(40f, 45f);
        [SerializeField] private float _mouseSensitivity = 0.09f;
        [SerializeField] private Vector2 _yawLimit = new(-110f, 110f);
        [SerializeField] private Vector2 _pitchLimit = new(-45f, 70f);
        [Tooltip("Tầm với của tay (m)")]
        [SerializeField] private float _reach = 1.6f;
        [Tooltip("Giữ câu hỏi bước cuối lại vài giây để người học kịp nhìn đồng hồ")]
        [SerializeField] private float _questionDelay = 1.5f;

        private F4DCabinLogic _cabin;
        private F4DEngineStartLesson _lesson;
        private float _yaw, _pitch;
        private Vector3 _eye, _eyeGoal;
        private float _fov, _fovGoal, _defaultFov = 62f;
        private float _aimYaw, _aimPitch, _aimLeft;
        [Tooltip("Đếm ngược trước khi bắt đầu lượt học (giây)")]
        [SerializeField] private float _countdownSeconds = 3f;
        private float _countdownLeft;

        /// <summary>Bỏ đếm ngược (test tự động).</summary>
        public void SkipCountdown()
        {
            _countdownLeft = 0f;
            _ui.ShowCountdown(0, null);
        }
        private int _shownStep = -1;
        private float _questionAt = -1f;
        private bool _questionOpen, _finished, _paused;
        private CabinControl _hover;
        private DateTime _startedUtc;

        public F4DCabinLogic Cabin => _cabin;
        public F4DEngineStartLesson Lesson => _lesson;
        public LearnSessionRecord LastRecord { get; private set; }

        /// <summary>Đặt hướng nhìn (độ) — dùng cho test và khi chuyển bước cần nhìn vào bộ phận.</summary>
        public void Look(float yaw, float pitch)
        {
            _yaw = Mathf.Clamp(yaw, _yawLimit.x, _yawLimit.y);
            _pitch = Mathf.Clamp(pitch, _pitchLimit.x, _pitchLimit.y);
            _aimLeft = 0f;
            PlaceCamera();
        }

        /// <summary>Tắt đọc chuột (test tự động: chuột Editor không đứng yên).</summary>
        public bool MouseLookEnabled { get; set; } = true;

        public void Setup(F4DCabinView view, LearnUI ui, PartHighlighter highlighter, Camera cam)
        {
            _view = view;
            _ui = ui;
            _highlighter = highlighter;
            _camera = cam;
        }

        private void Start()
        {
            Time.timeScale = 1f;
            _cabin = new F4DCabinLogic();
            _lesson = new F4DEngineStartLesson(_cabin);
            _view.Bind(_cabin);
            _ui.Wire();
            _ui.SetSteps(_lesson.Engine.Steps.Select(s => s.Instruction).ToList(), _lesson.Engine.Steps[0].Source);
            _ui.ResumeRequested += () => SetPaused(false);
            _ui.RestartRequested += Restart;
            _ui.QuitRequested += Quit;
            _lesson.Engine.MistakeMade += m => _ui.Toast(m.message);
            _lesson.Engine.AllCompleted += Finish;
            _yaw = _startYawPitch.x;
            _pitch = _startYawPitch.y;
            _startedUtc = DateTime.UtcNow;
            var first = _lesson.Engine.Current;
            _ui.ShowStep(0, _lesson.Engine.Steps.Count, first.Instruction, first.Source);
            _ui.SetStatus(0f, 0);
            _countdownLeft = _countdownSeconds;
            _ui.ShowCountdown(Mathf.CeilToInt(_countdownLeft), null);
            _eye = _eyeGoal = _eyeLocal;
            if (_camera != null) _defaultFov = _camera.fieldOfView;
            _fov = _fovGoal = _defaultFov;
            LockCursor(true);
            AgvsLog.Info("Learn", $"Bắt đầu học {F4DEngineStartLesson.ScenarioCode} {F4DEngineStartLesson.Title}");
        }

        private void Update()
        {
            var kb = Keyboard.current;
            var mouse = Mouse.current;
            if (kb != null && kb.escapeKey.wasPressedThisFrame && !_finished && !_questionOpen) SetPaused(!_paused);
            if (_paused || _finished) return;

            // đếm ngược trước khi bắt đầu: chưa tính giờ, chưa nhận thao tác; camera đã ở ghế lái để người học định hướng
            if (_countdownLeft > 0f)
            {
                _countdownLeft -= Time.deltaTime;
                _ui.ShowCountdown(_countdownLeft > 0f ? Mathf.CeilToInt(_countdownLeft) : 0,
                    "Bạn đang ngồi ghế lái F4D · làm theo hướng dẫn từng bước ở panel bên trái");
                Glide(Time.deltaTime);
                PlaceCamera();
                return;
            }

            _lesson.Tick(Time.deltaTime);
            RefreshStep();
            Glide(Time.deltaTime);
            if (_questionOpen) { PlaceCamera(); return; }

            if (mouse != null && MouseLookEnabled && Cursor.lockState == CursorLockMode.Locked && _aimLeft <= 0f)
            {
                var d = mouse.delta.ReadValue() * _mouseSensitivity;
                _yaw = Mathf.Clamp(_yaw + d.x, _yawLimit.x, _yawLimit.y);
                _pitch = Mathf.Clamp(_pitch - d.y, _pitchLimit.x, _pitchLimit.y);
            }
            PlaceCamera();
            UpdateHover();
            HandleInput(kb, mouse);
            _ui.SetStatus(_lesson.Engine.Elapsed, _lesson.Engine.Mistakes.Count);
        }

        private void PlaceCamera()
        {
            if (_camera == null || _view.Vehicle == null) return;
            var v = _view.Vehicle;
            var shake = Vector3.zero;
            // rung nhẹ khi đề / máy chạy (minh hoạ)
            var amp = _cabin.Engine == EngineState.Cranking ? 0.0025f : _cabin.Engine == EngineState.Running ? 0.0006f : 0f;
            if (amp > 0f)
                shake = new Vector3(Mathf.PerlinNoise(Time.time * 24f, 0.3f) - 0.5f, Mathf.PerlinNoise(0.7f, Time.time * 24f) - 0.5f, 0f) * (2f * amp);
            _camera.transform.position = v.TransformPoint(_eye) + v.rotation * shake;
            _camera.transform.rotation = v.rotation * Quaternion.Euler(_pitch, _yaw, 0f);
            _camera.fieldOfView = _fov;
        }

        /// <summary>
        /// Bước có <see cref="LearnStep.FocusOn"/>: người học "nghiêng người" tới vị trí mắt của bước và quay nhìn vào bộ
        /// phận (chìa khoá bị vô-lăng che, đồng hồ cần phóng to); bước không có thì về ghế, giữ hướng nhìn hiện tại.
        /// </summary>
        private void ApplyFocus(LearnFocus focus)
        {
            var target = focus != null ? _view.Find(focus.Target) : null;
            if (focus == null || target == null)
            {
                _eyeGoal = _eyeLocal;
                _fovGoal = _defaultFov;
                return;
            }
            _eyeGoal = focus.EyeLocal;
            _fovGoal = focus.FieldOfView;
            var r = target.GetComponentInChildren<Renderer>();
            var world = r != null ? r.bounds.center : target.position;
            var d = (_view.Vehicle.InverseTransformPoint(world) - focus.EyeLocal).normalized;
            _aimYaw = Mathf.Clamp(Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, _yawLimit.x, _yawLimit.y);
            _aimPitch = Mathf.Clamp(-Mathf.Asin(d.y) * Mathf.Rad2Deg, _pitchLimit.x, _pitchLimit.y);
            _aimLeft = 0.9f;
        }

        private void Glide(float dt)
        {
            var k = 1f - Mathf.Exp(-6f * dt);
            _eye = Vector3.Lerp(_eye, _eyeGoal, k);
            _fov = Mathf.Lerp(_fov, _fovGoal, k);
            if (_aimLeft <= 0f) return;
            _aimLeft -= dt;
            _yaw = Mathf.LerpAngle(_yaw, _aimYaw, k * 1.4f);
            _pitch = Mathf.Lerp(_pitch, _aimPitch, k * 1.4f);
        }

        private void UpdateHover()
        {
            _hover = null;
            var ray = new Ray(_camera.transform.position, _camera.transform.forward);
            var best = float.MaxValue;
            foreach (var hit in Physics.RaycastAll(ray, _reach, ~0, QueryTriggerInteraction.Collide))
            {
                var c = hit.collider.GetComponent<CabinControl>();
                if (c != null && hit.distance < best)
                {
                    best = hit.distance;
                    _hover = c;
                }
            }
            if (_hover == null)
            {
                _ui.SetHover(null, null, false);
                return;
            }
            var target = _lesson.Engine.Current != null && _lesson.Engine.Current.Highlights.Contains(_hover.PartName);
            _ui.SetHover($"{_hover.DisplayName}: {StateText(_hover.Kind)}", HintText(_hover.Kind), target);
        }

        private string StateText(CabinControlKind kind) => kind switch
        {
            CabinControlKind.GearLever => _cabin.Gear.ToString(),
            CabinControlKind.ParkingBrake => _cabin.ParkingBrake ? "GÀI" : "NHẢ",
            CabinControlKind.MainSwitch => _cabin.MainSwitch ? "ON" : "OFF",
            _ => _cabin.Key switch { KeyPosition.On => "ON", KeyPosition.Start => "START", _ => "OFF" },
        };

        private string HintText(CabinControlKind kind) => kind switch
        {
            CabinControlKind.GearLever => $"{ExploreUI.IconLeft} đẩy lên (D → N → R)   {ExploreUI.IconRight} kéo xuống (R → N → D)",
            CabinControlKind.ParkingBrake => $"{ExploreUI.IconLeft} {(_cabin.ParkingBrake ? "nhả phanh tay" : "kéo phanh tay")}",
            CabinControlKind.MainSwitch => $"{ExploreUI.IconLeft} {(_cabin.MainSwitch ? "xoay về OFF" : "xoay sang ON")}",
            _ => _cabin.Key switch
            {
                KeyPosition.Off => $"{ExploreUI.IconLeft} xoay sang ON",
                KeyPosition.On => $"Giữ {ExploreUI.IconLeft} (hoặc E) để đề START   {ExploreUI.IconRight} về OFF",
                _ => "Đang đề — thả tay khi máy nổ",
            },
        };

        private void HandleInput(Keyboard kb, Mouse mouse)
        {
            var primaryDown = (mouse != null && mouse.leftButton.wasPressedThisFrame) || (kb != null && kb.eKey.wasPressedThisFrame);
            var primaryUp = (mouse != null && mouse.leftButton.wasReleasedThisFrame) || (kb != null && kb.eKey.wasReleasedThisFrame);
            var secondaryDown = mouse != null && mouse.rightButton.wasPressedThisFrame;

            // thả chìa ở START ở bất cứ đâu (kể cả khi tâm ngắm đã trượt khỏi chìa)
            if (primaryUp && _cabin.Key == KeyPosition.Start) _cabin.TryDo(CabinAction.KeyStartRelease);
            if (_hover == null) return;
            if (primaryDown) Do(Primary(_hover.Kind));
            else if (secondaryDown) Do(Secondary(_hover.Kind));
        }

        private void Do(CabinAction? action)
        {
            if (action.HasValue) _cabin.TryDo(action.Value);
        }

        private CabinAction? Primary(CabinControlKind kind) => kind switch
        {
            CabinControlKind.GearLever => _cabin.Gear == F4DGear.D ? CabinAction.GearN : _cabin.Gear == F4DGear.N ? CabinAction.GearR : null,
            CabinControlKind.ParkingBrake => _cabin.ParkingBrake ? CabinAction.ParkingBrakeOff : CabinAction.ParkingBrakeOn,
            CabinControlKind.MainSwitch => _cabin.MainSwitch ? CabinAction.MainSwitchOff : CabinAction.MainSwitchOn,
            _ => _cabin.Key == KeyPosition.Off ? CabinAction.KeyOn : _cabin.Key == KeyPosition.On ? CabinAction.KeyStartPress : null,
        };

        private CabinAction? Secondary(CabinControlKind kind) => kind switch
        {
            CabinControlKind.GearLever => _cabin.Gear == F4DGear.R ? CabinAction.GearN : _cabin.Gear == F4DGear.N ? CabinAction.GearD : null,
            CabinControlKind.Key => _cabin.Key == KeyPosition.On ? CabinAction.KeyOff : null,
            _ => Primary(kind),
        };

        private void RefreshStep()
        {
            var engine = _lesson.Engine;
            var step = engine.Current;
            if (engine.CurrentIndex != _shownStep && step != null)
            {
                _shownStep = engine.CurrentIndex;
                if (_questionOpen)
                {
                    // câu hỏi của bước trước (đã xong bằng đường khác) không được treo lại
                    _questionOpen = false;
                    _ui.HideQuestion();
                    LockCursor(true);
                }
                ApplyFocus(step.FocusOn);
                _ui.ShowStep(engine.CurrentIndex, engine.Steps.Count, step.Instruction, step.Source);
                if (_highlighter != null)
                    _highlighter.SetDemo(_view.Renderers(step.Highlights), _view.Renderers(step.Indicators), Array.Empty<Renderer>());
                _questionAt = step.Question != null ? Time.time + _questionDelay : -1f;
            }
            if (step == null) return;
            _ui.SetDetail(step.Detail?.Invoke());
            if (step.Question != null && !_questionOpen && _questionAt > 0f && Time.time >= _questionAt)
            {
                _questionOpen = true;
                _ui.SetHover(null, null, false);
                LockCursor(false);
                _ui.ShowQuestion($"Bước {_lesson.Engine.CurrentIndex + 1} · {step.Instruction}", step.Question.Text, step.Question.Options, Answer);
            }
        }

        private void Answer(int option)
        {
            if (!_lesson.Engine.Answer(option)) return; // sai: toast giải thích, vẫn mở câu hỏi
            _questionOpen = false;
            _ui.HideQuestion();
            if (!_finished) LockCursor(true);
        }

        private void Finish()
        {
            _finished = true;
            _questionOpen = false;
            _ui.HideQuestion();
            if (_highlighter != null) _highlighter.ClearDemo();
            var engine = _lesson.Engine;
            LastRecord = LearnSessionRecord.From(engine, F4DEngineStartLesson.ScenarioCode, _startedUtc);
            string path = null;
            try { path = LastRecord.Save(); }
            catch (Exception e) { AgvsLog.Info("Learn", "Không lưu được bản ghi phiên: " + e.Message); }
            AgvsLog.Info("Learn", $"Xong {F4DEngineStartLesson.ScenarioCode}: điểm {LastRecord.score}, {engine.Mistakes.Count} lỗi, {engine.Elapsed:0.0} s → {path}");

            var steps = new List<string>();
            for (var i = 0; i < engine.Steps.Count; i++)
                steps.Add($"{i + 1}. {engine.Steps[i].Instruction}  <color=#73808C>· {Clock(engine.CompletedAt[i])}</color>");
            // cùng một lỗi lặp lại → một dòng cha có tổng số lần, thứ tự theo lần đầu mắc
            var groups = engine.Mistakes.GroupBy(m => m.message)
                .Select(g => (g.Key, (IReadOnlyList<string>)g.Select(m => Clock(m.t)).ToList())).ToList();
            var summary = $"Thời gian {Clock(engine.Elapsed)} · {engine.Mistakes.Count} lỗi đã được giải thích. " +
                          "Kịch bản T-02 đã được đánh dấu Đã học.";
            LockCursor(false);
            _ui.ShowResult(LastRecord.score, summary, steps, groups);
        }

        private static string Clock(float seconds)
        {
            var s = Mathf.FloorToInt(seconds);
            return $"{s / 60:00}:{s % 60:00}";
        }

        private void SetPaused(bool paused)
        {
            _paused = paused;
            Time.timeScale = paused ? 0f : 1f;
            _ui.ShowPause(paused);
            LockCursor(!paused);
        }

        private void Restart()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex >= 0 ? SceneManager.GetActiveScene().name : SceneNames.ApronT02);
        }

        private void Quit()
        {
            Time.timeScale = 1f;
            TrainingUI.QuitApplication();
        }

        private static void LockCursor(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }

        private void OnDestroy()
        {
            Time.timeScale = 1f;
            LockCursor(false);
        }
    }
}
