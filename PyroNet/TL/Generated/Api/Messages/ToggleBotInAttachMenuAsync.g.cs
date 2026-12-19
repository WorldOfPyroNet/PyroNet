using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> ToggleBotInAttachMenuAsync(IInputUser bot, bool enabled, bool writeAllowed = false, CancellationToken ct = default)
    {
        var req = new MessagesToggleBotInAttachMenuFunc
        {
            Bot = bot,
            Enabled = enabled,
            WriteAllowed = writeAllowed,
        };
        return _client.CallAsync(req, ct);
    }
}
