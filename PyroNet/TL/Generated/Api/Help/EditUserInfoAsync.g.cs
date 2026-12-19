using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class HelpApi
{
    public Task<IHelpUserInfo> EditUserInfoAsync(IInputUser userId, string message, List<IMessageEntity> entities, CancellationToken ct = default)
    {
        var req = new HelpEditUserInfoFunc
        {
            UserId = userId,
            Message = message,
            Entities = entities,
        };
        return _client.CallAsync(req, ct);
    }
}
