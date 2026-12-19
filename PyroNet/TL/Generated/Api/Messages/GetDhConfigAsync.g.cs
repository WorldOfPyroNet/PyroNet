using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesDhConfig> GetDhConfigAsync(int version, int randomLength, CancellationToken ct = default)
    {
        var req = new MessagesGetDhConfigFunc
        {
            Version = version,
            RandomLength = randomLength,
        };
        return _client.CallAsync(req, ct);
    }
}
