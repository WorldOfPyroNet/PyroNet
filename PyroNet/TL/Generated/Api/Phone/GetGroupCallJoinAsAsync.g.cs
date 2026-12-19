using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PhoneApi
{
    public Task<IPhoneJoinAsPeers> GetGroupCallJoinAsAsync(IInputPeer peer, CancellationToken ct = default)
    {
        var req = new PhoneGetGroupCallJoinAsFunc
        {
            Peer = peer,
        };
        return _client.CallAsync(req, ct);
    }
}
