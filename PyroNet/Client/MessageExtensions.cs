using PyroNet.TL;
using PyroNet.TL.Schema;

namespace PyroNet;

public static class MessageExtensions
{
    public static Task<IUpdates> ReplyAsync(
        this PyroNet.TL.Message message,
        PyroNetClient client,
        string text,
        bool disableWebPagePreview = false,
        CancellationToken ct = default)
        => client.SendMessageAsync(
            chatId: message.Chat.Id,
            text: text,
            replyToMessageId: message.Id,
            disableWebPagePreview: disableWebPagePreview,
            ct: ct);

    public static Task<IUpdates> EditAsync(
        this PyroNet.TL.Message message,
        PyroNetClient client,
        string text,
        bool disableWebPagePreview = false,
        CancellationToken ct = default)
        => client.EditMessageTextAsync(message.Chat.Id, message.Id, text, disableWebPagePreview, ct);

    public static Task<IMessagesAffectedMessages> DeleteAsync(
        this PyroNet.TL.Message message,
        PyroNetClient client,
        bool revoke = true,
        CancellationToken ct = default)
        => client.DeleteChatMessagesAsync(message.Chat.Id, [message.Id], revoke, ct);

    public static Task<IUpdates> PinAsync(
        this PyroNet.TL.Message message,
        PyroNetClient client,
        bool silent = false,
        CancellationToken ct = default)
        => client.PinChatMessageAsync(message.Chat.Id, message.Id, silent, ct: ct);
}
