using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChannelsApi
{
    public Task<IMessagesMessages> GetMessagesAsync(IInputChannel channel, List<IInputMessage> id, CancellationToken ct = default)
    {
        var req = new ChannelsGetMessagesFunc
        {
            Channel = channel,
            Id = id,
        };
        return _client.CallAsync(req, ct);
    }
}
