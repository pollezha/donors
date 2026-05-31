using System.Security.Cryptography;
using System.Text;

namespace Donors.Shared;

/// <summary>Generates stable UUID v5-style GUIDs from a fixed namespace + name string.
/// The result is deterministic: same namespace + name always produces the same GUID.
/// Do NOT use Guid.NewGuid() or any time-based source here.</summary>
public static class DeterministicGuid
{
    // Fixed namespace GUID (DNS namespace from RFC 4122).
    // Chosen once and never changed so all seed IDs stay stable.
    private static readonly Guid Namespace = new("6ba7b810-9dad-11d1-80b4-00c04fd430c8");

    /// <summary>Creates a deterministic GUID by hashing <paramref name="name"/> with SHA-1
    /// over the fixed namespace (UUID v5 algorithm).</summary>
    public static Guid Create(string name)
    {
        var nsBytes = Namespace.ToByteArray();
        SwapByteOrder(nsBytes);

        var nameBytes = Encoding.UTF8.GetBytes(name);

        byte[] hash;
        using (var sha1 = SHA1.Create())
        {
            sha1.TransformBlock(nsBytes, 0, nsBytes.Length, null, 0);
            sha1.TransformFinalBlock(nameBytes, 0, nameBytes.Length);
            hash = sha1.Hash!;
        }

        var guidBytes = new byte[16];
        Array.Copy(hash, 0, guidBytes, 0, 16);

        // Set version 5
        guidBytes[6] = (byte)((guidBytes[6] & 0x0F) | 0x50);
        // Set RFC 4122 variant bits
        guidBytes[8] = (byte)((guidBytes[8] & 0x3F) | 0x80);

        SwapByteOrder(guidBytes);
        return new Guid(guidBytes);
    }

    private static void SwapByteOrder(byte[] guid)
    {
        SwapBytes(guid, 0, 3);
        SwapBytes(guid, 1, 2);
        SwapBytes(guid, 4, 5);
        SwapBytes(guid, 6, 7);
    }

    private static void SwapBytes(byte[] guid, int left, int right)
        => (guid[right], guid[left]) = (guid[left], guid[right]);
}
