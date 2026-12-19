using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<List<IVoipModel>> GetVoipModelsAsync(int version, CancellationToken ct = default)
    {
        var req = new MessagesGetVoipModelsFunc
        {
            Version = version,
        };
        return _client.CallAsync(req, ct);
    }
}
