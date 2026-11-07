using System;
using UnityEngine;

namespace AGVS.Networking
{
    /// <summary>Lỗi chuẩn của AGVS-Backend: { code, message, details[] } — giống Web/Launcher đang đọc.</summary>
    [Serializable]
    public sealed class ApiError
    {
        public string code;
        public string message;
        public ApiErrorDetail[] details = Array.Empty<ApiErrorDetail>();

        /// <summary>Đọc body lỗi; body rỗng/không đúng khuôn → null (lỗi mạng, proxy…).</summary>
        public static ApiError TryParse(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) return null;
            try
            {
                var error = JsonUtility.FromJson<ApiError>(json);
                return string.IsNullOrEmpty(error?.code) ? null : error;
            }
            catch (ArgumentException)
            {
                return null;
            }
        }
    }

    [Serializable]
    public sealed class ApiErrorDetail
    {
        public string field;
        public string message;
    }

    /// <summary>Mã lỗi Backend hay gặp ở Unity (đủ danh sách: AGVS-Backend/AGENTS.md §6).</summary>
    public static class ApiErrorCodes
    {
        public const string Network = "NETWORK_ERROR"; // mã phía client: không gọi được máy chủ
        public const string AuthRequired = "AUTH_REQUIRED";
        public const string AuthRefreshInvalid = "AUTH_REFRESH_INVALID";
        public const string ValidationFailed = "VALIDATION_FAILED";
        public const string NotFound = "NOT_FOUND";
    }

    public sealed class ApiException : Exception
    {
        public ApiException(long status, ApiError error)
            : base($"{error.code}: {error.message}")
        {
            Status = status;
            Error = error;
        }

        public long Status { get; }
        public ApiError Error { get; }
        public string Code => Error.code;
    }
}
