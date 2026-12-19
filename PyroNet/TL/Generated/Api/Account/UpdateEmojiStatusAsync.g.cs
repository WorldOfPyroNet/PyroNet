using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<bool> UpdateEmojiStatusAsync(IEmojiStatus emojiStatus, CancellationToken ct = default)
    {
        var req = new AccountUpdateEmojiStatusFunc
        {
            EmojiStatus = emojiStatus,
        };
        return _client.CallAsync(req, ct);
    }
}
