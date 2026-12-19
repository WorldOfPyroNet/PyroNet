using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class FragmentApi
{
    public Task<IFragmentCollectibleInfo> GetCollectibleInfoAsync(IInputCollectible collectible, CancellationToken ct = default)
    {
        var req = new FragmentGetCollectibleInfoFunc
        {
            Collectible = collectible,
        };
        return _client.CallAsync(req, ct);
    }
}
