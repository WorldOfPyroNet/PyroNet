using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PhoneApi
{
    public Task<bool> SendGroupCallEncryptedMessageAsync(IInputGroupCall call, byte[] encryptedMessage, CancellationToken ct = default)
    {
        var req = new PhoneSendGroupCallEncryptedMessageFunc
        {
            Call = call,
            EncryptedMessage = encryptedMessage,
        };
        return _client.CallAsync(req, ct);
    }
}
