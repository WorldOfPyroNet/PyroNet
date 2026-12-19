using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PhoneApi
{
    public Task<IUpdates> SendGroupCallMessageAsync(IInputGroupCall call, long randomId, ITextWithEntities message, long? allowPaidStars = null, IInputPeer? sendAs = null, CancellationToken ct = default)
    {
        var req = new PhoneSendGroupCallMessageFunc
        {
            Call = call,
            RandomId = randomId,
            Message = message,
            AllowPaidStars = allowPaidStars,
            SendAs = sendAs,
        };
        return _client.CallAsync(req, ct);
    }
}
