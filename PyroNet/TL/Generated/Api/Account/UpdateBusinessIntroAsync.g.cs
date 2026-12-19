using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<bool> UpdateBusinessIntroAsync(IInputBusinessIntro? intro = null, CancellationToken ct = default)
    {
        var req = new AccountUpdateBusinessIntroFunc
        {
            Intro = intro,
        };
        return _client.CallAsync(req, ct);
    }
}
