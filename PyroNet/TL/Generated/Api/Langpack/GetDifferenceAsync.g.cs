using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class LangpackApi
{
    public Task<ILangPackDifference> GetDifferenceAsync(string langPack, string langCode, int fromVersion, CancellationToken ct = default)
    {
        var req = new LangpackGetDifferenceFunc
        {
            LangPack = langPack,
            LangCode = langCode,
            FromVersion = fromVersion,
        };
        return _client.CallAsync(req, ct);
    }
}
