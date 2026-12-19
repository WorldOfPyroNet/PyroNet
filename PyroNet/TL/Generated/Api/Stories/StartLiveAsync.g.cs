using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class StoriesApi
{
    public Task<IUpdates> StartLiveAsync(IInputPeer peer, List<IInputPrivacyRule> privacyRules, long randomId, bool pinned = false, bool noforwards = false, bool rtmpStream = false, string? caption = null, List<IMessageEntity>? entities = null, bool? messagesEnabled = null, long? sendPaidMessagesStars = null, CancellationToken ct = default)
    {
        var req = new StoriesStartLiveFunc
        {
            Peer = peer,
            PrivacyRules = privacyRules,
            RandomId = randomId,
            Pinned = pinned,
            Noforwards = noforwards,
            RtmpStream = rtmpStream,
            Caption = caption,
            Entities = entities,
            MessagesEnabled = messagesEnabled,
            SendPaidMessagesStars = sendPaidMessagesStars,
        };
        return _client.CallAsync(req, ct);
    }
}
