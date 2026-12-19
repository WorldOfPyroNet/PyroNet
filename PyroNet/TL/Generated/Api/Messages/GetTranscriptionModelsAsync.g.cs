using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<List<ITranscriptionModel>> GetTranscriptionModelsAsync(int version, CancellationToken ct = default)
    {
        var req = new MessagesGetTranscriptionModelsFunc
        {
            Version = version,
        };
        return _client.CallAsync(req, ct);
    }
}
