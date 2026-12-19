using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PhoneApi
{
    public Task<IUpdates> CreateConferenceCallAsync(int randomId, bool muted = false, bool videoStopped = false, bool join = false, byte[]? publicKey = null, byte[]? block = null, IDataJSON? @params = null, CancellationToken ct = default)
    {
        var req = new PhoneCreateConferenceCallFunc
        {
            RandomId = randomId,
            Muted = muted,
            VideoStopped = videoStopped,
            Join = join,
            PublicKey = publicKey,
            Block = block,
            Params = @params,
        };
        return _client.CallAsync(req, ct);
    }
}
