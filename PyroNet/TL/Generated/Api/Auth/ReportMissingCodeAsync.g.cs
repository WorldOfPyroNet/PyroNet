using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AuthApi
{
    public Task<bool> ReportMissingCodeAsync(string phoneNumber, string phoneCodeHash, string mnc, CancellationToken ct = default)
    {
        var req = new AuthReportMissingCodeFunc
        {
            PhoneNumber = phoneNumber,
            PhoneCodeHash = phoneCodeHash,
            Mnc = mnc,
        };
        return _client.CallAsync(req, ct);
    }
}
