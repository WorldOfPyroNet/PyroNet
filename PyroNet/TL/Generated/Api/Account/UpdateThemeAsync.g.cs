using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<ITheme> UpdateThemeAsync(string format, IInputTheme theme, string? slug = null, string? title = null, IInputDocument? document = null, List<IInputThemeSettings>? settings = null, CancellationToken ct = default)
    {
        var req = new AccountUpdateThemeFunc
        {
            Format = format,
            Theme = theme,
            Slug = slug,
            Title = title,
            Document = document,
            Settings = settings,
        };
        return _client.CallAsync(req, ct);
    }
}
