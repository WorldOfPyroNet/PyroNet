using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PhoneApi
{
    public Task<bool> SaveDefaultGroupCallJoinAsAsync(IInputPeer peer, IInputPeer joinAs, CancellationToken ct = default)
    {
        var req = new PhoneSaveDefaultGroupCallJoinAsFunc
        {
            Peer = peer,
            JoinAs = joinAs,
        };
        return _client.CallAsync(req, ct);
    }
}
