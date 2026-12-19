using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PhoneApi
{
    public Task<IUpdates> JoinGroupCallAsync(IInputGroupCall call, IInputPeer joinAs, IDataJSON @params, bool muted = false, bool videoStopped = false, string? inviteHash = null, byte[]? publicKey = null, byte[]? block = null, CancellationToken ct = default)
    {
        var req = new PhoneJoinGroupCallFunc
        {
            Call = call,
            JoinAs = joinAs,
            Params = @params,
            Muted = muted,
            VideoStopped = videoStopped,
            InviteHash = inviteHash,
            PublicKey = publicKey,
            Block = block,
        };
        return _client.CallAsync(req, ct);
    }
}
