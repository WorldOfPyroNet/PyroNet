using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IChannelsSponsoredMessageReportResult> ReportSponsoredMessageAsync(byte[] randomId, byte[] option, CancellationToken ct = default)
    {
        var req = new MessagesReportSponsoredMessageFunc
        {
            RandomId = randomId,
            Option = option,
        };
        return _client.CallAsync(req, ct);
    }
}
