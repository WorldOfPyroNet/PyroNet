using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChannelsApi
{
    public Task<IMessagesAffectedMessages> DeleteMessagesAsync(IInputChannel channel, List<int> id, CancellationToken ct = default)
    {
        var req = new ChannelsDeleteMessagesFunc
        {
            Channel = channel,
            Id = id,
        };
        return _client.CallAsync(req, ct);
    }
}
