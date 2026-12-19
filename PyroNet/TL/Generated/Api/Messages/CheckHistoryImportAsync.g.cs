using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesHistoryImportParsed> CheckHistoryImportAsync(string importHead, CancellationToken ct = default)
    {
        var req = new MessagesCheckHistoryImportFunc
        {
            ImportHead = importHead,
        };
        return _client.CallAsync(req, ct);
    }
}
