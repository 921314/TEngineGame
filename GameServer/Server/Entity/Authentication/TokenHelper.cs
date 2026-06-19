using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace Fantasy;

public static class TokenHelper
{
    private const string Secret = "TE_CQ_Mir2_Dev_Secret_Key_Change_In_Production_2026";
    private static readonly SymmetricSecurityKey SigningKey = new(Encoding.UTF8.GetBytes(Secret));
    private static readonly SigningCredentials Credentials = new(SigningKey, SecurityAlgorithms.HmacSha256);

    public static string CreateToken(long accountId, string userName, TimeSpan? lifetime = null)
    {
        var expires = DateTime.UtcNow.Add(lifetime ?? TimeSpan.FromHours(24));
        var claims = new[]
        {
            new Claim("accountId", accountId.ToString()),
            new Claim(ClaimTypes.Name, userName),
        };
        var token = new JwtSecurityToken(
            issuer: "TE_CQ",
            audience: "TE_CQ_Client",
            claims: claims,
            expires: expires,
            signingCredentials: Credentials);
        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public static bool TryValidateToken(string token, out long accountId, out string userName)
    {
        accountId = 0;
        userName = string.Empty;
        if (string.IsNullOrWhiteSpace(token))
        {
            return false;
        }

        try
        {
            var handler = new JwtSecurityTokenHandler();
            var principal = handler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = "TE_CQ",
                ValidateAudience = true,
                ValidAudience = "TE_CQ_Client",
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = SigningKey,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.FromMinutes(1),
            }, out _);

            var accountClaim = principal.FindFirst("accountId")?.Value;
            userName = principal.FindFirst(ClaimTypes.Name)?.Value ?? string.Empty;
            return long.TryParse(accountClaim, out accountId) && accountId > 0;
        }
        catch
        {
            return false;
        }
    }

    public static string HashPassword(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 10000, HashAlgorithmName.SHA256, 32);
        return $"{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hash)}";
    }

    public static bool VerifyPassword(string password, string stored)
    {
        if (string.IsNullOrEmpty(stored) || !stored.Contains(':'))
        {
            return password == stored;
        }

        var parts = stored.Split(':', 2);
        var salt = Convert.FromBase64String(parts[0]);
        var expected = Convert.FromBase64String(parts[1]);
        var actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, 10000, HashAlgorithmName.SHA256, 32);
        return CryptographicOperations.FixedTimeEquals(expected, actual);
    }
}
