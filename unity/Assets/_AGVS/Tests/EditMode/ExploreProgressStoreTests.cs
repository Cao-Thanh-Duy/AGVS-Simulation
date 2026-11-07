using AGVS.Training;
using NUnit.Framework;

namespace AGVS.Tests
{
    public class ExploreProgressStoreTests
    {
        [Test]
        public void Chuoi_luu_bo_trung_va_xep_theo_chu()
        {
            Assert.That(ExploreProgressStore.Serialize(new[] { "vo_lang", "can_so", "vo_lang", " ", null }), Is.EqualTo("can_so,vo_lang"));
        }

        [Test]
        public void Doc_lai_dung_tap_id_da_luu()
        {
            var ids = ExploreProgressStore.Parse("can_so,vo_lang,,can_so");
            Assert.That(ids, Is.EquivalentTo(new[] { "can_so", "vo_lang" }));
            Assert.That(ExploreProgressStore.Parse(null), Is.Empty);
        }

        [Test]
        public void Khoi_phuc_bo_qua_id_khong_con_trong_canh()
        {
            var saved = new ExploreProgress();
            saved.Register("vo_lang", PartZone.Cabin);
            saved.Register("can_so", PartZone.Cabin);
            saved.MarkDiscovered("vo_lang");
            var restored = new ExploreProgress();
            restored.Register("vo_lang", PartZone.Cabin);
            foreach (var id in ExploreProgressStore.Parse(ExploreProgressStore.Serialize(saved.DiscoveredIds) + ",bo_phan_cu"))
                restored.MarkDiscovered(id);
            Assert.That(restored.DiscoveredCount, Is.EqualTo(1));
            Assert.That(restored.IsDiscovered("vo_lang"));
        }
    }
}
