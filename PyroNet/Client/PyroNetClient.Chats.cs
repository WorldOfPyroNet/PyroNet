using PyroNet.TL.Schema;

namespace PyroNet;

public sealed partial class PyroNetClient
{
    public async Task<IMessagesDialogs> GetDialogsAsync(int limit = 20, int offsetDate = 0, CancellationToken ct = default)
    {
        var dialogs = await Api.Messages.GetDialogsAsync(
            offsetDate: offsetDate,
            offsetId: 0,
            offsetPeer: new InputPeerEmpty(),
            limit: limit,
            hash: 0,
            ct: ct);

        if (dialogs is MessagesDialogs d)
        {
            CachePeers(d.Users, d.Chats);
        }
        else if (dialogs is MessagesDialogsSlice s)
        {
            CachePeers(s.Users, s.Chats);
        }

        return dialogs;
    }

    public Task<IMessagesChatFull> GetChatAsync(long chatId, CancellationToken ct = default)
    {
        const long channelPrefix = -1000000000000;
        if (chatId < channelPrefix)
            return Api.Channels.GetFullChannelAsync(ResolveInputChannel(chatId), ct);

        return Api.Messages.GetFullChatAsync(-chatId, ct);
    }

    public Task<IMessagesChatInviteJoinResult> JoinChannelAsync(long chatId, CancellationToken ct = default)
        => Api.Channels.JoinChannelAsync(ResolveInputChannel(chatId), ct: ct);

    public Task<IUpdates> LeaveChannelAsync(long chatId, CancellationToken ct = default)
        => Api.Channels.LeaveChannelAsync(ResolveInputChannel(chatId), ct);

    public Task<IMessagesChatInviteJoinResult> ImportChatInviteAsync(string inviteHash, CancellationToken ct = default)
        => Api.Messages.ImportChatInviteAsync(inviteHash.TrimStart('+'), ct);

    public Task<IUpdates> SetChatTitleAsync(long chatId, string title, CancellationToken ct = default)
    {
        const long channelPrefix = -1000000000000;
        if (chatId < channelPrefix)
            return Api.Channels.EditTitleAsync(ResolveInputChannel(chatId), title, ct);

        return Api.Messages.EditChatTitleAsync(-chatId, title, ct);
    }

    private void CachePeers(IEnumerable<IUser> users, IEnumerable<IChat> chats)
    {
        foreach (var u in users)
        {
            if (u is User user && user.AccessHash.HasValue)
                CacheUserAccessHash(user.Id, user.AccessHash.Value);
        }
        foreach (var c in chats)
        {
            if (c is Channel ch && ch.AccessHash.HasValue)
                CacheChannelAccessHash(ch.Id, ch.AccessHash.Value);
        }
    }
}
