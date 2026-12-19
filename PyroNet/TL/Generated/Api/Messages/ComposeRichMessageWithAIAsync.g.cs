using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesComposedRichMessageWithAI> ComposeRichMessageWithAIAsync(bool proofread = false, bool emojify = false, IInputRichMessage? text = null, string? translateToLang = null, IInputAiComposeTone? tone = null, CancellationToken ct = default)
    {
        var req = new MessagesComposeRichMessageWithAIFunc
        {
            Proofread = proofread,
            Emojify = emojify,
            Text = text,
            TranslateToLang = translateToLang,
            Tone = tone,
        };
        return _client.CallAsync(req, ct);
    }
}
