using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> SetDefaultReactionAsync(IReaction reaction, CancellationToken ct = default)
    {
        var req = new MessagesSetDefaultReactionFunc
        {
            Reaction = reaction,
        };
        return _client.CallAsync(req, ct);
    }
}
