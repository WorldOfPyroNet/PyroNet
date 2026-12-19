using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class BotsApi
{
    public Task<IBotsRequestedButton> RequestWebViewButtonAsync(IInputUser userId, IKeyboardButton button, CancellationToken ct = default)
    {
        var req = new BotsRequestWebViewButtonFunc
        {
            UserId = userId,
            Button = button,
        };
        return _client.CallAsync(req, ct);
    }
}
