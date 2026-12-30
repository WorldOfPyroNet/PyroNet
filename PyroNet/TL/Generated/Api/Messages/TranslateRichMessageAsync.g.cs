using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesTranslatedRichMessage> TranslateRichMessageAsync(string toLang, IInputPeer? peer = null, List<int>? id = null, List<IInputRichMessage>? text = null, string? tone = null, string? @ref = null, CancellationToken ct = default)
    {
        var req = new MessagesTranslateRichMessageFunc
        {
            ToLang = toLang,
            Peer = peer,
            Id = id,
            Text = text,
            Tone = tone,
            Ref = @ref,
        };
        return _client.CallAsync(req, ct);
    }
}
