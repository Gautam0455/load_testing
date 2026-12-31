using System;
using System.Configuration;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;

namespace CoreOps.Api.Infrastructure
{
    public class TokenPayload
    {
        [JsonProperty("sub")]
        public int UserId { get; set; }

        [JsonProperty("jti")]
        public string Jti { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("name")]
        public string FullName { get; set; }

        [JsonProperty("role")]
        public string Role { get; set; }

        [JsonProperty("iss")]
        public string Issuer { get; set; }

        [JsonProperty("iat")]
        public long IssuedAt { get; set; }

        [JsonProperty("exp")]
        public long ExpiresAt { get; set; }
    }

    public static class TokenService
    {
        private static string Secret =>
            ConfigurationManager.AppSettings["JwtSecret"] ?? "CoreOps_Dev_SuperSecret_Key_2026_Change_In_Production!";

        private static string Issuer =>
            ConfigurationManager.AppSettings["JwtIssuer"] ?? "Webosphere.Api";

        private static int ExpiryMinutes
        {
            get
            {
                return int.TryParse(ConfigurationManager.AppSettings["JwtExpiryMinutes"], out var mins) && mins > 0
                    ? mins
                    : 480;
            }
        }

        public static (string Token, string Jti, DateTime ExpiresAtUtc) GenerateToken(int userId, string email, string fullName, string role)
        {
            var now = DateTime.UtcNow;
            var expires = now.AddMinutes(ExpiryMinutes);
            var jti = Guid.NewGuid().ToString("N");

            var headerJson = JsonConvert.SerializeObject(new { alg = "HS256", typ = "JWT" });
            var payload = new TokenPayload
            {
                UserId = userId,
                Jti = jti,
                Email = email,
                FullName = fullName,
                Role = role,
                Issuer = Issuer,
                IssuedAt = ToUnixTime(now),
                ExpiresAt = ToUnixTime(expires)
            };
            var payloadJson = JsonConvert.SerializeObject(payload);

            var headerEncoded = Base64UrlEncode(Encoding.UTF8.GetBytes(headerJson));
            var payloadEncoded = Base64UrlEncode(Encoding.UTF8.GetBytes(payloadJson));
            var unsignedToken = $"{headerEncoded}.{payloadEncoded}";
            var signature = ComputeSignature(unsignedToken);

            return ($"{unsignedToken}.{signature}", jti, expires);
        }

        public static TokenPayload ValidateToken(string token)
        {
            if (string.IsNullOrWhiteSpace(token)) return null;

            var parts = token.Split('.');
            if (parts.Length != 3) return null;

            var unsignedToken = $"{parts[0]}.{parts[1]}";
            var expectedSig = ComputeSignature(unsignedToken);
            if (!FixedTimeEquals(parts[2], expectedSig)) return null;

            try
            {
                var payloadBytes = Base64UrlDecode(parts[1]);
                var payloadJson = Encoding.UTF8.GetString(payloadBytes);
                var payload = JsonConvert.DeserializeObject<TokenPayload>(payloadJson);
                if (payload == null) return null;
                if (payload.ExpiresAt < ToUnixTime(DateTime.UtcNow)) return null;
                if (!string.Equals(payload.Issuer, Issuer, StringComparison.Ordinal)) return null;
                return payload;
            }
            catch
            {
                return null;
            }
        }

        private static string ComputeSignature(string data)
        {
            using (var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(Secret)))
            {
                var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
                return Base64UrlEncode(hash);
            }
        }

        private static string Base64UrlEncode(byte[] bytes)
        {
            return Convert.ToBase64String(bytes)
                .TrimEnd('=')
                .Replace('+', '-')
                .Replace('/', '_');
        }

        private static byte[] Base64UrlDecode(string input)
        {
            var padded = input.Replace('-', '+').Replace('_', '/');
            switch (padded.Length % 4)
            {
                case 2: padded += "=="; break;
                case 3: padded += "="; break;
            }
            return Convert.FromBase64String(padded);
        }

        private static long ToUnixTime(DateTime utc)
        {
            return (long)(utc - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalSeconds;
        }

        private static bool FixedTimeEquals(string a, string b)
        {
            if (a.Length != b.Length) return false;
            var diff = 0;
            for (var i = 0; i < a.Length; i++)
                diff |= a[i] ^ b[i];
            return diff == 0;
        }
    }
}
