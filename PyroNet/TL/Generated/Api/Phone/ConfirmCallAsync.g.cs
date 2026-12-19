using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PhoneApi
{
    public Task<IPhonePhoneCall> ConfirmCallAsync(IInputPhoneCall peer, byte[] gA, long keyFingerprint, IPhoneCallProtocol protocol, CancellationToken ct = default)
    {
        var req = new PhoneConfirmCallFunc
        {
            Peer = peer,
            GA = gA,
            KeyFingerprint = keyFingerprint,
            Protocol = protocol,
        };
        return _client.CallAsync(req, ct);
    }
}
