using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class BotsApi
{
    public Task<IUser> CreateBotAsync(string name, string username, IInputUser managerId, bool viaDeeplink = false, CancellationToken ct = default)
    {
        var req = new BotsCreateBotFunc
        {
            Name = name,
            Username = username,
            ManagerId = managerId,
            ViaDeeplink = viaDeeplink,
        };
        return _client.CallAsync(req, ct);
    }
}
