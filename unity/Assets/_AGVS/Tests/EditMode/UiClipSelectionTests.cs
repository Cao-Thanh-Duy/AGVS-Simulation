using AGVS.UI;
using NUnit.Framework;
using UnityEngine;

namespace AGVS.Tests
{
    public sealed class UiClipSelectionTests
    {
        private AudioClip _a, _b, _c;
        [SetUp] public void CreateClips()
        {
            _a = AudioClip.Create("A", 64, 1, 16000, false);
            _b = AudioClip.Create("B", 64, 1, 16000, false);
            _c = AudioClip.Create("C", 64, 1, 16000, false);
        }
        [TearDown] public void Clean()
        { Object.DestroyImmediate(_a); Object.DestroyImmediate(_b); Object.DestroyImmediate(_c); }

        [Test]
        public void Co_dinh_giu_du_list_va_khong_doi_am_khi_dao_thu_tu()
        {
            var cue = new UiSoundSet.Cue(UiSound.Click, new[] { _a, _b, _c }, .42f, .02f);
            cue.SetPlayback(UiClipPlayback.Fixed, _b);
            for (var i = 0; i < 20; i++) Assert.That(cue.SelectClip(_b), Is.SameAs(_b));
            cue.UpdateClips(new[] { _c, _a, _b });
            Assert.That(cue.SelectClip(_c), Is.SameAs(_b));
            Assert.That(cue.Clips, Has.Length.EqualTo(3));
            Assert.That(cue.Playback, Is.EqualTo(UiClipPlayback.Fixed));
            Assert.That(cue.Volume, Is.EqualTo(.42f)); Assert.That(cue.PitchVariation, Is.EqualTo(.02f));
        }
        [Test]
        public void Ngau_nhien_bo_qua_o_rong_va_khong_lap_am_vua_phat()
        {
            var cue = new UiSoundSet.Cue(UiSound.Click, new[] { _a, null, _a, _b }, .4f, 0);
            Assert.That(cue.Playback, Is.EqualTo(UiClipPlayback.Random));
            for (var i = 0; i < 20; i++)
            {
                Assert.That(cue.SelectClip(_a), Is.SameAs(_b));
                Assert.That(cue.SelectClip(_b), Is.SameAs(_a));
            }
        }
        [Test]
        public void Am_co_dinh_bi_go_thi_dung_am_hop_le_dau_tien()
        {
            var cue = new UiSoundSet.Cue(UiSound.Click, new[] { _c, _a }, .4f, 0);
            cue.SetPlayback(UiClipPlayback.Fixed, _b);
            Assert.That(cue.SelectClip(_c), Is.SameAs(_c));
            cue.UpdateClips(new AudioClip[] { null }); Assert.That(cue.SelectClip(null), Is.Null);
        }
        [Test]
        public void Mot_am_hop_le_van_phat_duoc_o_che_do_ngau_nhien()
        {
            var cue = new UiSoundSet.Cue(UiSound.Click, new[] { null, _b, _b }, .4f, 0);
            Assert.That(cue.SelectClip(_b), Is.SameAs(_b));
            cue.UpdateClips(null); Assert.That(cue.SelectClip(null), Is.Null);
        }
    }
}
