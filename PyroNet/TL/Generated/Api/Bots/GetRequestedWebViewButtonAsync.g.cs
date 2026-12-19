using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class BotsApi
{
    public Task<IKeyboardButton> GetRequestedWebViewButtonAsync(IInputUser bot, string webappReqId, CancellationToken ct = default)
    {
        var req = new BotsGetRequestedWebViewButtonFunc
        {
            Bot = bot,
            WebappReqId = webappReqId,
        };
        return _client.CallAsync(req, ct);
    }
}
