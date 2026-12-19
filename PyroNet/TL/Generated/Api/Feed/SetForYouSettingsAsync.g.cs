using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class FeedApi
{
    public Task<IFeedSettings> SetForYouSettingsAsync(string? translateToLang = null, List<string>? doNotTranslateLangs = null, CancellationToken ct = default)
    {
        var req = new FeedSetForYouSettingsFunc
        {
            TranslateToLang = translateToLang,
            DoNotTranslateLangs = doNotTranslateLangs,
        };
        return _client.CallAsync(req, ct);
    }
}
