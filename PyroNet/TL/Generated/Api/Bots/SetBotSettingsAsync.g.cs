using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class BotsApi
{
    public Task<IUser> SetBotSettingsAsync(IInputUser? bot = null, bool? inlineMode = null, string? inlinePlaceholder = null, bool? inlineGeo = null, int? inlineFeedback = null, bool? nochats = null, bool? chatHistory = null, bool? business = null, bool? canManageBots = null, bool? guestchat = null, bool? guard = null, bool? forumView = null, bool? forumCanManageTopics = null, bool? forumSidebar = null, bool? botToBotCommunicationMode = null, string? callbackMode = null, CancellationToken ct = default)
    {
        var req = new BotsSetBotSettingsFunc
        {
            Bot = bot,
            InlineMode = inlineMode,
            InlinePlaceholder = inlinePlaceholder,
            InlineGeo = inlineGeo,
            InlineFeedback = inlineFeedback,
            Nochats = nochats,
            ChatHistory = chatHistory,
            Business = business,
            CanManageBots = canManageBots,
            Guestchat = guestchat,
            Guard = guard,
            ForumView = forumView,
            ForumCanManageTopics = forumCanManageTopics,
            ForumSidebar = forumSidebar,
            BotToBotCommunicationMode = botToBotCommunicationMode,
            CallbackMode = callbackMode,
        };
        return _client.CallAsync(req, ct);
    }
}
