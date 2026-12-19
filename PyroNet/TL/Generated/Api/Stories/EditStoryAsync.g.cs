using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class StoriesApi
{
    public Task<IUpdates> EditStoryAsync(IInputPeer peer, int id, IInputMedia? media = null, List<IMediaArea>? mediaAreas = null, string? caption = null, List<IMessageEntity>? entities = null, List<IInputPrivacyRule>? privacyRules = null, IInputDocument? music = null, CancellationToken ct = default)
    {
        var req = new StoriesEditStoryFunc
        {
            Peer = peer,
            Id = id,
            Media = media,
            MediaAreas = mediaAreas,
            Caption = caption,
            Entities = entities,
            PrivacyRules = privacyRules,
            Music = music,
        };
        return _client.CallAsync(req, ct);
    }
}
