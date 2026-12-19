using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AuthApi
{
    public Task<bool> RequestFirebaseSmsAsync(string phoneNumber, string phoneCodeHash, string? safetyNetToken = null, string? playIntegrityToken = null, string? iosPushSecret = null, CancellationToken ct = default)
    {
        var req = new AuthRequestFirebaseSmsFunc
        {
            PhoneNumber = phoneNumber,
            PhoneCodeHash = phoneCodeHash,
            SafetyNetToken = safetyNetToken,
            PlayIntegrityToken = playIntegrityToken,
            IosPushSecret = iosPushSecret,
        };
        return _client.CallAsync(req, ct);
    }
}
