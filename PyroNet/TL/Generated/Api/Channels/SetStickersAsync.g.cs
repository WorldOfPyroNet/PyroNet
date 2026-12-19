using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChannelsApi
{
    public Task<bool> SetStickersAsync(IInputChannel channel, IInputStickerSet stickerset, CancellationToken ct = default)
    {
        var req = new ChannelsSetStickersFunc
        {
            Channel = channel,
            Stickerset = stickerset,
        };
        return _client.CallAsync(req, ct);
    }
}
