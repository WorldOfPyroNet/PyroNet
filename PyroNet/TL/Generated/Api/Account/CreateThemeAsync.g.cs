using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<ITheme> CreateThemeAsync(string slug, string title, IInputDocument? document = null, List<IInputThemeSettings>? settings = null, CancellationToken ct = default)
    {
        var req = new AccountCreateThemeFunc
        {
            Slug = slug,
            Title = title,
            Document = document,
            Settings = settings,
        };
        return _client.CallAsync(req, ct);
    }
}
