using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> UpdateSavedReactionTagAsync(IReaction reaction, string? title = null, CancellationToken ct = default)
    {
        var req = new MessagesUpdateSavedReactionTagFunc
        {
            Reaction = reaction,
            Title = title,
        };
        return _client.CallAsync(req, ct);
    }
}
