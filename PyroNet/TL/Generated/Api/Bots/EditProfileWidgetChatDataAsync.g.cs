using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class BotsApi
{
    public Task<bool> EditProfileWidgetChatDataAsync(IInputUser userId, string chatData, CancellationToken ct = default)
    {
        var req = new BotsEditProfileWidgetChatDataFunc
        {
            UserId = userId,
            ChatData = chatData,
        };
        return _client.CallAsync(req, ct);
    }
}
