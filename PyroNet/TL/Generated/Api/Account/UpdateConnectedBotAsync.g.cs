using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IUpdates> UpdateConnectedBotAsync(IInputUser bot, IInputBusinessBotRecipients recipients, bool deleted = false, IBusinessBotRights? rights = null, CancellationToken ct = default)
    {
        var req = new AccountUpdateConnectedBotFunc
        {
            Bot = bot,
            Recipients = recipients,
            Deleted = deleted,
            Rights = rights,
        };
        return _client.CallAsync(req, ct);
    }
}
