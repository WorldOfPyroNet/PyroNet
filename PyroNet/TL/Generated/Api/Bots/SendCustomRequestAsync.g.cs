using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class BotsApi
{
    public Task<IDataJSON> SendCustomRequestAsync(string customMethod, IDataJSON @params, CancellationToken ct = default)
    {
        var req = new BotsSendCustomRequestFunc
        {
            CustomMethod = customMethod,
            Params = @params,
        };
        return _client.CallAsync(req, ct);
    }
}
