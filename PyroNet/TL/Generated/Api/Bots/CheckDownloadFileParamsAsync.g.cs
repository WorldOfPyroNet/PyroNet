using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class BotsApi
{
    public Task<bool> CheckDownloadFileParamsAsync(IInputUser bot, string fileName, string url, CancellationToken ct = default)
    {
        var req = new BotsCheckDownloadFileParamsFunc
        {
            Bot = bot,
            FileName = fileName,
            Url = url,
        };
        return _client.CallAsync(req, ct);
    }
}
