using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class WalletApi
{
    public Task<IUpdates> SendTransferAsync(byte[] dataNormal, IInputUser userId, long randomId, byte[]? dataGasless = null, CancellationToken ct = default)
    {
        var req = new WalletSendTransferFunc
        {
            DataNormal = dataNormal,
            UserId = userId,
            RandomId = randomId,
            DataGasless = dataGasless,
        };
        return _client.CallAsync(req, ct);
    }
}
