using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChannelsApi
{
    public Task<IMessagesAffectedHistory> DeleteParticipantHistoryAsync(IInputChannel channel, IInputPeer participant, CancellationToken ct = default)
    {
        var req = new ChannelsDeleteParticipantHistoryFunc
        {
            Channel = channel,
            Participant = participant,
        };
        return _client.CallAsync(req, ct);
    }
}
