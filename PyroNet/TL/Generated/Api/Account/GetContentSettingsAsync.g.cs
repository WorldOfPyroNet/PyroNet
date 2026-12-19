using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IAccountContentSettings> GetContentSettingsAsync(CancellationToken ct = default)
    {
        var req = new AccountGetContentSettingsFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
