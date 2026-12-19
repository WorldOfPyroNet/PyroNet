using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> InviteUsersToBotAsync(IInputUser bot, List<IInputUser> users, CancellationToken ct = default)
    {
        var req = new MessagesInviteUsersToBotFunc
        {
            Bot = bot,
            Users = users,
        };
        return _client.CallAsync(req, ct);
    }
}
