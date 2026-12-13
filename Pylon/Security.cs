using System.IO;
using System.IO.Compression;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;

namespace Pylon;

/// <summary>
/// Shared security helpers: URL validation, safe archive extraction, SHA-256 verification for downloaded tools,
/// safe subtitle output paths, and per-user Windows DPAPI protection for stored credentials.
/// </summary>
public static class Security
{
    const string DpapiPrefix = "dpapi:";
    static readonly byte[] DpapiEntropy = Encoding.UTF8.GetBytes("Pylon.Secret.v1");

    static readonly HashSet<string> SubtitleExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".srt", ".vtt", ".ass", ".ssa", ".sub", ".idx", ".smi", ".sbv", ".lrc", ".ttml",
    };

    /// <summary>True only for absolute http:// or https:// URLs with a host.</summary>
    public static bool IsSafeHttpUrl(string? url) =>
        !string.IsNullOrWhiteSpace(url)
        && Uri.TryCreate(url.Trim(), UriKind.Absolute, out var uri)
        && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
        && !string.IsNullOrEmpty(uri.Host);

    /// <summary>True only for absolute https:// URLs with a host.</summary>
    public static bool IsSafeHttpsUrl(string? url) =>
        !string.IsNullOrWhiteSpace(url)
        && Uri.TryCreate(url.Trim(), UriKind.Absolute, out var uri)
        && uri.Scheme == Uri.UriSchemeHttps
        && !string.IsNullOrEmpty(uri.Host);

    /// <summary>
    /// Validates a Watch Together host's advertised stream URL: must resolve to http/https on the same host as the
    /// party URL, carry no embedded credentials, and point to a direct media stream (never invoking yt-dlp or local/SMB paths).
    /// </summary>
    public static string? ValidatePartyStreamUrl(string? rawStream, string? partyUrl)
    {
        if (string.IsNullOrWhiteSpace(rawStream) || string.IsNullOrWhiteSpace(partyUrl)) return null;
        if (!Uri.TryCreate(partyUrl.Trim(), UriKind.Absolute, out var partyUri)
            || partyUri.Scheme is not ("http" or "https") || string.IsNullOrEmpty(partyUri.Host))
            return null;

        var trimmed = rawStream.Trim();
        Uri? streamUri;
        if (trimmed.Contains("://", StringComparison.Ordinal))
        {
            if (!Uri.TryCreate(trimmed, UriKind.Absolute, out streamUri)) return null;
        }
        else if (trimmed.StartsWith("//", StringComparison.Ordinal) || trimmed.StartsWith(@"\\", StringComparison.Ordinal))
        {
            return null;
        }
        else if (!Uri.TryCreate(partyUri, trimmed, out streamUri))
        {
            return null;
        }

        if (streamUri.Scheme is not ("http" or "https") || string.IsNullOrEmpty(streamUri.Host)) return null;
        if (!string.Equals(streamUri.Host, partyUri.Host, StringComparison.OrdinalIgnoreCase)) return null;
        if (!string.IsNullOrEmpty(streamUri.UserInfo)) return null;
        if (YtDlp.Handles(streamUri.AbsoluteUri)) return null;
        return streamUri.AbsoluteUri;
    }

    /// <summary>Builds a safe subtitle file path in the video's directory from untrusted API language and filename fields.</summary>
    public static string SafeSubtitlePath(string videoPath, string? language, string? fileName)
    {
        var fullVideo = Path.GetFullPath(videoPath);
        var dir = Path.GetDirectoryName(fullVideo) ?? throw new IOException("Invalid video path.");
        var stem = Path.GetFileNameWithoutExtension(fullVideo);
        var lang = new string((language ?? "").Where(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_').Take(16).ToArray());
        if (lang.Length == 0) lang = "und";
        var rawExt = Path.GetExtension(fileName ?? "");
        var ext = SubtitleExtensions.Contains(rawExt) ? rawExt.ToLowerInvariant() : ".srt";
        var target = Path.GetFullPath(Path.Combine(dir, $"{stem}.{lang}{ext}"));
        var root = Path.GetFullPath(dir).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
        if (!target.StartsWith(root, StringComparison.OrdinalIgnoreCase))
            throw new IOException("Subtitle path escapes video directory.");
        return target;
    }

    /// <summary>Parses a GitHub release asset digest ("sha256:&lt;64 hex&gt;") into lowercase hex, or null.</summary>
    public static string? ParseGitHubDigest(string? digest)
    {
        if (string.IsNullOrWhiteSpace(digest)) return null;
        var s = digest.Trim();
        if (s.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase)) s = s[7..];
        return s.Length == 64 && s.All(Uri.IsHexDigit) ? s.ToLowerInvariant() : null;
    }

    /// <summary>Computes the lowercase SHA-256 hex digest of a file.</summary>
    public static async Task<string> Sha256HexAsync(string filePath, CancellationToken cancel = default)
    {
        await using var stream = File.OpenRead(filePath);
        return Convert.ToHexStringLower(await SHA256.HashDataAsync(stream, cancel));
    }

    /// <summary>Verifies a file's SHA-256 digest against an expected 64-character hex string.</summary>
    public static async Task<bool> VerifySha256Async(string filePath, string? expectedHex, CancellationToken cancel = default)
    {
        var normalized = ParseGitHubDigest(expectedHex);
        if (normalized == null || !File.Exists(filePath)) return false;
        var actual = await Sha256HexAsync(filePath, cancel);
        return CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(actual), Encoding.ASCII.GetBytes(normalized));
    }

    /// <summary>Extracts the expected SHA-256 hex digest for <paramref name="assetName"/> from a sha256sum manifest.</summary>
    public static string? FindManifestSha256(string manifest, string assetName)
    {
        foreach (var raw in manifest.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var sep = raw.IndexOfAny([' ', '\t']);
            if (sep != 64) continue;
            var hex = raw[..64];
            if (!hex.All(Uri.IsHexDigit)) continue;
            var name = raw[(sep + 1)..].TrimStart(' ', '\t', '*');
            if (string.Equals(name, assetName, StringComparison.Ordinal))
                return hex.ToLowerInvariant();
        }
        return null;
    }

    /// <summary>Verifies a file against a sha256sum manifest containing an entry for <paramref name="assetName"/>.</summary>
    public static Task<bool> VerifySha256ManifestAsync(string filePath, string manifest, string assetName, CancellationToken cancel = default) =>
        VerifySha256Async(filePath, FindManifestSha256(manifest, assetName), cancel);

    /// <summary>Extracts a zip archive while ensuring every entry resolves inside <paramref name="destinationDir"/>.</summary>
    public static void ExtractZipSafely(string zipPath, string destinationDir)
    {
        var fullDest = Path.GetFullPath(destinationDir);
        Directory.CreateDirectory(fullDest);
        var root = fullDest.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
        using var archive = ZipFile.OpenRead(zipPath);
        foreach (var entry in archive.Entries)
        {
            var entryPath = Path.GetFullPath(Path.Combine(fullDest, entry.FullName));
            if (!entryPath.StartsWith(root, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException($"Archive entry escapes destination directory: {entry.FullName}");
            if (string.IsNullOrEmpty(entry.Name) && (entry.FullName.EndsWith('/') || entry.FullName.EndsWith('\\')))
            {
                Directory.CreateDirectory(entryPath);
                continue;
            }
            Directory.CreateDirectory(Path.GetDirectoryName(entryPath)!);
            entry.ExtractToFile(entryPath, overwrite: true);
        }
    }

    public static bool IsProtectedSecret(string? value) =>
        value != null && value.StartsWith(DpapiPrefix, StringComparison.Ordinal);

    /// <summary>Encrypts a secret for the current Windows user using DPAPI.</summary>
    public static string ProtectSecret(string plaintext)
    {
        if (string.IsNullOrEmpty(plaintext)) return "";
        if (IsProtectedSecret(plaintext)) return plaintext;
        var inputBytes = Encoding.UTF8.GetBytes(plaintext);
        var inBlob = AllocBlob(inputBytes);
        var entropyBlob = AllocBlob(DpapiEntropy);
        var outBlob = new DataBlob();
        try
        {
            if (!CryptProtectData(ref inBlob, null, ref entropyBlob, IntPtr.Zero, IntPtr.Zero, 0x01 /*CRYPTPROTECT_UI_FORBIDDEN*/, out outBlob))
                throw new CryptographicException(Marshal.GetLastWin32Error());
            var protectedBytes = new byte[outBlob.cbData];
            Marshal.Copy(outBlob.pbData, protectedBytes, 0, outBlob.cbData);
            return DpapiPrefix + Convert.ToBase64String(protectedBytes);
        }
        finally
        {
            if (inBlob.pbData != IntPtr.Zero) Marshal.FreeHGlobal(inBlob.pbData);
            if (entropyBlob.pbData != IntPtr.Zero) Marshal.FreeHGlobal(entropyBlob.pbData);
            if (outBlob.pbData != IntPtr.Zero) LocalFree(outBlob.pbData);
        }
    }

    /// <summary>Decrypts a DPAPI-protected secret; legacy plaintext values are returned as-is for migration.</summary>
    public static string UnprotectSecret(string? stored)
    {
        if (string.IsNullOrEmpty(stored)) return "";
        if (!IsProtectedSecret(stored)) return stored;
        byte[] protectedBytes;
        try { protectedBytes = Convert.FromBase64String(stored[DpapiPrefix.Length..]); }
        catch (FormatException) { return ""; }
        var inBlob = AllocBlob(protectedBytes);
        var entropyBlob = AllocBlob(DpapiEntropy);
        var outBlob = new DataBlob();
        try
        {
            if (!CryptUnprotectData(ref inBlob, IntPtr.Zero, ref entropyBlob, IntPtr.Zero, IntPtr.Zero, 0x01 /*CRYPTPROTECT_UI_FORBIDDEN*/, out outBlob))
                return "";
            var plainBytes = new byte[outBlob.cbData];
            Marshal.Copy(outBlob.pbData, plainBytes, 0, outBlob.cbData);
            return Encoding.UTF8.GetString(plainBytes);
        }
        finally
        {
            if (inBlob.pbData != IntPtr.Zero) Marshal.FreeHGlobal(inBlob.pbData);
            if (entropyBlob.pbData != IntPtr.Zero) Marshal.FreeHGlobal(entropyBlob.pbData);
            if (outBlob.pbData != IntPtr.Zero) LocalFree(outBlob.pbData);
        }
    }

    static DataBlob AllocBlob(byte[] data)
    {
        var ptr = Marshal.AllocHGlobal(data.Length);
        Marshal.Copy(data, 0, ptr, data.Length);
        return new DataBlob { cbData = data.Length, pbData = ptr };
    }

    [StructLayout(LayoutKind.Sequential)]
    struct DataBlob
    {
        public int cbData;
        public IntPtr pbData;
    }

    [DllImport("crypt32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    static extern bool CryptProtectData(ref DataBlob dataIn, string? description, ref DataBlob optionalEntropy,
        IntPtr reserved, IntPtr promptStruct, int flags, out DataBlob dataOut);

    [DllImport("crypt32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    static extern bool CryptUnprotectData(ref DataBlob dataIn, IntPtr description, ref DataBlob optionalEntropy,
        IntPtr reserved, IntPtr promptStruct, int flags, out DataBlob dataOut);

    [DllImport("kernel32.dll")]
    static extern IntPtr LocalFree(IntPtr hMem);
}
