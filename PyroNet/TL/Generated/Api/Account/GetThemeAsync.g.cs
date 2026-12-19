using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<ITheme> GetThemeAsync(string format, IInputTheme theme, CancellationToken ct = default)
    {
        var req = new AccountGetThemeFunc
        {
            Format = format,
            Theme = theme,
        };
        return _client.CallAsync(req, ct);
    }
}
