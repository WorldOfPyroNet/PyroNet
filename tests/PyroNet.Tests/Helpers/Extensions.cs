using PyroNet.Crypto;

namespace PyroNet.Tests.Helpers;

internal static class Extensions
{
    // Returns the result as a new array, leaving the input unchanged.
    public static byte[] Apply(this AesCtr cipher, byte[] input)
    {
        var output = (byte[])input.Clone();
        cipher.EncryptDecrypt(output);
        return output;
    }
}