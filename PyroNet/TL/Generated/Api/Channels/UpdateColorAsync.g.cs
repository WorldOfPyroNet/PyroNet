using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChannelsApi
{
    public Task<IUpdates> UpdateColorAsync(IInputChannel channel, bool forProfile = false, int? color = null, long? backgroundEmojiId = null, CancellationToken ct = default)
    {
        var req = new ChannelsUpdateColorFunc
        {
            Channel = channel,
            ForProfile = forProfile,
            Color = color,
            BackgroundEmojiId = backgroundEmojiId,
        };
        return _client.CallAsync(req, ct);
    }
}
