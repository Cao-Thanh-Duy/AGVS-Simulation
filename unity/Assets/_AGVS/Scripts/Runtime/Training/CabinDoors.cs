using System;
using System.Collections.Generic;
using UnityEngine;

namespace AGVS.Training
{
    /// <summary>
    /// Cửa cabin mở được của xe (F16D: 2 cửa bản lề sau, mở ngược về phía sau xe). Mỗi cửa: bản lề (điểm + trục đứng của xe),
    /// các mảnh quay cùng cửa (mảnh nằm ngoài nhóm cửa trong FBX cũng khai báo vào), góc mở có dấu. <see cref="ExploreController"/>
    /// dùng khi vào / ra ghế lái ở Khám phá tự do: camera đi tới cửa gần nhất → cửa mở → camera vào ghế → cửa đóng.
    /// Builder (<c>CabinDoorsSetup</c>) điền danh sách; chỗ đứng trước cửa tính lúc chạy từ hình bao các mảnh.
    /// </summary>
    public sealed class CabinDoors : MonoBehaviour
    {
        [Serializable]
        public sealed class Door
        {
            [Tooltip("Tên hiển thị / log")]
            public string Name;
            [Tooltip("Điểm bản lề (pivot của cửa trong FBX)")]
            public Transform Hinge;
            [Tooltip("Các mảnh quay cùng cửa (cánh cửa + kính + tay nắm…)")]
            public List<Transform> Leaves = new();
            [Tooltip("Góc mở (độ, có dấu) quanh trục đứng của xe — dấu chọn sao cho mép tự do đi ra ngoài thân xe")]
            public float OpenAngle = 75f;

            [NonSerialized] public Vector3[] RestPos;
            [NonSerialized] public Quaternion[] RestRot;
            [NonSerialized] public Vector3 Center, Outward;
            [NonSerialized] public float Open;
            [NonSerialized] public Transform Exit;
        }

        [SerializeField] private List<Door> _doors = new();
        [Tooltip("Gốc xe (trục đứng của bản lề = up của gốc xe)")]
        [SerializeField] private Transform _vehicleRoot;

        public IReadOnlyList<Door> Doors => _doors;
        public bool HasDoors => _doors.Count > 0;

        public void Setup(Transform vehicleRoot, List<Door> doors)
        {
            _vehicleRoot = vehicleRoot;
            _doors = doors;
        }

        private void Awake()
        {
            var root = _vehicleRoot != null ? _vehicleRoot : transform;
            var vehicleCenter = Bounds(root.GetComponentsInChildren<Renderer>()).center;
            foreach (var d in _doors)
            {
                d.Leaves.RemoveAll(t => t == null);
                d.RestPos = new Vector3[d.Leaves.Count];
                d.RestRot = new Quaternion[d.Leaves.Count];
                var renderers = new List<Renderer>();
                for (var i = 0; i < d.Leaves.Count; i++)
                {
                    d.RestPos[i] = d.Leaves[i].localPosition;
                    d.RestRot[i] = d.Leaves[i].localRotation;
                    renderers.AddRange(d.Leaves[i].GetComponentsInChildren<Renderer>());
                }
                d.Center = Bounds(renderers).center;
                var outward = Vector3.ProjectOnPlane(d.Center - vehicleCenter, root.up);
                d.Outward = Vector3.Project(outward, root.right).normalized;
                var exit = new GameObject("DoorExit_" + d.Name).transform;
                exit.SetParent(transform, false);
                d.Exit = exit;
            }
        }

        private static Bounds Bounds(IEnumerable<Renderer> renderers)
        {
            var has = false;
            var b = new Bounds();
            foreach (var r in renderers)
            {
                if (r == null) continue;
                if (!has) { b = r.bounds; has = true; }
                else b.Encapsulate(r.bounds);
            }
            return b;
        }

        public Door Nearest(Vector3 point)
        {
            Door best = null;
            var bestD = float.MaxValue;
            foreach (var d in _doors)
            {
                var dist = (d.Center - point).sqrMagnitude;
                if (dist < bestD) { bestD = dist; best = d; }
            }
            return best;
        }

        /// <summary>Đặt độ mở 0 (đóng) … 1 (mở hết góc OpenAngle): quay mọi mảnh quanh bản lề từ tư thế gốc.</summary>
        public void SetOpen(Door d, float t)
        {
            if (d == null || d.RestPos == null || d.Hinge == null) return;
            d.Open = Mathf.Clamp01(t);
            var up = (_vehicleRoot != null ? _vehicleRoot : transform).up;
            var q = Quaternion.AngleAxis(d.OpenAngle * d.Open, up);
            var hinge = d.Hinge.parent != null ? d.Hinge.parent.TransformPoint(HingeLocal(d)) : HingeLocal(d);
            for (var i = 0; i < d.Leaves.Count; i++)
            {
                var leaf = d.Leaves[i];
                var parent = leaf.parent;
                // tư thế gốc trong hệ thế giới → quay quanh bản lề → đổi lại về local của cha
                var restWorldPos = parent != null ? parent.TransformPoint(d.RestPos[i]) : d.RestPos[i];
                var restWorldRot = parent != null ? parent.rotation * d.RestRot[i] : d.RestRot[i];
                var pos = hinge + q * (restWorldPos - hinge);
                var rot = q * restWorldRot;
                leaf.SetPositionAndRotation(pos, rot);
            }
        }

        // bản lề có thể chính là một mảnh đang quay (cánh cửa) → lấy vị trí lúc đóng, không lấy vị trí hiện tại
        private static Vector3 HingeLocal(Door d)
        {
            var i = d.Leaves.IndexOf(d.Hinge);
            return i >= 0 ? d.RestPos[i] : d.Hinge.localPosition;
        }

        /// <summary>
        /// Chỗ mắt người đứng trước cửa: cách mặt cửa <paramref name="distance"/> m, lệch về phía mép tự do (phía đầu xe với
        /// cửa bản lề sau) để cánh cửa mở ra không quệt camera, nhìn chéo vào khe cửa; <paramref name="groundY"/> +
        /// <paramref name="eyeHeight"/> là độ cao mắt.
        /// </summary>
        public Pose StandPose(Door d, float groundY, float eyeHeight, float distance = 1.05f)
        {
            var root = _vehicleRoot != null ? _vehicleRoot : transform;
            var hingeToCenter = Vector3.ProjectOnPlane(d.Center - d.Hinge.position, root.up);
            var p = d.Center + d.Outward * distance + hingeToCenter * 0.9f;
            p.y = groundY + eyeHeight;
            var look = d.Center - p;
            look.y *= 0.5f;
            var pose = new Pose(p, Quaternion.LookRotation(look.normalized, Vector3.up));
            d.Exit.position = new Vector3(p.x, groundY, p.z);
            d.Exit.rotation = Quaternion.Euler(0f, pose.rotation.eulerAngles.y, 0f);
            return pose;
        }

        /// <summary>Điểm giữa khe cửa (ngang mắt người ngồi) — camera đi qua đây khi vào / ra ghế lái.</summary>
        public Vector3 Doorway(Door d, float y) => new(d.Center.x, y, d.Center.z);

        private void OnDisable()
        {
            foreach (var d in _doors) if (d.Open > 0f) SetOpen(d, 0f);
        }
    }
}
