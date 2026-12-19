using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChannelsApi
{
    public Task<IUpdates> UpdateEmojiStatusAsync(IInputChannel channel, IEmojiStatus emojiStatus, CancellationToken ct = default)
    {
        var req = new ChannelsUpdateEmojiStatusFunc
        {
            Channel = channel,
            EmojiStatus = emojiStatus,
        };
        return _client.CallAsync(req, ct);
    }
}
