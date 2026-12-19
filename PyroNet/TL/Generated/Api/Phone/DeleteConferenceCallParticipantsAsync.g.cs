using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PhoneApi
{
    public Task<IUpdates> DeleteConferenceCallParticipantsAsync(IInputGroupCall call, List<long> ids, byte[] block, bool onlyLeft = false, bool kick = false, CancellationToken ct = default)
    {
        var req = new PhoneDeleteConferenceCallParticipantsFunc
        {
            Call = call,
            Ids = ids,
            Block = block,
            OnlyLeft = onlyLeft,
            Kick = kick,
        };
        return _client.CallAsync(req, ct);
    }
}
