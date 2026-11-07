using System.Text;
using AGVS.Core;
using UnityEngine;
using UnityEngine.Networking;

namespace AGVS.Networking
{
    /// <summary>
    /// Client HTTP duy nhất gọi AGVS-Backend (giống src/api/client.ts của Web/Launcher).
    /// JSON qua JsonUtility → DTO phải là class [Serializable] với field public (không dùng property/record).
    /// Gắn access token tự động khi đã đăng nhập; lỗi → ApiException mang mã chuẩn của Backend.
    /// </summary>
    public sealed class ApiClient
    {
        private const int TimeoutSeconds = 15;
        private readonly string _baseUrl;

        public ApiClient(string baseUrl) => _baseUrl = baseUrl.TrimEnd('/');

        /// <summary>Access token hiện tại (AuthSession đặt sau khi đổi vé / refresh).</summary>
        public string AccessToken { get; set; }

        public Awaitable<TResponse> GetAsync<TResponse>(string path) => SendAsync<TResponse>("GET", path, null);

        public Awaitable<TResponse> PostAsync<TResponse>(string path, object body) =>
            SendAsync<TResponse>("POST", path, JsonUtility.ToJson(body));

        private async Awaitable<TResponse> SendAsync<TResponse>(string method, string path, string jsonBody)
        {
            using var request = new UnityWebRequest(_baseUrl + path, method)
            {
                downloadHandler = new DownloadHandlerBuffer(),
                timeout = TimeoutSeconds,
            };
            if (jsonBody != null)
            {
                request.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(jsonBody));
                request.SetRequestHeader("Content-Type", "application/json");
            }

            if (!string.IsNullOrEmpty(AccessToken)) request.SetRequestHeader("Authorization", "Bearer " + AccessToken);

            await request.SendWebRequest();

            var text = request.downloadHandler.text;
            if (request.result == UnityWebRequest.Result.Success)
            {
                return string.IsNullOrEmpty(text) ? default : JsonUtility.FromJson<TResponse>(text);
            }

            var error = ApiError.TryParse(text) ?? new ApiError
            {
                code = ApiErrorCodes.Network,
                message = $"Không kết nối được máy chủ ({request.error})",
            };
            AgvsLog.Warn("Net", $"{method} {path} → {request.responseCode} {error.code}");
            throw new ApiException(request.responseCode, error);
        }
    }
}
