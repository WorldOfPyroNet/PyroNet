using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IAccountSavedRingtone> SaveRingtoneAsync(IInputDocument id, bool unsave, CancellationToken ct = default)
    {
        var req = new AccountSaveRingtoneFunc
        {
            Id = id,
            Unsave = unsave,
        };
        return _client.CallAsync(req, ct);
    }
}
