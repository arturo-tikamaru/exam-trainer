using System.Security.Cryptography;
using System.Text.Json;

namespace ExamTrainer.Updates.Domain;

public sealed record Release(string Version, string File, string Sha256)
{
    public const string PublicKey =
        "MFkwEwYHKoZIzj0CAQYIKoZIzj0DAQcDQgAEV6d244Rrdf9Y98WK2II4OocuBMm4I4cHMJS+NeezV3LxLVFGtryHHJbaY2QfCXoER06mMMN/28UGhL3xQgFM/w==";

    public static Release? Verify(byte[] manifest, byte[] signature, string publicKey)
    {
        using var key = ECDsa.Create();
        key.ImportSubjectPublicKeyInfo(Convert.FromBase64String(publicKey), out _);
        var isSigned = key.VerifyData(
            manifest,
            signature,
            HashAlgorithmName.SHA256,
            DSASignatureFormat.Rfc3279DerSequence
        );
        return isSigned ? JsonSerializer.Deserialize(manifest, JsonContext.Default.Release) : null;
    }

    public bool IsNewerThan(Version current) =>
        System.Version.TryParse(Version, out var version) && version > current;

    public bool Matches(byte[] package) =>
        Convert.ToHexStringLower(SHA256.HashData(package)) == Sha256;
}

public sealed record ReleaseView(string Version, string? Next, bool IsChecked);
