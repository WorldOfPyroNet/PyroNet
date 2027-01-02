using System.Security.Cryptography;

namespace PyroNet.Crypto;

// https://github.com/wiz0u/WTelegramClient/blob/master/src/Encryption.cs
public class AesCtr(byte[] key, byte[] iv) : IDisposable
{
    private static readonly Aes AesCypher = Aes.Create();
    
    private readonly ICryptoTransform _encryptor = AesCypher.CreateEncryptor(key, null);
    private readonly byte[] _keystreamBlock = new byte[16];
    private int _keystreamOffset;
    
    static AesCtr()
    {
        AesCypher.Mode    = CipherMode.ECB;
        AesCypher.Padding = PaddingMode.Zeros;
    }
    
    private readonly byte[] _counter = (byte[])iv.Clone();
    
    public void EncryptDecrypt(Span<byte> input)
    {
        for (var i = 0; i < input.Length; i++)
        {
            if (_keystreamOffset == 0)
            {
                _encryptor.TransformBlock(_counter, 0, 16, _keystreamBlock, 0);
                
                for (var n = 15; n >= 0; n--)
                {
                    if (++_counter[n] == 0) continue;
                    break;
                }
            }
            
            input[i] ^= _keystreamBlock[_keystreamOffset];
            _keystreamOffset = (_keystreamOffset + 1) % 16;
        }
    }

    public void Dispose() => _encryptor.Dispose();
}