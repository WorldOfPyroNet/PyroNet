using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IUpdates> ToggleSuggestedPostApprovalAsync(IInputPeer peer, int msgId, bool reject = false, int? scheduleDate = null, string? rejectComment = null, CancellationToken ct = default)
    {
        var req = new MessagesToggleSuggestedPostApprovalFunc
        {
            Peer = peer,
            MsgId = msgId,
            Reject = reject,
            ScheduleDate = scheduleDate,
            RejectComment = rejectComment,
        };
        return _client.CallAsync(req, ct);
    }
}
