using System.Security.Cryptography;
using System.Text;
using Crevya.Application.Common.Interfaces;

namespace Crevya.Infrastructure.Authentication;

public class HashService : IHashService
{
    public string Hash(string input)
    {
        if (string.IsNullOrEmpty(input)) return string.Empty;

        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }

    public bool Verify(string input, string hash)
    {
        if (string.IsNullOrEmpty(input) || string.IsNullOrEmpty(hash)) return false;

        return string.Equals(Hash(input), hash, StringComparison.OrdinalIgnoreCase);
    }
}