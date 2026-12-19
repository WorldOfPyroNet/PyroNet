using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChannelsApi
{
    public Task<IExportedMessageLink> ExportMessageLinkAsync(IInputChannel channel, int id, bool grouped = false, bool thread = false, CancellationToken ct = default)
    {
        var req = new ChannelsExportMessageLinkFunc
        {
            Channel = channel,
            Id = id,
            Grouped = grouped,
            Thread = thread,
        };
        return _client.CallAsync(req, ct);
    }
}
