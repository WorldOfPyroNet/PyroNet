using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IUpdates> EditChatPhotoAsync(long chatId, IInputChatPhoto photo, CancellationToken ct = default)
    {
        var req = new MessagesEditChatPhotoFunc
        {
            ChatId = chatId,
            Photo = photo,
        };
        return _client.CallAsync(req, ct);
    }
}
