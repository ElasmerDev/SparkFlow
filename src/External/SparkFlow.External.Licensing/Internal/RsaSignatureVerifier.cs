// -----------------------------------------------------------------------------
// File: RsaSignatureVerifier.cs
// Path: ./src/External/SparkFlow.External.Licensing/Internal/RsaSignatureVerifier.cs
// Summary:
//   Implements the RsaSignatureVerifier component.
//
// Responsibilities:
//   - Provide the implementation for RsaSignatureVerifier
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System.Security.Cryptography;
using System.Text;

namespace LicenseLib.Internal;

internal static class RsaSignatureVerifier
{
    public static bool Verify(string publicKeyPem, string data, string signatureBase64)
    {
        if (string.IsNullOrWhiteSpace(publicKeyPem)) return false;
        if (string.IsNullOrWhiteSpace(signatureBase64)) return false;

        byte[] signature;
        try { signature = Convert.FromBase64String(signatureBase64); }
        catch { return false; }

        using var rsa = RSA.Create();
        rsa.ImportFromPem(publicKeyPem);

        var bytes = Encoding.UTF8.GetBytes(data);
        return rsa.VerifyData(bytes, signature, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
    }
}