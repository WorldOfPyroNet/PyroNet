using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesComposedMessageWithAI> ComposeMessageWithAIAsync(ITextWithEntities text, bool proofread = false, bool emojify = false, string? translateToLang = null, IInputAiComposeTone? tone = null, CancellationToken ct = default)
    {
        var req = new MessagesComposeMessageWithAIFunc
        {
            Text = text,
            Proofread = proofread,
            Emojify = emojify,
            TranslateToLang = translateToLang,
            Tone = tone,
        };
        return _client.CallAsync(req, ct);
    }
}
