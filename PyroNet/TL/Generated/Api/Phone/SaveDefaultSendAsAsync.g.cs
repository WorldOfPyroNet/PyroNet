using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PhoneApi
{
    public Task<bool> SaveDefaultSendAsAsync(IInputGroupCall call, IInputPeer sendAs, CancellationToken ct = default)
    {
        var req = new PhoneSaveDefaultSendAsFunc
        {
            Call = call,
            SendAs = sendAs,
        };
        return _client.CallAsync(req, ct);
    }
}
