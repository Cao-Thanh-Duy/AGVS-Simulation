using System.Collections.Generic;
using AGVS.Training;
using UnityEditor;
using UnityEngine;

namespace AGVS.Editor
{
    /// <summary>
    /// Hai cửa cabin F16D cho hoạt cảnh vào / ra ghế lái (<see cref="CabinDoors"/>). Trong FBX: <c>door R</c> (bên trái xe,
    /// phía người lái, x−) chứa đủ mảnh; <c>door L</c> (x+) thiếu khung kính + bản lề cửa sổ — các mảnh đó nằm thẳng dưới
    /// gốc F16D nên khai báo thêm. Pivot của <c>door R/L</c> là bản lề ở mép SAU cửa → cửa mở ngược về sau, mép trước đi ra
    /// ngoài thân xe (góc 75°, giá trị minh hoạ).
    /// </summary>
    internal static class F16DCabinDoors
    {
        private const float OpenDeg = 75f;

        private static readonly string[] LeftExtras =
        {
            "sup door L", "sup door window L a 1", "sup door window L a 2", "sup door window L b 1", "sup door window L b 2",
            "sup door window L c 1", "sup door window l c 2",
        };

        internal static void Apply(Transform vehicle, Transform exploreRoot)
        {
            var doors = new List<CabinDoors.Door>();
            Add(doors, vehicle, "door R", "Cửa trái (người lái)", null);
            Add(doors, vehicle, "door L", "Cửa phải", LeftExtras);
            if (doors.Count == 0)
            {
                AGVS.Core.AgvsLog.Warn("Editor", "F16D: không thấy object 'door R' / 'door L' — bỏ hoạt cảnh mở cửa");
                return;
            }
            var go = new GameObject("CabinDoors");
            go.transform.SetParent(exploreRoot, false);
            go.AddComponent<CabinDoors>().Setup(vehicle, doors);
            EditorUtility.SetDirty(go);
        }

        private static void Add(List<CabinDoors.Door> doors, Transform vehicle, string name, string display, string[] extras)
        {
            var leaf = vehicle.Find(name);
            if (leaf == null) return;
            var leaves = new List<Transform> { leaf };
            if (extras != null)
                foreach (var e in extras)
                {
                    var t = vehicle.Find(e);
                    if (t != null) leaves.Add(t);
                }
            // dấu góc: mép trước (từ bản lề tới tâm cửa) quay ra phía ngoài thân xe quanh trục đứng
            var bounds = new Bounds(leaf.position, Vector3.zero);
            foreach (var r in leaf.GetComponentsInChildren<Renderer>()) bounds.Encapsulate(r.bounds);
            var front = Vector3.ProjectOnPlane(bounds.center - leaf.position, vehicle.up);
            var outward = Vector3.Project(bounds.center - vehicle.position, vehicle.right);
            var sign = Mathf.Sign(Vector3.Dot(Vector3.Cross(front, outward), vehicle.up));
            doors.Add(new CabinDoors.Door { Name = display, Hinge = leaf, Leaves = leaves, OpenAngle = OpenDeg * sign });
        }
    }
}
