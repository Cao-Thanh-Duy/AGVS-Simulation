using AGVS.Core;
using NUnit.Framework;

namespace AGVS.Tests
{
    public class LaunchArgsTests
    {
        [Test]
        public void Doc_du_tham_so_dang_key_bang_value()
        {
            var args = LaunchArgs.Parse(new[]
            {
                "AGVS.exe", "--launch-ticket=abc123", "--api=http://localhost:5000/api/v1/", "--exercise=ex-01", "--lang=vi",
            });

            Assert.That(args.HasTicket, Is.True);
            Assert.That(args.LaunchTicket, Is.EqualTo("abc123"));
            Assert.That(args.ApiBaseUrl, Is.EqualTo("http://localhost:5000/api/v1"), "bỏ dấu / cuối");
            Assert.That(args.ExerciseId, Is.EqualTo("ex-01"));
        }

        [Test]
        public void Doc_tham_so_dang_key_cach_value_va_bo_qua_tham_so_cua_Unity()
        {
            var args = LaunchArgs.Parse(new[] { "AGVS.exe", "-batchmode", "--exercise", "ex-02", "-logFile", "x.log" });

            Assert.That(args.ExerciseId, Is.EqualTo("ex-02"));
            Assert.That(args.HasTicket, Is.False);
        }

        [Test]
        public void Khong_co_tham_so_la_che_do_dev()
        {
            var args = LaunchArgs.Parse(new[] { "AGVS.exe" });

            Assert.That(args.HasTicket, Is.False);
            Assert.That(args.ApiBaseUrl, Is.Null);
            Assert.That(args.Language, Is.EqualTo("vi"));
        }

        [Test]
        public void ToString_che_ve_dang_nhap()
        {
            var args = LaunchArgs.Parse(new[] { "--launch-ticket=bi-mat" });

            Assert.That(args.ToString(), Does.Not.Contain("bi-mat"));
        }
    }
}
