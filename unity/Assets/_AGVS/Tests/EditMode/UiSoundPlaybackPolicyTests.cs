using AGVS.UI;
using NUnit.Framework;

namespace AGVS.Tests
{
    public sealed class UiSoundPlaybackPolicyTests
    {
        [TestCase(UiSound.Click)] [TestCase(UiSound.Hover)] [TestCase(UiSound.CardOpen)]
        public void Hai_lan_Play_trong_20ms_chi_nhan_mot(UiSound sound)
        {
            var policy = new UiSoundPlaybackPolicy();
            Assert.That(policy.Queue(sound, 100), Is.True);
            Assert.That(policy.TryTake(out var first), Is.True);
            policy.MarkPlayed(first, 100);
            Assert.That(policy.Queue(sound, 100.020), Is.False);
            Assert.That(policy.TryTake(out _), Is.False);
            var boundary = 100 + UiSoundPlaybackPolicy.Cooldown(sound);
            Assert.That(policy.Queue(sound, boundary - .000001), Is.False);
            Assert.That(policy.Queue(sound, boundary), Is.True);
            Assert.That(policy.TryTake(out var next), Is.True);
            Assert.That(next, Is.EqualTo(sound));
        }

        [Test]
        public void Chon_bo_phan_mo_the_va_hoan_thanh_chi_phat_cue_chinh()
        {
            var policy = new UiSoundPlaybackPolicy();
            foreach (var sound in new[] { UiSound.Click, UiSound.CardOpen, UiSound.ToastInfo })
                policy.Queue(sound, 1);
            Assert.That(policy.TryTake(out var cue), Is.True);
            Assert.That(cue, Is.EqualTo(UiSound.ToastInfo));
            Assert.That(policy.TryTake(out _), Is.False);
            policy.Queue(UiSound.Complete, 2); policy.Queue(UiSound.CardOpen, 2); policy.Queue(UiSound.Click, 2);
            Assert.That(policy.TryTake(out cue), Is.True);
            Assert.That(cue, Is.EqualTo(UiSound.Complete));
        }

        [Test]
        public void Cue_bi_chan_khong_day_lui_cooldown_va_khong_chan_su_kien_khac()
        {
            var policy = new UiSoundPlaybackPolicy();
            policy.MarkPlayed(UiSound.Click, 1);
            Assert.That(policy.Queue(UiSound.Click, 1.02), Is.False);
            Assert.That(policy.Queue(UiSound.CardOpen, 1.02), Is.True);
            policy.ClearPending();
            Assert.That(policy.TryTake(out _), Is.False);
            Assert.That(policy.Queue(UiSound.Click, 1.04), Is.True);
        }
    }
}
