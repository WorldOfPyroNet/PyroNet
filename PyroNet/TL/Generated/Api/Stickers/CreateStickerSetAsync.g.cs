using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class StickersApi
{
    public Task<IMessagesStickerSet> CreateStickerSetAsync(IInputUser userId, string title, string shortName, List<IInputStickerSetItem> stickers, bool masks = false, bool emojis = false, bool textColor = false, IInputDocument? thumb = null, string? software = null, CancellationToken ct = default)
    {
        var req = new StickersCreateStickerSetFunc
        {
            UserId = userId,
            Title = title,
            ShortName = shortName,
            Stickers = stickers,
            Masks = masks,
            Emojis = emojis,
            TextColor = textColor,
            Thumb = thumb,
            Software = software,
        };
        return _client.CallAsync(req, ct);
    }
}
