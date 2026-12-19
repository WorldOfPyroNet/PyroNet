using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PhotosApi
{
    public Task<IPhotosPhoto> UploadContactProfilePhotoAsync(IInputUser userId, bool suggest = false, bool save = false, IInputFile? file = null, IInputFile? video = null, double? videoStartTs = null, IVideoSize? videoEmojiMarkup = null, CancellationToken ct = default)
    {
        var req = new PhotosUploadContactProfilePhotoFunc
        {
            UserId = userId,
            Suggest = suggest,
            Save = save,
            File = file,
            Video = video,
            VideoStartTs = videoStartTs,
            VideoEmojiMarkup = videoEmojiMarkup,
        };
        return _client.CallAsync(req, ct);
    }
}
