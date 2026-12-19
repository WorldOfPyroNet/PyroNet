using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class LangpackApi
{
    public Task<ILangPackLanguage> GetLanguageAsync(string langPack, string langCode, CancellationToken ct = default)
    {
        var req = new LangpackGetLanguageFunc
        {
            LangPack = langPack,
            LangCode = langCode,
        };
        return _client.CallAsync(req, ct);
    }
}
