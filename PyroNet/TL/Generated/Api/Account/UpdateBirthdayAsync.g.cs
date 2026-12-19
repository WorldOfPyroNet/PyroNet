using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<bool> UpdateBirthdayAsync(IBirthday? birthday = null, CancellationToken ct = default)
    {
        var req = new AccountUpdateBirthdayFunc
        {
            Birthday = birthday,
        };
        return _client.CallAsync(req, ct);
    }
}
