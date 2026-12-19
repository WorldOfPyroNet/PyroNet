using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PhoneApi
{
    public Task<IUpdates> JoinGroupCallPresentationAsync(IInputGroupCall call, IDataJSON @params, CancellationToken ct = default)
    {
        var req = new PhoneJoinGroupCallPresentationFunc
        {
            Call = call,
            Params = @params,
        };
        return _client.CallAsync(req, ct);
    }
}
