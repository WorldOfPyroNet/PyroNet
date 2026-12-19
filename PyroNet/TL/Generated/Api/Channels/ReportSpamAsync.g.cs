using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChannelsApi
{
    public Task<bool> ReportSpamAsync(IInputChannel channel, IInputPeer participant, List<int> id, CancellationToken ct = default)
    {
        var req = new ChannelsReportSpamFunc
        {
            Channel = channel,
            Participant = participant,
            Id = id,
        };
        return _client.CallAsync(req, ct);
    }
}
