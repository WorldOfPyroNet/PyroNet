using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PhoneApi
{
    public Task<bool> SaveCallDebugAsync(IInputPhoneCall peer, IDataJSON debug, CancellationToken ct = default)
    {
        var req = new PhoneSaveCallDebugFunc
        {
            Peer = peer,
            Debug = debug,
        };
        return _client.CallAsync(req, ct);
    }
}
