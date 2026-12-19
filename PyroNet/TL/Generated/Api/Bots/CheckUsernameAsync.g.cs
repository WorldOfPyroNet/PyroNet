using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class BotsApi
{
    public Task<bool> CheckUsernameAsync(string username, bool additional = false, CancellationToken ct = default)
    {
        var req = new BotsCheckUsernameFunc
        {
            Username = username,
            Additional = additional,
        };
        return _client.CallAsync(req, ct);
    }
}
