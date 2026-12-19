using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class HelpApi
{
    public Task<IHelpAppUpdate> GetAppUpdateAsync(string source, CancellationToken ct = default)
    {
        var req = new HelpGetAppUpdateFunc
        {
            Source = source,
        };
        return _client.CallAsync(req, ct);
    }
}
