using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChannelsApi
{
    public Task<IUser> GetMessageAuthorAsync(IInputChannel channel, int id, CancellationToken ct = default)
    {
        var req = new ChannelsGetMessageAuthorFunc
        {
            Channel = channel,
            Id = id,
        };
        return _client.CallAsync(req, ct);
    }
}
