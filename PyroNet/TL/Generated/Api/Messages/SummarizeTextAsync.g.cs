using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<ITextWithEntities> SummarizeTextAsync(IInputPeer peer, int id, string? toLang = null, string? tone = null, CancellationToken ct = default)
    {
        var req = new MessagesSummarizeTextFunc
        {
            Peer = peer,
            Id = id,
            ToLang = toLang,
            Tone = tone,
        };
        return _client.CallAsync(req, ct);
    }
}
