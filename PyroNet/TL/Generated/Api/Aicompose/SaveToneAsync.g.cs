using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AicomposeApi
{
    public Task<bool> SaveToneAsync(IInputAiComposeTone tone, bool unsave, CancellationToken ct = default)
    {
        var req = new AicomposeSaveToneFunc
        {
            Tone = tone,
            Unsave = unsave,
        };
        return _client.CallAsync(req, ct);
    }
}
