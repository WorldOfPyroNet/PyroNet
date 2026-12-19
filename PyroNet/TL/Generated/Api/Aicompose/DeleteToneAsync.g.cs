using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AicomposeApi
{
    public Task<bool> DeleteToneAsync(IInputAiComposeTone tone, CancellationToken ct = default)
    {
        var req = new AicomposeDeleteToneFunc
        {
            Tone = tone,
        };
        return _client.CallAsync(req, ct);
    }
}
