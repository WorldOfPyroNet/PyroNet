using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChannelsApi
{
    public Task<IUpdates> EditPhotoAsync(IInputChannel channel, IInputChatPhoto photo, CancellationToken ct = default)
    {
        var req = new ChannelsEditPhotoFunc
        {
            Channel = channel,
            Photo = photo,
        };
        return _client.CallAsync(req, ct);
    }
}
