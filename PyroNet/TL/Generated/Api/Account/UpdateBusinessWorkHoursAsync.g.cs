using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<bool> UpdateBusinessWorkHoursAsync(IBusinessWorkHours? businessWorkHours = null, CancellationToken ct = default)
    {
        var req = new AccountUpdateBusinessWorkHoursFunc
        {
            BusinessWorkHours = businessWorkHours,
        };
        return _client.CallAsync(req, ct);
    }
}
