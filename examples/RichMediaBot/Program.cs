using System.Text;
using PyroNet;
using PyroNet.Filters;

await using var client = new PyroNetClient(new PyroNetOptions(
    SessionName: "rich_media_bot",
    ApiId: 123456,
    ApiHash: "your_api_hash",
    BotToken: "your_bot_token"));

client.AddMessageHandler(Filter.Command("doc"), async (c, msg) =>
{
    await using var ms = new MemoryStream(Encoding.UTF8.GetBytes("PyroNet generated document"));
    await c.SendDocumentAsync(msg.Chat.Id, ms, "pyronet.txt", caption: "Here is your document!");
});

client.AddMessageHandler(Filter.Command("photo"), async (c, msg) =>
{
    if (!File.Exists("sample.jpg"))
    {
        await msg.ReplyAsync(c, "Place a sample.jpg file next to the executable.");
        return;
    }

    await using var fs = File.OpenRead("sample.jpg");
    await c.SendPhotoAsync(msg.Chat.Id, fs, "sample.jpg", caption: "Uploaded via PyroNet");
});

await client.StartAsync();
Console.WriteLine("RichMediaBot is running. Press Enter to exit.");
Console.ReadLine();
