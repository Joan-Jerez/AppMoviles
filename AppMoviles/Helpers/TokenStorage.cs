using System;

namespace AppMoviles.Helpers
{
    public static class TokenStorage
    {
        private const string TokenKey = "auth_token";
        private const string RefreshTokenKey = "auth_refresh_token";

        public static void SaveToken(string token)
        {
            Preferences.Set(TokenKey, token);
        }

        public static string GetToken()
        {
            return Preferences.Get(TokenKey, string.Empty);
        }

        public static void SaveRefreshToken(string refreshToken)
        {
            Preferences.Set(RefreshTokenKey, refreshToken);
        }

        public static string GetRefreshToken()
        {
            return Preferences.Get(RefreshTokenKey, string.Empty);
        }

        public static void Clear()
        {
            Preferences.Remove(TokenKey);
            Preferences.Remove(RefreshTokenKey);
        }
    }
}