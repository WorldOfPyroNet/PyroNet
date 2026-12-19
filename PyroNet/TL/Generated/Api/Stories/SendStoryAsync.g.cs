using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class StoriesApi
{
    public Task<IUpdates> SendStoryAsync(IInputPeer peer, IInputMedia media, List<IInputPrivacyRule> privacyRules, long randomId, bool pinned = false, bool noforwards = false, bool fwdModified = false, List<IMediaArea>? mediaAreas = null, string? caption = null, List<IMessageEntity>? entities = null, int? period = null, IInputPeer? fwdFromId = null, int? fwdFromStory = null, List<int>? albums = null, IInputDocument? music = null, CancellationToken ct = default)
    {
        var req = new StoriesSendStoryFunc
        {
            Peer = peer,
            Media = media,
            PrivacyRules = privacyRules,
            RandomId = randomId,
            Pinned = pinned,
            Noforwards = noforwards,
            FwdModified = fwdModified,
            MediaAreas = mediaAreas,
            Caption = caption,
            Entities = entities,
            Period = period,
            FwdFromId = fwdFromId,
            FwdFromStory = fwdFromStory,
            Albums = albums,
            Music = music,
        };
        return _client.CallAsync(req, ct);
    }
}
