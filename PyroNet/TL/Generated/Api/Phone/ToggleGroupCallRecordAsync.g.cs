using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PhoneApi
{
    public Task<IUpdates> ToggleGroupCallRecordAsync(IInputGroupCall call, bool start = false, bool video = false, string? title = null, bool? videoPortrait = null, CancellationToken ct = default)
    {
        var req = new PhoneToggleGroupCallRecordFunc
        {
            Call = call,
            Start = start,
            Video = video,
            Title = title,
            VideoPortrait = videoPortrait,
        };
        return _client.CallAsync(req, ct);
    }
}
