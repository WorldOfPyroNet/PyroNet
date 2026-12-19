using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PhoneApi
{
    public Task<IPhonePhoneCall> AcceptCallAsync(IInputPhoneCall peer, byte[] gB, IPhoneCallProtocol protocol, CancellationToken ct = default)
    {
        var req = new PhoneAcceptCallFunc
        {
            Peer = peer,
            GB = gB,
            Protocol = protocol,
        };
        return _client.CallAsync(req, ct);
    }
}
