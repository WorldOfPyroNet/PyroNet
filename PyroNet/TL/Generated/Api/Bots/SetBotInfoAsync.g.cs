using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class BotsApi
{
    public Task<bool> SetBotInfoAsync(string langCode, IInputUser? bot = null, string? name = null, string? about = null, string? description = null, IInputPhoto? descriptionPhoto = null, IInputDocument? descriptionDocument = null, CancellationToken ct = default)
    {
        var req = new BotsSetBotInfoFunc
        {
            LangCode = langCode,
            Bot = bot,
            Name = name,
            About = about,
            Description = description,
            DescriptionPhoto = descriptionPhoto,
            DescriptionDocument = descriptionDocument,
        };
        return _client.CallAsync(req, ct);
    }
}
