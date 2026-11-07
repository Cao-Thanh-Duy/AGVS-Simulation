using AGVS.Networking;
using NUnit.Framework;

namespace AGVS.Tests
{
    public class ApiErrorTests
    {
        [Test]
        public void Doc_loi_chuan_cua_Backend()
        {
            const string json = "{\"code\":\"VALIDATION_FAILED\",\"message\":\"Dữ liệu không hợp lệ\"," +
                                "\"details\":[{\"field\":\"username\",\"message\":\"Nhập tên đăng nhập\"}]}";

            var error = ApiError.TryParse(json);

            Assert.That(error, Is.Not.Null);
            Assert.That(error.code, Is.EqualTo(ApiErrorCodes.ValidationFailed));
            Assert.That(error.details, Has.Length.EqualTo(1));
            Assert.That(error.details[0].field, Is.EqualTo("username"));
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("<html>502 Bad Gateway</html>")]
        [TestCase("{\"title\":\"không phải lỗi AGVS\"}")]
        public void Body_khong_dung_khuon_tra_null(string body)
        {
            Assert.That(ApiError.TryParse(body), Is.Null);
        }
    }
}
