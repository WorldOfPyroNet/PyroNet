using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PhotosApi
{
    public Task<IPhotosPhoto> UploadProfilePhotoAsync(bool fallback = false, IInputUser? bot = null, IInputFile? file = null, IInputFile? video = null, double? videoStartTs = null, IVideoSize? videoEmojiMarkup = null, CancellationToken ct = default)
    {
        var req = new PhotosUploadProfilePhotoFunc
        {
            Fallback = fallback,
            Bot = bot,
            File = file,
            Video = video,
            VideoStartTs = videoStartTs,
            VideoEmojiMarkup = videoEmojiMarkup,
        };
        return _client.CallAsync(req, ct);
    }
}
