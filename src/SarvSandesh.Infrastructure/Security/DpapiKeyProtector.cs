using System.Runtime.Versioning;
using System.Security.Cryptography;

namespace SarvSandesh.Infrastructure.Security;

internal interface IKeyProtector
{
    byte[] Protect(ReadOnlySpan<byte> keyMaterial);
    byte[] Unprotect(ReadOnlySpan<byte> protectedKeyMaterial);
}

internal sealed class DpapiKeyProtector : IKeyProtector
{
    public byte[] Protect(ReadOnlySpan<byte> keyMaterial)
    {
        EnsureWindows();
        return ProtectWindows(keyMaterial);
    }

    public byte[] Unprotect(ReadOnlySpan<byte> protectedKeyMaterial)
    {
        EnsureWindows();
        return UnprotectWindows(protectedKeyMaterial);
    }

    private static void EnsureWindows()
    {
        if (!OperatingSystem.IsWindows())
        {
            throw new PlatformNotSupportedException("DPAPI is only available on Windows.");
        }
    }

    [SupportedOSPlatform("windows")]
    private static byte[] ProtectWindows(ReadOnlySpan<byte> keyMaterial) =>
        ProtectedData.Protect(keyMaterial.ToArray(), optionalEntropy: null, DataProtectionScope.CurrentUser);

    [SupportedOSPlatform("windows")]
    private static byte[] UnprotectWindows(ReadOnlySpan<byte> protectedKeyMaterial) =>
        ProtectedData.Unprotect(protectedKeyMaterial.ToArray(), optionalEntropy: null, DataProtectionScope.CurrentUser);
}
