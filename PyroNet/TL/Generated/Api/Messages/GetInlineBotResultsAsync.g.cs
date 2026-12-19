using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesBotResults> GetInlineBotResultsAsync(IInputUser bot, IInputPeer peer, string query, string offset, IInputGeoPoint? geoPoint = null, CancellationToken ct = default)
    {
        var req = new MessagesGetInlineBotResultsFunc
        {
            Bot = bot,
            Peer = peer,
            Query = query,
            Offset = offset,
            GeoPoint = geoPoint,
        };
        return _client.CallAsync(req, ct);
    }
}
