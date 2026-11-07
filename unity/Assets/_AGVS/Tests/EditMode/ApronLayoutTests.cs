using System.Collections.Generic;
using AGVS.Scenarios.Apron;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace AGVS.Tests
{
    /// <summary>Bản đồ sân đỗ (MAP-01): hình học mặt bằng, dữ liệu bố cục TSN, luật vùng chồng nhau.</summary>
    public class ApronLayoutTests
    {
        private const string LayoutPath = "Assets/_AGVS/ScriptableObjects/Config/Apron/AL_TSN_T1.asset";
        private readonly List<GameObject> _created = new();

        [TearDown]
        public void TearDown()
        {
            foreach (var go in _created) Object.DestroyImmediate(go);
            _created.Clear();
        }

        [Test]
        public void Diem_trong_da_giac_lom_tinh_dung()
        {
            // chữ L
            var l = new List<Vector2> { new(0, 0), new(0, 10), new(4, 10), new(4, 4), new(10, 4), new(10, 0) };
            Assert.That(ApronGeometry.Contains(l, new Vector2(2, 8)), Is.True);
            Assert.That(ApronGeometry.Contains(l, new Vector2(8, 2)), Is.True);
            Assert.That(ApronGeometry.Contains(l, new Vector2(8, 8)), Is.False);
        }

        [Test]
        public void Era_bao_tron_tau_bay_va_diem_cho_cach_mui_7_5_m()
        {
            var stand = new StandDef { nose = new Vector2(100, 300), headingDeg = 0 };
            var spec = new AircraftSpec();
            var era = ApronGeometry.EraOf(stand, spec);
            Assert.That(ApronGeometry.Contains(era, new Vector2(100 + spec.wingspan * 0.5f, 300 - spec.length * 0.5f)), Is.True, "mút cánh nằm trong ERA");
            Assert.That(ApronGeometry.Contains(era, new Vector2(100, 300 - spec.length + 0.5f)), Is.True, "đuôi nằm trong ERA");
            var wait = ApronGeometry.WaitPointOf(stand, 7.5f);
            Assert.That(Vector2.Distance(wait, stand.nose), Is.EqualTo(7.5f).Within(1e-4f));
            Assert.That(ApronGeometry.Contains(era, wait), Is.False, "điểm chờ nằm ngoài ERA");
        }

        [Test]
        public void Dai_duong_giu_dung_be_rong_o_doan_thang()
        {
            var left = new List<Vector2>();
            var right = new List<Vector2>();
            ApronGeometry.Ribbon(new List<Vector2> { new(0, 0), new(100, 0) }, 12f, left, right);
            Assert.That(Vector2.Distance(left[0], right[0]), Is.EqualTo(12f).Within(1e-3f));
            Assert.That(Vector2.Distance(left[1], right[1]), Is.EqualTo(12f).Within(1e-3f));
        }

        [Test]
        public void Bo_cuc_TSN_hop_le_va_khong_chong_lan()
        {
            var layout = AssetDatabase.LoadAssetAtPath<ApronLayout>(LayoutPath);
            Assert.That(layout, Is.Not.Null, "chạy AGVS ▸ Map ▸ Dựng sân đỗ TSN để tạo asset");
            Assert.That(layout.Validate(), Is.Empty);
            Assert.That(layout.stands.Count, Is.GreaterThanOrEqualTo(6));
            Assert.That(layout.layoutVersion, Is.GreaterThanOrEqualTo(2), "asset đã được nâng cấp cho MAP-03");
            Assert.That(layout.parkingRows.Count, Is.GreaterThanOrEqualTo(1), "bãi GSE có dãy ô đỗ");
            // điểm xuất phát ở bãi GSE nằm trong vùng bãi
            var gse = layout.areas.Find(a => a.kind == AreaKind.GsePark);
            foreach (var p in layout.points)
                if (p.id.StartsWith("SP-GSE")) Assert.That(ApronGeometry.Contains(gse.polygon, p.position), Is.True, $"{p.id} nằm ngoài bãi GSE");
            var spec = layout.Spec("A320");
            // các ERA kề nhau không được chồng lên nhau (stand quá sát → cánh chạm cánh)
            for (var i = 0; i < layout.stands.Count; i++)
            for (var j = i + 1; j < layout.stands.Count; j++)
            {
                var a = layout.stands[i];
                var b = layout.stands[j];
                var gap = Mathf.Abs(a.nose.x - b.nose.x);
                if (Mathf.Abs(a.nose.y - b.nose.y) < 1f) Assert.That(gap, Is.GreaterThanOrEqualTo(spec.wingspan + 4.5f), $"stand {a.id}–{b.id} quá sát");
            }
            // đuôi tàu bay không lấn vào đường công vụ
            var svc = layout.roads.Find(r => r.kind == RoadKind.ServiceRoad);
            foreach (var s in layout.stands)
            {
                var tail = s.nose - ApronGeometry.Forward(s.headingDeg) * spec.length;
                Assert.That(ApronGeometry.DistanceToPolyline(svc.points, tail), Is.GreaterThan(svc.width * 0.5f + 2f), $"đuôi tàu stand {s.id} lấn đường công vụ");
            }
        }

        [Test]
        public void Bien_bao_TSN_du_bo_va_dat_ngoai_mat_duong_xe_chay()
        {
            var layout = AssetDatabase.LoadAssetAtPath<ApronLayout>(LayoutPath);
            Assert.That(layout.layoutVersion, Is.GreaterThanOrEqualTo(3), "asset đã được nâng cấp cho MAP-04");
            // mỗi stand có biển số (cột + tường)
            foreach (var s in layout.stands)
                Assert.That(layout.signs.FindAll(x => x.kind == SignKind.StandNumber && x.value == s.id).Count, Is.EqualTo(2), $"stand {s.id} thiếu biển số");
            foreach (var kind in new[] { SignKind.Stop, SignKind.GiveWay, SignKind.JetBlast, SignKind.Restricted, SignKind.SafetyZone, SignKind.DirGse, SignKind.DirBaggage, SignKind.DirExit })
                Assert.That(layout.signs.Exists(x => x.kind == kind), Is.True, $"thiếu biển {kind}");
            foreach (var v in new[] { "5", "10", "20", "25" })
                Assert.That(layout.signs.Exists(x => x.kind == SignKind.Speed && x.value == v), Is.True, $"thiếu biển {v} km/h");
            // cột biển không đứng trên mặt đường công vụ (chỉ biển có cột; biển gắn tường bỏ qua)
            foreach (var road in layout.roads)
            {
                if (road.kind != RoadKind.ServiceRoad && road.kind != RoadKind.Connector) continue;
                foreach (var sg in layout.signs)
                    if (sg.wallHeight <= 0f)
                        Assert.That(ApronGeometry.DistanceToPolyline(road.points, sg.position), Is.GreaterThan(road.width * 0.5f + 0.3f), $"biển {sg.id} nằm trên đường {road.id}");
            }
        }

        [Test]
        public void Muc_chat_luong_Low_nhe_hon_High_va_nhom_do_vat_thua_theo_mat_do()
        {
            var low = ApronQuality.PresetOf(ApronQualityLevel.Low);
            var med = ApronQuality.PresetOf(ApronQualityLevel.Medium);
            var high = ApronQuality.PresetOf(ApronQualityLevel.High);
            Assert.That(low.cascades, Is.LessThan(med.cascades));
            Assert.That(med.cascades, Is.LessThan(high.cascades));
            Assert.That(low.shadowDistance, Is.LessThan(high.shadowDistance));
            Assert.That(low.lodBias, Is.LessThan(high.lodBias));
            Assert.That(low.density, Is.LessThan(high.density));
            Assert.That(high.cascades, Is.InRange(2, 3), "issue MAP-07: 2–3 cascade");

            var group = new GameObject("DensityTest");
            _created.Add(group);
            var comp = group.AddComponent<ApronDensityGroup>();
            for (var i = 0; i < 10; i++) new GameObject($"c{i}").transform.SetParent(group.transform);
            comp.Apply(0.4f);
            var active = 0;
            foreach (Transform c in group.transform) if (c.gameObject.activeSelf) active++;
            Assert.That(active, Is.EqualTo(4));
            comp.Apply(1f);
            foreach (Transform c in group.transform) Assert.That(c.gameObject.activeSelf, Is.True);
        }

        [Test]
        public void Xe_nen_va_chi_tiet_mat_dat_o_ngoai_mat_duong_va_hop_le()
        {
            var layout = AssetDatabase.LoadAssetAtPath<ApronLayout>(LayoutPath);
            Assert.That(layout.layoutVersion, Is.GreaterThanOrEqualTo(4), "asset đã được nâng cấp cho MAP-02/04 phần 2");
            Assert.That(layout.serviceVehicles.Count, Is.GreaterThanOrEqualTo(10));
            foreach (var kind in System.Enum.GetValues(typeof(ServiceVehicleKind)))
                Assert.That(layout.serviceVehicles.Exists(v => v.kind.Equals(kind)), Is.True, $"thiếu xe nền {kind}");
            // xe nền đỗ ngoài đường công vụ / đường lăn (không chặn lối kịch bản)
            foreach (var road in layout.roads)
            {
                if (road.kind == RoadKind.Runway) continue;
                foreach (var v in layout.serviceVehicles)
                    Assert.That(ApronGeometry.DistanceToPolyline(road.points, v.position), Is.GreaterThan(road.width * 0.5f + 0.5f), $"xe {v.id} nằm trên đường {road.id}");
            }
        }

        private ApronZone Zone(string id, ZoneKind kind, List<Vector2> poly, float speed)
        {
            var go = new GameObject(id);
            _created.Add(go);
            var z = go.AddComponent<ApronZone>();
            z.Setup(id, kind, poly, speed, VehicleMask.All, null);
            return z;
        }

        [Test]
        public void Vung_cu_the_thang_vung_chung_va_cho_cat_cho_phep_di_qua()
        {
            var apron = Zone("apron", ZoneKind.Apron, Rect(0, 0, 100, 100), 5f);
            var road = Zone("road", ZoneKind.ServiceRoad, Rect(40, 0, 50, 100), 20f);
            var taxi = Zone("taxi", ZoneKind.Taxilane, Rect(0, 40, 100, 60), 0f);
            var go = new GameObject("map");
            _created.Add(go);
            var map = go.AddComponent<ApronMap>();
            map.Setup(null, new List<ApronZone> { apron, road, taxi }, new List<ApronMarker>(), new List<ApronRoute>());

            Assert.That(map.SpeedLimitAt(new Vector3(45, 0, 20), VehicleMask.F4D), Is.EqualTo(20f), "trên đường công vụ");
            Assert.That(map.SpeedLimitAt(new Vector3(10, 0, 20), VehicleMask.F4D), Is.EqualTo(5f), "nền bê tông");
            Assert.That(map.SpeedLimitAt(new Vector3(10, 0, 50), VehicleMask.F4D), Is.EqualTo(0f), "đường lăn cấm");
            Assert.That(map.SpeedLimitAt(new Vector3(45, 0, 50), VehicleMask.F4D), Is.EqualTo(20f), "chỗ cắt: đường nối thắng đường lăn");
            Assert.That(map.SpeedLimitAt(new Vector3(500, 0, 500), VehicleMask.F4D), Is.EqualTo(0f), "ngoài mọi vùng");
        }

        [Test]
        public void Thoi_tiet_dat_do_uot_toan_cuc_cho_mat_duong()
        {
            var go = new GameObject("weather");
            _created.Add(go);
            var w = go.AddComponent<ApronWeather>();
            w.Set(0.8f, 0.5f, true);
            Assert.That(Shader.GetGlobalFloat("_AGVS_Wetness"), Is.EqualTo(0.8f).Within(1e-4f));
            Assert.That(Shader.GetGlobalFloat("_AGVS_Puddles"), Is.EqualTo(0.5f).Within(1e-4f));
            w.Set(2f, -1f, true);
            Assert.That(Shader.GetGlobalFloat("_AGVS_Wetness"), Is.EqualTo(1f), "kẹp về 0..1");
            Assert.That(Shader.GetGlobalFloat("_AGVS_Puddles"), Is.EqualTo(0f));
        }

        private static List<Vector2> Rect(float x0, float z0, float x1, float z1) =>
            new() { new(x0, z0), new(x0, z1), new(x1, z1), new(x1, z0) };
    }
}
