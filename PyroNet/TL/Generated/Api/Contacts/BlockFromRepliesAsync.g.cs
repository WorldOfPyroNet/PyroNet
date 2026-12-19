using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ContactsApi
{
    public Task<IUpdates> BlockFromRepliesAsync(int msgId, bool deleteMessage = false, bool deleteHistory = false, bool reportSpam = false, CancellationToken ct = default)
    {
        var req = new ContactsBlockFromRepliesFunc
        {
            MsgId = msgId,
            DeleteMessage = deleteMessage,
            DeleteHistory = deleteHistory,
            ReportSpam = reportSpam,
        };
        return _client.CallAsync(req, ct);
    }
}
