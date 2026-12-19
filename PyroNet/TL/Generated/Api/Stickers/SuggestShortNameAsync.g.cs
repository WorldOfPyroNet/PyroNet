using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class StickersApi
{
    public Task<IStickersSuggestedShortName> SuggestShortNameAsync(string title, CancellationToken ct = default)
    {
        var req = new StickersSuggestShortNameFunc
        {
            Title = title,
        };
        return _client.CallAsync(req, ct);
    }
}
