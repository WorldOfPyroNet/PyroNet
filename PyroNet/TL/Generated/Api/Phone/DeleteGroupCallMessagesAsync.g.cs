using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PhoneApi
{
    public Task<IUpdates> DeleteGroupCallMessagesAsync(IInputGroupCall call, List<int> messages, bool reportSpam = false, CancellationToken ct = default)
    {
        var req = new PhoneDeleteGroupCallMessagesFunc
        {
            Call = call,
            Messages = messages,
            ReportSpam = reportSpam,
        };
        return _client.CallAsync(req, ct);
    }
}
