using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChannelsApi
{
    public Task<IChannelsChannelParticipant> GetParticipantAsync(IInputChannel channel, IInputPeer participant, CancellationToken ct = default)
    {
        var req = new ChannelsGetParticipantFunc
        {
            Channel = channel,
            Participant = participant,
        };
        return _client.CallAsync(req, ct);
    }
}
