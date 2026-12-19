using PyroNet;
using PyroNet.Filters;
using PyroNet.TL.Schema;

var apiId = int.TryParse(Environment.GetEnvironmentVariable("TELEGRAM_API_ID"), out var id) ? id : 123456;
var apiHash = Environment.GetEnvironmentVariable("TELEGRAM_API_HASH") ?? "your_api_hash";
var botToken = Environment.GetEnvironmentVariable("TELEGRAM_BOT_TOKEN") ?? "your_bot_token";

await using var client = new PyroNetClient(new PyroNetOptions(
    SessionName: "group_call_bot",
    ApiId: apiId,
    ApiHash: apiHash,
    BotToken: botToken));

client.AddMessageHandler(Filter.Command("startcall") & Filter.Group, async (c, msg) =>
{
    await c.CreateGroupCallAsync(msg.Chat.Id, title: "PyroNet Voice Chat");
    await msg.ReplyAsync(c, "Group call started.");
});

client.AddMessageHandler(Filter.Command("participants") & Filter.Group, async (c, msg) =>
{
    var call = new InputGroupCall { Id = 123456789, AccessHash = 0 };
    var participants = await c.GetGroupCallParticipantsAsync(call, limit: 50);
    await msg.ReplyAsync(c, $"Participants response: {participants.GetType().Name}");
});

await client.StartAsync();
Console.WriteLine("GroupCallBot is running. Press Enter to exit.");
Console.ReadLine();
