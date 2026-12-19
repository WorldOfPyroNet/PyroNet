using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PhoneApi
{
    public Task<IPhoneGroupParticipants> GetGroupParticipantsAsync(IInputGroupCall call, List<IInputPeer> ids, List<int> sources, string offset, int limit, CancellationToken ct = default)
    {
        var req = new PhoneGetGroupParticipantsFunc
        {
            Call = call,
            Ids = ids,
            Sources = sources,
            Offset = offset,
            Limit = limit,
        };
        return _client.CallAsync(req, ct);
    }
}
