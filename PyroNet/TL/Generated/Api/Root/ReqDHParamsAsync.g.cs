using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PyroNetApi
{
    public Task<IServerDHParams> ReqDHParamsAsync(byte[] nonce, byte[] serverNonce, string p, string q, long publicKeyFingerprint, string encryptedData, CancellationToken ct = default)
    {
        var req = new ReqDHParamsFunc
        {
            Nonce = nonce,
            ServerNonce = serverNonce,
            P = p,
            Q = q,
            PublicKeyFingerprint = publicKeyFingerprint,
            EncryptedData = encryptedData,
        };
        return _client.CallAsync(req, ct);
    }
}
