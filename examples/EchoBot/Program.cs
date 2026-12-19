using PyroNet;
using PyroNet.Filters;

var apiId = int.TryParse(Environment.GetEnvironmentVariable("PYRONET_API_ID"), out var id) ? id : 123456;
var apiHash = Environment.GetEnvironmentVariable("PYRONET_API_HASH") ?? "your_api_hash";
var botToken = Environment.GetEnvironmentVariable("PYRONET_BOT_TOKEN") ?? "your_bot_token";

await using var client = new PyroNetClient(new PyroNetOptions(
    SessionName: "echo_bot",
    ApiId: apiId,
    ApiHash: apiHash,
    BotToken: botToken));

client.AddMessageHandler(
    Filter.Text & Filter.Private & !Filter.Outgoing,
    async (c, msg) =>
    {
        Console.WriteLine($"[MSG] {msg.Chat.Id}: {msg.Text}");
        await msg.ReplyAsync(c, msg.Text);
    });

await client.StartAsync();
Console.WriteLine("EchoBot connected & authorized! StringSession:");
Console.WriteLine(client.ExportSessionString());

var me = await client.GetMeAsync();
Console.WriteLine($"Bot ready: {me.GetType().Name}. Listening for messages (Ctrl+C to stop)...");
await Task.Delay(Timeout.Infinite);
