using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AicomposeApi
{
    public Task<IAiComposeTone> CreateToneAsync(long emojiId, string title, string prompt, bool displayAuthor = false, CancellationToken ct = default)
    {
        var req = new AicomposeCreateToneFunc
        {
            EmojiId = emojiId,
            Title = title,
            Prompt = prompt,
            DisplayAuthor = displayAuthor,
        };
        return _client.CallAsync(req, ct);
    }
}
