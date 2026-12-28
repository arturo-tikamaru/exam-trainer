using System.Security.Cryptography;
using System.Text;
using ExamTrainer.Updates.Domain;
using Xunit;

namespace ExamTrainer.Tests;

public sealed class ReleaseTests : IDisposable
{
    private static readonly byte[] Manifest = Encoding.UTF8.GetBytes(
        """{"version":"1.2.0","file":"exam-trainer-1.2.0.exe.gz","sha256":"00"}"""
    );
    private readonly ECDsa key = ECDsa.Create(ECCurve.NamedCurves.nistP256);

    public void Dispose() => key.Dispose();

    [Fact]
    public void A_signed_release_is_accepted() =>
        Assert.Equal("1.2.0", Release.Verify(Manifest, Sign(Manifest), PublicKeyOf(key))?.Version);

    [Fact]
    public void A_changed_release_is_rejected()
    {
        var changed = Encoding.UTF8.GetBytes(
            Encoding.UTF8.GetString(Manifest).Replace("1.2.0", "9.9.9", StringComparison.Ordinal)
        );
        Assert.Null(Release.Verify(changed, Sign(Manifest), PublicKeyOf(key)));
        Assert.Null(Release.Verify(Manifest, [], PublicKeyOf(key)));
    }

    [Fact]
    public void A_release_signed_by_someone_else_is_rejected() =>
        Assert.Null(Release.Verify(Manifest, Sign(Manifest), Release.PublicKey));

    [Theory]
    [InlineData("1.2.1", true)]
    [InlineData("1.2.0", false)]
    [InlineData("1.1.9", false)]
    [InlineData("nueva", false)]
    public void Only_newer_versions_are_offered(string version, bool expected) =>
        Assert.Equal(expected, new Release(version, "", "").IsNewerThan(new(1, 2, 0)));

    [Fact]
    public void A_damaged_download_is_rejected()
    {
        byte[] package = [1, 2, 3];
        var hash = Convert.ToHexStringLower(SHA256.HashData(package));
        Assert.True(new Release("1.2.0", "", hash).Matches(package));
        Assert.False(new Release("1.2.0", "", hash).Matches([1, 2, 4]));
    }

    private byte[] Sign(byte[] manifest) =>
        key.SignData(manifest, HashAlgorithmName.SHA256, DSASignatureFormat.Rfc3279DerSequence);

    private static string PublicKeyOf(ECDsa key) =>
        Convert.ToBase64String(key.ExportSubjectPublicKeyInfo());
}
