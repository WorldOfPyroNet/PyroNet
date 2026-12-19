using PyroNet.TL.Schema;

namespace PyroNet;

public sealed partial class PyroNetClient
{
    public async Task<IUsersUserFull> GetMeAsync(CancellationToken ct = default)
    {
        var full = await Api.Users.GetFullUserAsync(new InputUserSelf(), ct);
        return full;
    }

    public Task<IUsersUserFull> GetFullUserAsync(long userId, CancellationToken ct = default)
        => Api.Users.GetFullUserAsync(ResolveInputUser(userId), ct);

    public Task<List<IUser>> GetUsersAsync(IEnumerable<long> userIds, CancellationToken ct = default)
    {
        var inputs = userIds.Select(ResolveInputUser).ToList();
        return Api.Users.GetUsersAsync(inputs, ct);
    }

    public async Task<IContactsResolvedPeer> ResolveUsernameAsync(string username, CancellationToken ct = default)
    {
        var clean = username.TrimStart('@');
        var resolved = await Api.Contacts.ResolveUsernameAsync(clean, ct: ct);
        if (resolved is ContactsResolvedPeer p)
        {
            foreach (var u in p.Users)
            {
                if (u is User user && user.AccessHash.HasValue)
                    CacheUserAccessHash(user.Id, user.AccessHash.Value);
            }
            foreach (var c in p.Chats)
            {
                if (c is Channel ch && ch.AccessHash.HasValue)
                    CacheChannelAccessHash(ch.Id, ch.AccessHash.Value);
            }
        }
        return resolved;
    }
}
