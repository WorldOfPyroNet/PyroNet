using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class BotsApi
{
    public Task<bool> UpdateUserEmojiStatusAsync(IInputUser userId, IEmojiStatus emojiStatus, CancellationToken ct = default)
    {
        var req = new BotsUpdateUserEmojiStatusFunc
        {
            UserId = userId,
            EmojiStatus = emojiStatus,
        };
        return _client.CallAsync(req, ct);
    }
}
