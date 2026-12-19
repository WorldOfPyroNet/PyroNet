using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesInvitedUsers> CreateChatAsync(List<IInputUser> users, string title, int? ttlPeriod = null, CancellationToken ct = default)
    {
        var req = new MessagesCreateChatFunc
        {
            Users = users,
            Title = title,
            TtlPeriod = ttlPeriod,
        };
        return _client.CallAsync(req, ct);
    }
}
