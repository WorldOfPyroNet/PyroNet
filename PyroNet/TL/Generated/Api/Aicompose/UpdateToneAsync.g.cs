using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AicomposeApi
{
    public Task<IAiComposeTone> UpdateToneAsync(IInputAiComposeTone tone, bool? displayAuthor = null, long? emojiId = null, string? title = null, string? prompt = null, CancellationToken ct = default)
    {
        var req = new AicomposeUpdateToneFunc
        {
            Tone = tone,
            DisplayAuthor = displayAuthor,
            EmojiId = emojiId,
            Title = title,
            Prompt = prompt,
        };
        return _client.CallAsync(req, ct);
    }
}
