using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AicomposeApi
{
    public Task<bool> SetChatStyleAsync(IInputPeer peer, IInputAiComposeStyle? style = null, CancellationToken ct = default)
    {
        var req = new AicomposeSetChatStyleFunc
        {
            Peer = peer,
            Style = style,
        };
        return _client.CallAsync(req, ct);
    }
}
