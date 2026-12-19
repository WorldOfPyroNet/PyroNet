using System.Collections.Concurrent;
using PyroNet;
using PyroNet.Filters;

await using var client = new PyroNetClient(new PyroNetOptions(
    SessionName: "conversation_bot",
    ApiId: 123456,
    ApiHash: "your_api_hash",
    BotToken: "your_bot_token"));

var userStates = new ConcurrentDictionary<long, (int Step, string? Name)>();

client.AddMessageHandler(Filter.Command("register") & Filter.Private, async (c, msg) =>
{
    userStates[msg.Chat.Id] = (1, null);
    await msg.ReplyAsync(c, "What is your name?");
});

client.AddMessageHandler(Filter.Text & Filter.Private & !Filter.Command("register"), async (c, msg) =>
{
    if (!userStates.TryGetValue(msg.Chat.Id, out var state)) return;

    if (state.Step == 1)
    {
        userStates[msg.Chat.Id] = (2, msg.Text);
        await msg.ReplyAsync(c, $"Nice to meet you, {msg.Text}! What is your favorite language?");
    }
    else if (state.Step == 2)
    {
        userStates.TryRemove(msg.Chat.Id, out _);
        await msg.ReplyAsync(c, $"Registration complete!\nName: {state.Name}\nLanguage: {msg.Text}");
    }
});

await client.StartAsync();
Console.WriteLine("ConversationBot is running. Press Enter to exit.");
Console.ReadLine();
