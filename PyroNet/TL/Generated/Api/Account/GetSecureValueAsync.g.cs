using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<List<ISecureValue>> GetSecureValueAsync(List<ISecureValueType> types, CancellationToken ct = default)
    {
        var req = new AccountGetSecureValueFunc
        {
            Types = types,
        };
        return _client.CallAsync(req, ct);
    }
}
