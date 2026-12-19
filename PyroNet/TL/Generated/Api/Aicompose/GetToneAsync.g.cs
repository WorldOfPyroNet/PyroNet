using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AicomposeApi
{
    public Task<IAicomposeTones> GetToneAsync(IInputAiComposeTone tone, CancellationToken ct = default)
    {
        var req = new AicomposeGetToneFunc
        {
            Tone = tone,
        };
        return _client.CallAsync(req, ct);
    }
}
