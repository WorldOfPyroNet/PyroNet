using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class FeedApi
{
    public Task<IMessagesTranslatedText> TranslatePostsAsync(List<IInputFeedPost> posts, string toLang, CancellationToken ct = default)
    {
        var req = new FeedTranslatePostsFunc
        {
            Posts = posts,
            ToLang = toLang,
        };
        return _client.CallAsync(req, ct);
    }
}
