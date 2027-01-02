using System.Security.Cryptography;
using PyroNet.Crypto;
using Xunit;

namespace PyroNet.Tests;

/// <summary>
/// Tests AesCtr as AES-256 in counter mode with a 128-bit big-endian counter.
/// </summary>
public class AesCtrTests
{
    // AES-256-CTR example from NIST SP 800-38A, appendix F.5.5.
    private static byte[] Key() => Convert.FromHexString("603deb1015ca71be2b73aef0857d77811f352c073b6108d72d9810a30914dff4");

    private static byte[] Iv() => Convert.FromHexString("f0f1f2f3f4f5f6f7f8f9fafbfcfdfeff");

    private static byte[] Plaintext() => Convert.FromHexString(
        "6bc1bee22e409f96e93d7e117393172aae2d8a571e03ac9c9eb76fac45af8e51" +
        "30c81c46a35ce411e5fbc1191a0a52eff69f2445df4f9b17ad2b417be66c3710"
    );

    private static byte[] Ciphertext() => Convert.FromHexString(
        "601ec313775789a5b7a7f504bbf3d228f443e3ca4d62b59aca84e990cacaf5c5" +
        "2b0930daa23de94ce87017ba2d84988ddfc9c58db67aada613c2dd08457941a6"
    );

    [Fact]
    public void Encrypts_nist_vector()
    {
        /*
         * Checks encryption against the published NIST result.
         * The four blocks also exercise a carry between counter bytes, because
         * the IV ends in 0xff.
         */
        using var cipher = new AesCtr(Key(), Iv());
        var data = Plaintext();

        cipher.EncryptDecrypt(data);

        Assert.Equal(Ciphertext(), data);
    }

    [Fact]
    public void Decrypts_nist_vector()
    {
        /*
         * Checks the reverse direction. CTR uses the same operation for both,
         * so a new cipher with the same key and IV must restore the plaintext.
         */
        using var cipher = new AesCtr(Key(), Iv());
        var data = Ciphertext();

        cipher.EncryptDecrypt(data);

        Assert.Equal(Plaintext(), data);
    }

    [Fact]
    public void Splitting_input_does_not_change_the_result()
    {
        /*
         * Checks that the position in the keystream carries over between calls.
         * The data is split in two at every possible point, including both ends,
         * block boundaries and the middle of a block.
         */
        for (var split = 0; split <= 64; split++)
        {
            using var cipher = new AesCtr(Key(), Iv());
            var data = Plaintext();

            cipher.EncryptDecrypt(data.AsSpan(0, split));
            cipher.EncryptDecrypt(data.AsSpan(split));

            Assert.Equal(Ciphertext(), data);
        }
    }

    [Fact]
    public void Processes_one_byte_at_a_time()
    {
        /*
         * Checks many consecutive tiny calls, which is the hardest case for the
         * saved keystream offset: one byte at a time across four blocks.
         */
        using var cipher = new AesCtr(Key(), Iv());
        var data = Plaintext();

        for (var i = 0; i < data.Length; i++) cipher.EncryptDecrypt(data.AsSpan(i, 1));

        Assert.Equal(Ciphertext(), data);
    }

    [Theory]
    [InlineData("0000000000000000000000000000ffff", "00000000000000000000000000010000")]
    [InlineData("0000000000000000ffffffffffffffff", "00000000000000010000000000000000")]
    [InlineData("ffffffffffffffffffffffffffffffff", "00000000000000000000000000000000")]
    public void Counter_carries_as_a_big_endian_number(string start, string next)
    {
        /*
         * Checks counter carries that the NIST vector doesn't reach: across
         * several bytes, across the 64-bit halfway point, and wrapping from all
         * 0xff back to zero.
         *
         * Encrypting zeros yields the raw keystream, which must equal AES-ECB of
         * the starting counter followed by AES-ECB of the next counter.
         */
        using var aes = Aes.Create();
        aes.Key = Key();
        var counters = Convert.FromHexString(start + next);
        var expected = aes.EncryptEcb(counters, PaddingMode.None);

        using var cipher = new AesCtr(Key(), Convert.FromHexString(start));
        var data = new byte[32];
        cipher.EncryptDecrypt(data);

        Assert.Equal(expected, data);
    }

    [Fact]
    public void Empty_input_does_not_advance_the_stream()
    {
        /*
         * Checks that an empty call does not consume any keystream, so the next
         * call still starts at the beginning.
         */
        using var cipher = new AesCtr(Key(), Iv());
        cipher.EncryptDecrypt(Span<byte>.Empty);
        var data = Plaintext();

        cipher.EncryptDecrypt(data);

        Assert.Equal(Ciphertext(), data);
    }

    [Fact]
    public void Disposing_one_instance_leaves_others_usable()
    {
        /*
         * Checks that disposing one instance doesn't break another. All instances
         * share a static Aes object, but each has its own encryptor, and the
         * obfuscated transport relies on two ciphers working independently.
         */
        var first = new AesCtr(Key(), Iv());
        using var second = new AesCtr(Key(), Iv());
        first.Dispose();
        var data = Plaintext();

        second.EncryptDecrypt(data);

        Assert.Equal(Ciphertext(), data);
    }
    
    [Fact]
    public void Does_not_modify_callers_iv()
    {
        /*
         * Checks that the cipher works on a copy of the IV, so the caller's array
         * is not changed as the counter advances.
         */
        var iv = Iv();
        using var cipher = new AesCtr(Key(), iv);

        cipher.EncryptDecrypt(new byte[32]);

        Assert.Equal(Iv(), iv);
    }
}