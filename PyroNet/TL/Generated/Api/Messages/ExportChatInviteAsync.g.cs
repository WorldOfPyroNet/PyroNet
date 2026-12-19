using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IExportedChatInvite> ExportChatInviteAsync(IInputPeer peer, bool legacyRevokePermanent = false, bool requestNeeded = false, int? expireDate = null, int? usageLimit = null, string? title = null, IStarsSubscriptionPricing? subscriptionPricing = null, CancellationToken ct = default)
    {
        var req = new MessagesExportChatInviteFunc
        {
            Peer = peer,
            LegacyRevokePermanent = legacyRevokePermanent,
            RequestNeeded = requestNeeded,
            ExpireDate = expireDate,
            UsageLimit = usageLimit,
            Title = title,
            SubscriptionPricing = subscriptionPricing,
        };
        return _client.CallAsync(req, ct);
    }
}
