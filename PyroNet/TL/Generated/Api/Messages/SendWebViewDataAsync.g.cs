using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IUpdates> SendWebViewDataAsync(IInputUser bot, long randomId, string buttonText, string data, CancellationToken ct = default)
    {
        var req = new MessagesSendWebViewDataFunc
        {
            Bot = bot,
            RandomId = randomId,
            ButtonText = buttonText,
            Data = data,
        };
        return _client.CallAsync(req, ct);
    }
}
