using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class BotsApi
{
    public Task<bool> ReorderUsernamesAsync(IInputUser bot, List<string> order, CancellationToken ct = default)
    {
        var req = new BotsReorderUsernamesFunc
        {
            Bot = bot,
            Order = order,
        };
        return _client.CallAsync(req, ct);
    }
}
