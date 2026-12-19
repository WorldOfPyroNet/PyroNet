using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PyroNetApi
{
    public Task<ISetClientDHParamsAnswer> SetClientDHParamsAsync(byte[] nonce, byte[] serverNonce, string encryptedData, CancellationToken ct = default)
    {
        var req = new SetClientDHParamsFunc
        {
            Nonce = nonce,
            ServerNonce = serverNonce,
            EncryptedData = encryptedData,
        };
        return _client.CallAsync(req, ct);
    }
}
