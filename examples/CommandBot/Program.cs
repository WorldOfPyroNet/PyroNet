using PyroNet;
using PyroNet.Filters;

var apiId = int.TryParse(Environment.GetEnvironmentVariable("TELEGRAM_API_ID"), out var id) ? id : 123456;
var apiHash = Environment.GetEnvironmentVariable("TELEGRAM_API_HASH") ?? "your_api_hash";
var botToken = Environment.GetEnvironmentVariable("TELEGRAM_BOT_TOKEN") ?? "your_bot_token";

await using var client = new PyroNetClient(new PyroNetOptions(
    SessionName: "command_bot",
    ApiId: apiId,
    ApiHash: apiHash,
    BotToken: botToken));

client.AddMessageHandler(Filter.Command("start"), async (c, msg) =>
{
    Console.WriteLine($"[/start] from {msg.Chat.Id}");
    await msg.ReplyAsync(c, "Welcome! Try /ping, /me, or /help.");
});

client.AddMessageHandler(Filter.Command("help"), async (c, msg) =>
{
    Console.WriteLine($"[/help] from {msg.Chat.Id}");
    await msg.ReplyAsync(c, "Commands:\n/start - Start bot\n/ping - Latency check\n/me - Get bot info");
});

client.AddMessageHandler(Filter.Command(["ping", "alive"]), async (c, msg) =>
{
    Console.WriteLine($"[/ping] from {msg.Chat.Id}");
    await msg.ReplyAsync(c, $"Pong! ({msg.Date:u})");
});

client.AddMessageHandler(Filter.Command("me"), async (c, msg) =>
{
    Console.WriteLine($"[/me] from {msg.Chat.Id}");
    var me = await c.GetMeAsync();
    await msg.ReplyAsync(c, $"Logged in: {me.GetType().Name}");
});

await client.StartAsync();
Console.WriteLine("CommandBot is running. Send /start, /help, /ping, or /me to your bot!");
await Task.Delay(Timeout.Infinite);
