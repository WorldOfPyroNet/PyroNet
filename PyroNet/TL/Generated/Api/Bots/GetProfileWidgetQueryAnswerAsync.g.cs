using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class BotsApi
{
    public Task<IMessagesBotWidgetQueryAnswer> GetProfileWidgetQueryAnswerAsync(IInputUser bot, IWidgetQueryType queryType, byte[] data, CancellationToken ct = default)
    {
        var req = new BotsGetProfileWidgetQueryAnswerFunc
        {
            Bot = bot,
            QueryType = queryType,
            Data = data,
        };
        return _client.CallAsync(req, ct);
    }
}
