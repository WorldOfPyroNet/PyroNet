using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class WalletApi
{
    public Task<IWalletCard> SetCardStickersAsync(List<IInputWalletCardSticker> stickers, string? bgNftAddress = null, CancellationToken ct = default)
    {
        var req = new WalletSetCardStickersFunc
        {
            Stickers = stickers,
            BgNftAddress = bgNftAddress,
        };
        return _client.CallAsync(req, ct);
    }
}
