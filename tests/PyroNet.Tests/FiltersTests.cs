using PyroNet.Filters;
using PyroNet.TL;
using Xunit;

namespace PyroNet.Tests;

public class FiltersTests
{
    private static Message MakeMessage(
        string text = "hello",
        ChatType chatType = ChatType.Private,
        long chatId = 100,
        long userId = 42,
        bool isOutgoing = false,
        bool hasMedia = false,
        int? replyTo = null)
        => new(
            Id: 1,
            Chat: new Chat(chatId, chatType, "Test"),
            FromUser: new User(userId, 0, "Alice"),
            Text: text,
            Date: DateTimeOffset.UtcNow,
            ReplyToMessageId: replyTo,
            IsOutgoing: isOutgoing,
            HasMedia: hasMedia);

    [Fact]
    public void BuiltInAndCompositeFilters_Work()
    {
        var msg = MakeMessage("/ping@mybot world", ChatType.Group, chatId: -100, userId: 7, isOutgoing: false, hasMedia: true, replyTo: 5);

        Assert.True(Filter.All.Matches(msg));
        Assert.True(Filter.Group.Matches(msg));
        Assert.False(Filter.Private.Matches(msg));
        Assert.False(Filter.Channel.Matches(msg));
        Assert.True(Filter.Text.Matches(msg));
        Assert.True(Filter.Media.Matches(msg));
        Assert.True(Filter.Incoming.Matches(msg));
        Assert.False(Filter.Outgoing.Matches(msg));
        Assert.True(Filter.Reply.Matches(msg));
        Assert.True(Filter.Command("ping").Matches(msg));
        Assert.True(Filter.Command("ping", '.').Matches(MakeMessage(".ping")));
        Assert.True(Filter.Regex(@"world$").Matches(msg));
        Assert.True(Filter.User(7).Matches(msg));
        Assert.True(Filter.Chat(-100).Matches(msg));
        Assert.True(Filter.Custom(m => m.Id == 1).Matches(msg));

        var combo = Filter.Command("ping") & (Filter.Private | Filter.Group) & !Filter.Outgoing;
        Assert.True(combo.Matches(msg));
        Assert.False(combo.Matches(MakeMessage("/ping", isOutgoing: true)));
    }
}
