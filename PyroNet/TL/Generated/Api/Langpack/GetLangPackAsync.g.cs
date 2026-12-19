using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class LangpackApi
{
    public Task<ILangPackDifference> GetLangPackAsync(string langPack, string langCode, CancellationToken ct = default)
    {
        var req = new LangpackGetLangPackFunc
        {
            LangPack = langPack,
            LangCode = langCode,
        };
        return _client.CallAsync(req, ct);
    }
}
