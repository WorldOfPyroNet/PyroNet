using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IAccountChatThemes> GetUniqueGiftChatThemesAsync(string offset, int limit, long hash, CancellationToken ct = default)
    {
        var req = new AccountGetUniqueGiftChatThemesFunc
        {
            Offset = offset,
            Limit = limit,
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
