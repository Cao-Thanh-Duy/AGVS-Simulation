using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace AGVS.Editor
{
    /// <summary>
    /// Đọc khung toạ độ của object trong FBX F16D để khai báo "Xem hoạt động" theo hệ toạ độ xe (X phải, Y lên, Z đầu xe).
    /// Khác F4D, object F16D giữ rotation / tỉ lệ của người dựng (cần trên trụ lái, công tắc, đèn…) — demo cần trục, điểm
    /// local của từng object, nên đổi từ hệ xe sang local bằng chính transform trong FBX (chạy trong Editor khi dựng cảnh).
    /// </summary>
    internal static class F16DModel
    {
        internal const string FbxPath = "Assets/_AGVS/Art/Models/Vehicles/F16D/Src/F16D.fbx";
        private static GameObject _root;
        private static Dictionary<string, Transform> _byName;

        private static Transform Find(string name)
        {
            if (_byName == null)
            {
                _root = AssetDatabase.LoadAssetAtPath<GameObject>(FbxPath);
                _byName = new Dictionary<string, Transform>();
                if (_root != null)
                    foreach (var t in _root.GetComponentsInChildren<Transform>(true))
                        _byName.TryAdd(t.name, t);
            }
            return _byName.TryGetValue(name, out var found) ? found : null;
        }

        /// <summary>Hướng (hệ xe) → hướng local của object (đã chuẩn hoá). Không có object thì trả nguyên hướng.</summary>
        internal static Vector3 LocalDir(string name, Vector3 vehicleDir)
        {
            var t = Find(name);
            if (t == null) return vehicleDir.normalized;
            return t.InverseTransformDirection(_root.transform.TransformDirection(vehicleDir)).normalized;
        }

        /// <summary>
        /// Trục (hệ xe) → trục local chỉ theo phép quay (bỏ tỉ lệ) — dùng cho Rotate / Translate của PartDemoPlayer (quay
        /// rest × AngleAxis, dời rest + restRot × axis × m). Khác <see cref="LocalDir"/> khi object có tỉ lệ âm (vd. nắp
        /// nhiên liệu F16D): InverseTransformDirection đổi dấu theo tỉ lệ → dời ngược chiều.
        /// </summary>
        internal static Vector3 LocalAxis(string name, Vector3 vehicleDir)
        {
            var t = Find(name);
            if (t == null) return vehicleDir.normalized;
            var rel = Quaternion.Inverse(_root.transform.rotation) * t.rotation;
            return (Quaternion.Inverse(rel) * vehicleDir).normalized;
        }

        /// <summary>Điểm (hệ xe, mét) → điểm local của object (đơn vị local của object).</summary>
        internal static Vector3 LocalPoint(string name, Vector3 vehiclePoint)
        {
            var t = Find(name);
            return t == null ? vehiclePoint : t.InverseTransformPoint(_root.transform.TransformPoint(vehiclePoint));
        }

        /// <summary>Tỉ lệ thế giới của object (FBX F16D: phần lớn 1, đèn làm việc 1,2).</summary>
        internal static float Scale(string name)
        {
            var t = Find(name);
            return t == null ? 1f : t.lossyScale.x / Mathf.Max(1e-6f, _root.transform.lossyScale.x);
        }

        /// <summary>Quay local tương ứng hướng nhìn (hệ xe) — dùng cho prefab hiệu ứng gắn vào object.</summary>
        internal static Quaternion LocalLook(string name, Vector3 vehicleForward, Vector3 vehicleUp)
            => Quaternion.LookRotation(LocalDir(name, vehicleForward), LocalDir(name, vehicleUp));
    }
}
