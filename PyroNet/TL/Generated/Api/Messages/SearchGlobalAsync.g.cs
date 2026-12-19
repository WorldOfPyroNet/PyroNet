using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesMessages> SearchGlobalAsync(string q, IMessagesFilter filter, int minDate, int maxDate, int offsetRate, IInputPeer offsetPeer, int offsetId, int limit, bool broadcastsOnly = false, bool groupsOnly = false, bool usersOnly = false, int? folderId = null, IInputChannel? community = null, CancellationToken ct = default)
    {
        var req = new MessagesSearchGlobalFunc
        {
            Q = q,
            Filter = filter,
            MinDate = minDate,
            MaxDate = maxDate,
            OffsetRate = offsetRate,
            OffsetPeer = offsetPeer,
            OffsetId = offsetId,
            Limit = limit,
            BroadcastsOnly = broadcastsOnly,
            GroupsOnly = groupsOnly,
            UsersOnly = usersOnly,
            FolderId = folderId,
            Community = community,
        };
        return _client.CallAsync(req, ct);
    }
}
