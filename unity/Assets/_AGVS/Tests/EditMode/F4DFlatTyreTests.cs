using System.Linq;
using AGVS.Vehicles;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace AGVS.Tests
{
    /// <summary>
    /// Bánh xẹp F4D (kịch bản T-01 bước 2): model đúng vị trí bánh gốc, lún vừa phải, lốp vẫn chạm đất; prefab F4D có
    /// sẵn <see cref="FlatTyre"/> ở 4 bánh, bật/tắt trả bánh về đúng chỗ.
    /// </summary>
    public class F4DFlatTyreTests
    {
        private const string FlatFbx = "Assets/_AGVS/Art/Models/Vehicles/F4D/Src/F4D_FlatTyre.fbx";
        private const string F4DFbx = "Assets/_AGVS/Art/Models/Vehicles/F4D/Src/F4D.fbx";
        private const string F4DPrefab = "Assets/_AGVS/Prefabs/Vehicles/F4D.prefab";
        private static readonly string[] Wheels = { "Wheel_FL", "Wheel_FR", "Wheel_RL", "Wheel_RR" };

        private GameObject _flat, _vehicle;

        [TearDown]
        public void TearDown()
        {
            if (_flat != null) Object.DestroyImmediate(_flat);
            if (_vehicle != null) Object.DestroyImmediate(_vehicle);
        }

        private static GameObject Spawn(string path)
        {
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            Assert.That(asset, Is.Not.Null, path);
            return Object.Instantiate(asset);
        }

        private static Transform Find(GameObject root, string name) =>
            root.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == name);

        [Test]
        public void Banh_xep_cung_cho_banh_goc_lun_vua_phai_va_van_cham_dat()
        {
            _flat = Spawn(FlatFbx);
            _vehicle = Spawn(F4DFbx);
            foreach (var n in Wheels)
            {
                var f = Find(_flat, n + "_Flat");
                var w = Find(_vehicle, n);
                Assert.That(f, Is.Not.Null, $"thiếu {n}_Flat");
                Assert.That(Quaternion.Angle(f.rotation, Quaternion.identity), Is.LessThan(0.01f), $"{f.name} có rotation");
                Assert.That(f.position.x, Is.EqualTo(w.position.x).Within(0.002f), $"{n}: lệch ngang");
                Assert.That(f.position.z, Is.EqualTo(w.position.z).Within(0.002f), $"{n}: lệch dọc");
                var drop = w.position.y - f.position.y;
                Assert.That(drop, Is.InRange(0.04f, 0.08f), $"{n}: độ lún");
                var fb = f.GetComponent<Renderer>().bounds;
                var wb = w.GetComponent<Renderer>().bounds;
                Assert.That(fb.min.y, Is.EqualTo(wb.min.y).Within(0.005f), $"{n}: lốp xẹp phải chạm đất như bánh gốc");
                Assert.That(fb.size.x, Is.GreaterThan(wb.size.x), $"{n}: hông lốp xẹp phải phình ra");
            }
        }

        [Test]
        public void Prefab_F4D_co_FlatTyre_bat_tat_tra_banh_ve_dung_cho()
        {
            _vehicle = Spawn(F4DPrefab);
            foreach (var n in Wheels)
            {
                var w = Find(_vehicle, n);
                var ft = w.GetComponent<FlatTyre>();
                Assert.That(ft, Is.Not.Null, $"{n} chưa gắn FlatTyre");
                Assert.That(ft.FlatMesh, Is.Not.Null, $"{n} chưa có mesh xẹp");
                var mesh = w.GetComponent<MeshFilter>().sharedMesh;
                var pos = w.localPosition;

                ft.SetFlat(true);
                ft.SetFlat(true); // gọi lặp không hạ thêm
                Assert.That(w.GetComponent<MeshFilter>().sharedMesh, Is.SameAs(ft.FlatMesh));
                Assert.That(pos.y - w.localPosition.y, Is.EqualTo(ft.Drop).Within(1e-5f));

                ft.SetFlat(false);
                Assert.That(w.GetComponent<MeshFilter>().sharedMesh, Is.SameAs(mesh));
                Assert.That((w.localPosition - pos).magnitude, Is.LessThan(1e-5f));
            }
        }
    }
}
