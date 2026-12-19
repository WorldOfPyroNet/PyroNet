using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class UsersApi
{
    public Task<IUpdates> SuggestBirthdayAsync(IInputUser id, IBirthday birthday, CancellationToken ct = default)
    {
        var req = new UsersSuggestBirthdayFunc
        {
            Id = id,
            Birthday = birthday,
        };
        return _client.CallAsync(req, ct);
    }
}
