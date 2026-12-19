using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<bool> DeleteSecureValueAsync(List<ISecureValueType> types, CancellationToken ct = default)
    {
        var req = new AccountDeleteSecureValueFunc
        {
            Types = types,
        };
        return _client.CallAsync(req, ct);
    }
}
