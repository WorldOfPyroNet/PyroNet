using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesAffectedMessages> DeleteMessagesAsync(List<int> id, bool revoke = false, CancellationToken ct = default)
    {
        var req = new MessagesDeleteMessagesFunc
        {
            Id = id,
            Revoke = revoke,
        };
        return _client.CallAsync(req, ct);
    }
}
