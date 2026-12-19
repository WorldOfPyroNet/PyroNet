using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AuthApi
{
    public Task<bool> BindTempAuthKeyAsync(long permAuthKeyId, long nonce, int expiresAt, byte[] encryptedMessage, CancellationToken ct = default)
    {
        var req = new AuthBindTempAuthKeyFunc
        {
            PermAuthKeyId = permAuthKeyId,
            Nonce = nonce,
            ExpiresAt = expiresAt,
            EncryptedMessage = encryptedMessage,
        };
        return _client.CallAsync(req, ct);
    }
}
