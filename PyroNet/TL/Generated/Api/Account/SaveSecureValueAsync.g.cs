using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<ISecureValue> SaveSecureValueAsync(IInputSecureValue value, long secureSecretId, CancellationToken ct = default)
    {
        var req = new AccountSaveSecureValueFunc
        {
            Value = value,
            SecureSecretId = secureSecretId,
        };
        return _client.CallAsync(req, ct);
    }
}
