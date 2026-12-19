using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class LangpackApi
{
    public Task<List<ILangPackLanguage>> GetLanguagesAsync(string langPack, CancellationToken ct = default)
    {
        var req = new LangpackGetLanguagesFunc
        {
            LangPack = langPack,
        };
        return _client.CallAsync(req, ct);
    }
}
