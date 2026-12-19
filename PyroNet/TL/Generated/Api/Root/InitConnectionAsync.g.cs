using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PyroNetApi
{
    public Task<ITLObject> InitConnectionAsync(int apiId, string deviceModel, string systemVersion, string appVersion, string systemLangCode, string langPack, string langCode, ITLObject query, IInputClientProxy? proxy = null, IJSONValue? @params = null, CancellationToken ct = default)
    {
        var req = new InitConnectionFunc
        {
            ApiId = apiId,
            DeviceModel = deviceModel,
            SystemVersion = systemVersion,
            AppVersion = appVersion,
            SystemLangCode = systemLangCode,
            LangPack = langPack,
            LangCode = langCode,
            Query = query,
            Proxy = proxy,
            Params = @params,
        };
        return _client.CallAsync(req, ct);
    }
}
