using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PhoneApi
{
    public Task<bool> SaveCallLogAsync(IInputPhoneCall peer, IInputFile file, CancellationToken ct = default)
    {
        var req = new PhoneSaveCallLogFunc
        {
            Peer = peer,
            File = file,
        };
        return _client.CallAsync(req, ct);
    }
}
