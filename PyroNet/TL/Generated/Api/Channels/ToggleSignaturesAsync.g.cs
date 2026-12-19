using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChannelsApi
{
    public Task<IUpdates> ToggleSignaturesAsync(IInputChannel channel, bool signaturesEnabled = false, bool profilesEnabled = false, CancellationToken ct = default)
    {
        var req = new ChannelsToggleSignaturesFunc
        {
            Channel = channel,
            SignaturesEnabled = signaturesEnabled,
            ProfilesEnabled = profilesEnabled,
        };
        return _client.CallAsync(req, ct);
    }
}
