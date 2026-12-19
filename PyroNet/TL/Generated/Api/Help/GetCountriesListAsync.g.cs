using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class HelpApi
{
    public Task<IHelpCountriesList> GetCountriesListAsync(string langCode, int hash, CancellationToken ct = default)
    {
        var req = new HelpGetCountriesListFunc
        {
            LangCode = langCode,
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
