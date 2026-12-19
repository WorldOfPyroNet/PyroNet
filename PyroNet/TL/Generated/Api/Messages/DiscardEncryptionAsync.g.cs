using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> DiscardEncryptionAsync(int chatId, bool deleteHistory = false, CancellationToken ct = default)
    {
        var req = new MessagesDiscardEncryptionFunc
        {
            ChatId = chatId,
            DeleteHistory = deleteHistory,
        };
        return _client.CallAsync(req, ct);
    }
}
