using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> UpdateDialogFilterAsync(int id, IDialogFilter? filter = null, CancellationToken ct = default)
    {
        var req = new MessagesUpdateDialogFilterFunc
        {
            Id = id,
            Filter = filter,
        };
        return _client.CallAsync(req, ct);
    }
}
