using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IAuthSentCode> RequestSimBindAsync(ICodeSettings settings, CancellationToken ct = default)
    {
        var req = new AccountRequestSimBindFunc
        {
            Settings = settings,
        };
        return _client.CallAsync(req, ct);
    }
}
