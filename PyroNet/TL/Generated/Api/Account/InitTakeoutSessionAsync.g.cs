using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IAccountTakeout> InitTakeoutSessionAsync(bool contacts = false, bool messageUsers = false, bool messageChats = false, bool messageMegagroups = false, bool messageChannels = false, bool files = false, long? fileMaxSize = null, CancellationToken ct = default)
    {
        var req = new AccountInitTakeoutSessionFunc
        {
            Contacts = contacts,
            MessageUsers = messageUsers,
            MessageChats = messageChats,
            MessageMegagroups = messageMegagroups,
            MessageChannels = messageChannels,
            Files = files,
            FileMaxSize = fileMaxSize,
        };
        return _client.CallAsync(req, ct);
    }
}
