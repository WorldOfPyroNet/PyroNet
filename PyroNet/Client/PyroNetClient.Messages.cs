using PyroNet.TL.Schema;

namespace PyroNet;

public sealed partial class PyroNetClient
{
    public Task<IUpdates> SendMessageAsync(
        long chatId,
        string text,
        int? replyToMessageId = null,
        bool disableWebPagePreview = false,
        bool silent = false,
        CancellationToken ct = default)
    {
        IInputReplyTo? replyTo = replyToMessageId.HasValue
            ? new InputReplyToMessage { ReplyToMsgId = replyToMessageId.Value }
            : null;

        return Api.Messages.SendMessageAsync(
            peer: ResolvePeer(chatId),
            message: text,
            randomId: RandomInt64(),
            noWebpage: disableWebPagePreview,
            silent: silent,
            replyTo: replyTo,
            ct: ct);
    }

    public Task<IUpdates> EditMessageTextAsync(
        long chatId,
        int messageId,
        string text,
        bool disableWebPagePreview = false,
        CancellationToken ct = default)
        => Api.Messages.EditMessageAsync(
            peer: ResolvePeer(chatId),
            id: messageId,
            noWebpage: disableWebPagePreview,
            message: text,
            ct: ct);

    public Task<IMessagesAffectedMessages> DeleteChatMessagesAsync(
        long chatId,
        IEnumerable<int> messageIds,
        bool revoke = true,
        CancellationToken ct = default)
    {
        var ids = messageIds.ToList();
        const long channelPrefix = -1000000000000;
        if (chatId < channelPrefix)
            return Api.Channels.DeleteMessagesAsync(ResolveInputChannel(chatId), ids, ct);

        return Api.Messages.DeleteMessagesAsync(ids, revoke: revoke, ct: ct);
    }

    public Task<IUpdates> ForwardMessagesAsync(
        long toChatId,
        long fromChatId,
        IEnumerable<int> messageIds,
        bool silent = false,
        bool dropAuthor = false,
        CancellationToken ct = default)
    {
        var ids = messageIds.ToList();
        var randomIds = ids.Select(_ => RandomInt64()).ToList();
        return Api.Messages.ForwardMessagesAsync(
            fromPeer: ResolvePeer(fromChatId),
            id: ids,
            randomId: randomIds,
            toPeer: ResolvePeer(toChatId),
            silent: silent,
            dropAuthor: dropAuthor,
            ct: ct);
    }

    public Task<IUpdates> PinChatMessageAsync(
        long chatId,
        int messageId,
        bool silent = false,
        bool pmOneside = false,
        CancellationToken ct = default)
        => Api.Messages.UpdatePinnedMessageAsync(
            peer: ResolvePeer(chatId),
            id: messageId,
            silent: silent,
            pmOneside: pmOneside,
            ct: ct);

    public Task<IUpdates> UnpinChatMessageAsync(long chatId, int messageId, CancellationToken ct = default)
        => Api.Messages.UpdatePinnedMessageAsync(
            peer: ResolvePeer(chatId),
            id: messageId,
            unpin: true,
            ct: ct);

    public Task<IMessagesMessages> GetChatHistoryAsync(
        long chatId,
        int limit = 20,
        int offsetId = 0,
        int offsetDate = 0,
        CancellationToken ct = default)
        => Api.Messages.GetHistoryAsync(
            peer: ResolvePeer(chatId),
            offsetId: offsetId,
            offsetDate: offsetDate,
            addOffset: 0,
            limit: limit,
            maxId: 0,
            minId: 0,
            hash: 0,
            ct: ct);

    public Task<bool> AnswerCallbackAsync(
        long queryId,
        string? text = null,
        bool showAlert = false,
        string? url = null,
        int cacheTime = 0,
        CancellationToken ct = default)
        => Api.Messages.SetBotCallbackAnswerAsync(
            queryId: queryId,
            cacheTime: cacheTime,
            alert: showAlert,
            message: text,
            url: url,
            ct: ct);
}
