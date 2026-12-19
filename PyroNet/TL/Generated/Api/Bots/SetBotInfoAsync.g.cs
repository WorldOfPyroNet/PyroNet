using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class BotsApi
{
    public Task<bool> SetBotInfoAsync(string langCode, IInputUser? bot = null, string? name = null, string? about = null, string? description = null, CancellationToken ct = default)
    {
        var req = new BotsSetBotInfoFunc
        {
            LangCode = langCode,
            Bot = bot,
            Name = name,
            About = about,
            Description = description,
        };
        return _client.CallAsync(req, ct);
    }
}
