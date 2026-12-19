using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class BotsApi
{
    public Task<IDataJSON> InvokeWebViewCustomMethodAsync(IInputUser bot, string customMethod, IDataJSON @params, CancellationToken ct = default)
    {
        var req = new BotsInvokeWebViewCustomMethodFunc
        {
            Bot = bot,
            CustomMethod = customMethod,
            Params = @params,
        };
        return _client.CallAsync(req, ct);
    }
}
