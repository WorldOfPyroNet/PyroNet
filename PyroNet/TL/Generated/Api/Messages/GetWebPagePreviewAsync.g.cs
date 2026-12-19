using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesWebPagePreview> GetWebPagePreviewAsync(string message, List<IMessageEntity>? entities = null, CancellationToken ct = default)
    {
        var req = new MessagesGetWebPagePreviewFunc
        {
            Message = message,
            Entities = entities,
        };
        return _client.CallAsync(req, ct);
    }
}
