using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PhoneApi
{
    public Task<IUpdates> ToggleGroupCallSettingsAsync(IInputGroupCall call, bool resetInviteHash = false, bool? joinMuted = null, bool? messagesEnabled = null, long? sendPaidMessagesStars = null, CancellationToken ct = default)
    {
        var req = new PhoneToggleGroupCallSettingsFunc
        {
            Call = call,
            ResetInviteHash = resetInviteHash,
            JoinMuted = joinMuted,
            MessagesEnabled = messagesEnabled,
            SendPaidMessagesStars = sendPaidMessagesStars,
        };
        return _client.CallAsync(req, ct);
    }
}
