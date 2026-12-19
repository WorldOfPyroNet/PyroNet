using System.Text.RegularExpressions;
using PyroNet;
using PyroNet.Filters;

await using var client = new PyroNetClient(new PyroNetOptions(
    SessionName: "filters_bot",
    ApiId: 123456,
    ApiHash: "your_api_hash",
    BotToken: "your_bot_token"));

client.AddMessageHandler(
    Filter.Private & Filter.Regex(@"^hello", RegexOptions.IgnoreCase),
    async (c, msg) => await msg.ReplyAsync(c, "Hi there!"));

client.AddMessageHandler(
    Filter.Group & Filter.Command("admin") & Filter.User(123456789),
    async (c, msg) => await msg.ReplyAsync(c, "Admin command accepted."));

client.AddMessageHandler(
    Filter.Custom(m => m.Text.Contains("pyronet", StringComparison.OrdinalIgnoreCase)),
    async (c, msg) => await msg.ReplyAsync(c, "You mentioned PyroNet!"));

await client.StartAsync();
Console.WriteLine("FiltersBot is running. Press Enter to exit.");
Console.ReadLine();
