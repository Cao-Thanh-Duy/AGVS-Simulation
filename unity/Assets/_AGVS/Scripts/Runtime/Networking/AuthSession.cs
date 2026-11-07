using System;
using AGVS.Core;
using UnityEngine;

namespace AGVS.Networking
{
    /// <summary>
    /// Phiên đăng nhập của học viên trong Unity. Học viên KHÔNG đăng nhập lại trong Unity:
    /// Launcher xin vé dùng một lần → mở Unity kèm --launch-ticket → Unity đổi vé lấy token.
    /// ⚠ Endpoint /auth/exchange-ticket chưa có ở Backend (task sau, xem AGVS-Backend/PROGRESS.md).
    /// </summary>
    public sealed class AuthSession
    {
        private readonly ApiClient _api;

        public AuthSession(ApiClient api) => _api = api;

        public UserProfile User { get; private set; }
        public bool IsSignedIn => User != null;

        public async Awaitable ExchangeTicketAsync(string ticket)
        {
            if (string.IsNullOrEmpty(ticket)) throw new ArgumentException("Thiếu vé đăng nhập", nameof(ticket));
            var res = await _api.PostAsync<TokenResponse>("/auth/exchange-ticket", new ExchangeTicketRequest { ticket = ticket });
            _api.AccessToken = res.accessToken;
            User = res.user;
            AgvsLog.Info("Auth", $"Đã đăng nhập: {User.username} ({User.role}, lớp {User.classCode})");
        }
    }

    [Serializable]
    public sealed class ExchangeTicketRequest
    {
        public string ticket;
    }

    /// <summary>Khớp TokenResponse của Backend (POST /auth/login, /auth/refresh).</summary>
    [Serializable]
    public sealed class TokenResponse
    {
        public string accessToken;
        public int expiresIn;
        public string refreshToken;
        public UserProfile user;
    }

    /// <summary>Khớp UserProfileDto của Backend.</summary>
    [Serializable]
    public sealed class UserProfile
    {
        public string id;
        public string username;
        public string fullName;
        public string role;
        public string classCode;
        public string className;
    }
}
