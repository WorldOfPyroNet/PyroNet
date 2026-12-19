using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class LangpackApi
{
    public Task<List<ILangPackString>> GetStringsAsync(string langPack, string langCode, List<string> keys, CancellationToken ct = default)
    {
        var req = new LangpackGetStringsFunc
        {
            LangPack = langPack,
            LangCode = langCode,
            Keys = keys,
        };
        return _client.CallAsync(req, ct);
    }
}
