using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PhoneApi
{
    public Task<IDataJSON> GetCallConfigAsync(CancellationToken ct = default)
    {
        var req = new PhoneGetCallConfigFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
