using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
namespace MHub;
public static class VaultArchive
{
    const int Iterations = 600000;
    const int Limit = 16 * 1024 * 1024;
    static readonly byte[] Header = Encoding.ASCII.GetBytes("MHUBV001");
    public static void Export(Stream destination, byte[] payload, string password)
    {
        if (password.Length < 12 || payload.Length > Limit) throw new ArgumentException("Password or payload size invalid.");
        byte[] salt = RandomNumberGenerator.GetBytes(16), nonce = RandomNumberGenerator.GetBytes(12), tag = new byte[16], ciphertext = new byte[payload.Length];
        byte[] key = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, 32);
        try {
            using var aes = new AesGcm(key, 16);
            aes.Encrypt(nonce, payload, ciphertext, tag, Header);
            using var zip = new ZipArchive(destination, ZipArchiveMode.Create, true);
            using var entry = zip.CreateEntry("vault.bin", CompressionLevel.NoCompression).Open();
            entry.Write(Header); entry.Write(salt); entry.Write(nonce); entry.Write(tag); entry.Write(ciphertext);
        } finally { CryptographicOperations.ZeroMemory(key); }
    }
    public static byte[] Import(Stream source, string password)
    {
        using var zip = new ZipArchive(source, ZipArchiveMode.Read, true);
        if (zip.Entries.Count != 1 || zip.Entries[0].FullName != "vault.bin") throw new InvalidDataException("Invalid vault archive.");
        var entry = zip.Entries[0];
        if (entry.Length < 52 || entry.Length > Limit + 52) throw new InvalidDataException("Invalid vault size.");
        byte[] bytes = new byte[(int)entry.Length];
        using (var stream = entry.Open()) stream.ReadExactly(bytes);
        if (!bytes.AsSpan(0,8).SequenceEqual(Header)) throw new InvalidDataException("Unsupported vault version.");
        byte[] key = Rfc2898DeriveBytes.Pbkdf2(password, bytes.AsSpan(8,16), Iterations, HashAlgorithmName.SHA256, 32);
        byte[] plain = new byte[bytes.Length-52];
        try {
            using var aes = new AesGcm(key,16);
            aes.Decrypt(bytes.AsSpan(24,12), bytes.AsSpan(52), bytes.AsSpan(36,16), plain, Header);
            return plain;
        } catch { CryptographicOperations.ZeroMemory(plain); throw; }
        finally { CryptographicOperations.ZeroMemory(key); }
    }
}
