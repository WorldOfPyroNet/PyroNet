using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PhoneApi
{
    public Task<IPhonePhoneCall> RequestCallAsync(IInputUser userId, int randomId, byte[] gAHash, IPhoneCallProtocol protocol, bool video = false, CancellationToken ct = default)
    {
        var req = new PhoneRequestCallFunc
        {
            UserId = userId,
            RandomId = randomId,
            GAHash = gAHash,
            Protocol = protocol,
            Video = video,
        };
        return _client.CallAsync(req, ct);
    }
}
