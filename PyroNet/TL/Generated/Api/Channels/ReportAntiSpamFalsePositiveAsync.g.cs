using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChannelsApi
{
    public Task<bool> ReportAntiSpamFalsePositiveAsync(IInputChannel channel, int msgId, CancellationToken ct = default)
    {
        var req = new ChannelsReportAntiSpamFalsePositiveFunc
        {
            Channel = channel,
            MsgId = msgId,
        };
        return _client.CallAsync(req, ct);
    }
}
