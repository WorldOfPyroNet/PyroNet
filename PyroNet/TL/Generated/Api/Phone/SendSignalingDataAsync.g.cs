using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PhoneApi
{
    public Task<bool> SendSignalingDataAsync(IInputPhoneCall peer, byte[] data, CancellationToken ct = default)
    {
        var req = new PhoneSendSignalingDataFunc
        {
            Peer = peer,
            Data = data,
        };
        return _client.CallAsync(req, ct);
    }
}
