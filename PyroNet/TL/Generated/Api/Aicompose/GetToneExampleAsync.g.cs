using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AicomposeApi
{
    public Task<IAiComposeToneExample> GetToneExampleAsync(IInputAiComposeTone tone, int num, CancellationToken ct = default)
    {
        var req = new AicomposeGetToneExampleFunc
        {
            Tone = tone,
            Num = num,
        };
        return _client.CallAsync(req, ct);
    }
}
