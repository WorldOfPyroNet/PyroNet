using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> ToggleDialogFilterTagsAsync(bool enabled, CancellationToken ct = default)
    {
        var req = new MessagesToggleDialogFilterTagsFunc
        {
            Enabled = enabled,
        };
        return _client.CallAsync(req, ct);
    }
}
