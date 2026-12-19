using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesSearchResultsCalendar> GetSearchResultsCalendarAsync(IInputPeer peer, IMessagesFilter filter, int offsetId, int offsetDate, IInputPeer? savedPeerId = null, CancellationToken ct = default)
    {
        var req = new MessagesGetSearchResultsCalendarFunc
        {
            Peer = peer,
            Filter = filter,
            OffsetId = offsetId,
            OffsetDate = offsetDate,
            SavedPeerId = savedPeerId,
        };
        return _client.CallAsync(req, ct);
    }
}
