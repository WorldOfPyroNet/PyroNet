using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IUser> UpdateProfileAsync(string? firstName = null, string? lastName = null, string? about = null, CancellationToken ct = default)
    {
        var req = new AccountUpdateProfileFunc
        {
            FirstName = firstName,
            LastName = lastName,
            About = about,
        };
        return _client.CallAsync(req, ct);
    }
}
