using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IUpdates> GetNotifyExceptionsAsync(bool compareSound = false, bool compareStories = false, IInputNotifyPeer? peer = null, CancellationToken ct = default)
    {
        var req = new AccountGetNotifyExceptionsFunc
        {
            CompareSound = compareSound,
            CompareStories = compareStories,
            Peer = peer,
        };
        return _client.CallAsync(req, ct);
    }
}
