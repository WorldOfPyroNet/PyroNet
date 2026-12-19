using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ContactsApi
{
    public Task<IContactsTopPeers> GetTopPeersAsync(int offset, int limit, long hash, bool correspondents = false, bool botsPm = false, bool botsInline = false, bool phoneCalls = false, bool forwardUsers = false, bool forwardChats = false, bool groups = false, bool channels = false, bool botsApp = false, bool botsGuestchat = false, CancellationToken ct = default)
    {
        var req = new ContactsGetTopPeersFunc
        {
            Offset = offset,
            Limit = limit,
            Hash = hash,
            Correspondents = correspondents,
            BotsPm = botsPm,
            BotsInline = botsInline,
            PhoneCalls = phoneCalls,
            ForwardUsers = forwardUsers,
            ForwardChats = forwardChats,
            Groups = groups,
            Channels = channels,
            BotsApp = botsApp,
            BotsGuestchat = botsGuestchat,
        };
        return _client.CallAsync(req, ct);
    }
}
