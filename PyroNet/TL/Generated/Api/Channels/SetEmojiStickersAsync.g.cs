using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChannelsApi
{
    public Task<bool> SetEmojiStickersAsync(IInputChannel channel, IInputStickerSet stickerset, CancellationToken ct = default)
    {
        var req = new ChannelsSetEmojiStickersFunc
        {
            Channel = channel,
            Stickerset = stickerset,
        };
        return _client.CallAsync(req, ct);
    }
}
