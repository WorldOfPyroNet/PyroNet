using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IUpdates> TransferStarGiftAsync(IInputSavedStarGift stargift, IInputPeer toId, CancellationToken ct = default)
    {
        var req = new PaymentsTransferStarGiftFunc
        {
            Stargift = stargift,
            ToId = toId,
        };
        return _client.CallAsync(req, ct);
    }
}
