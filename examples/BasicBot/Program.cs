using System.Text;
using PyroNet;
using PyroNet.Connection.Frames;
using PyroNet.Connection.Transports;
using PyroNet.Filters;
using PyroNet.TL.Schema;

var apiId = int.TryParse(Environment.GetEnvironmentVariable("TELEGRAM_API_ID"), out var id) ? id : 123456;
var apiHash = Environment.GetEnvironmentVariable("TELEGRAM_API_HASH") ?? "your_api_hash";
var botToken = Environment.GetEnvironmentVariable("TELEGRAM_BOT_TOKEN") ?? "your_bot_token";

await using var client = new PyroNetClient(new PyroNetOptions(
    SessionName: "basic_bot",
    ApiId: apiId,
    ApiHash: apiHash,
    BotToken: botToken,
    // Optionally use the padded intermediate framing with obfuscation over tcp.
    FrameFactory: session => new PaddedIntermediateFrame(new ObfuscationTransport(new TcpTransport(), session)),
    EnableLogging: true
));

client.AddMessageHandler(
    Filter.Command("start") & (Filter.Private | Filter.Group),
    async (c, msg) =>
    {
        Console.WriteLine($"[/start] from {msg.Chat.Id}");
        var header = "PyroNet Bot Ready!";
        var body = $"{header}\n\nTry:\n• /ping — check status\n• /me — bot info\n• /info — dialogs & history\n• /doc — upload a file\n• Send any text to echo it back";

        var markup = new ReplyInlineMarkup
        {
            Rows =
            [
                new KeyboardInlineButtonRow
                {
                    Buttons =
                    [
                        new KeyboardInlineButton
                        {
                            Text = "Ping",
                            Type = new InlineButtonTypeCallback { Data = Encoding.UTF8.GetBytes("cb_ping") },
                        },
                        new KeyboardInlineButton
                        {
                            Text = "Bot Info",
                            Type = new InlineButtonTypeCallback { Data = Encoding.UTF8.GetBytes("cb_me") },
                        },
                    ],
                },
                new KeyboardInlineButtonRow
                {
                    Buttons =
                    [
                        new KeyboardInlineButton
                        {
                            Text = "PyroNet Docs",
                            Type = new InlineButtonTypeUrl { Url = "https://podili-santhosh.github.io/PyroNet/" },
                        },
                    ],
                },
            ],
        };

        await c.Api.Messages.SendMessageAsync(
            peer: c.ResolvePeer(msg.Chat.Id),
            message: body,
            randomId: Random.Shared.NextInt64(),
            replyMarkup: markup,
            entities:
            [
                new MessageEntityBold { Offset = 0, Length = header.Length },
            ]);
    });

client.AddMessageHandler(
    Filter.Command(["ping", "alive"]),
    async (c, msg) =>
    {
        Console.WriteLine($"[/ping] from {msg.Chat.Id}");
        await msg.ReplyAsync(c, $"Pong! ({msg.Date:u})");
    });

client.AddMessageHandler(
    Filter.Command("me"),
    async (c, msg) =>
    {
        Console.WriteLine($"[/me] from {msg.Chat.Id}");
        var me = await c.GetMeAsync();
        await msg.ReplyAsync(c, $"Authorized: {me.GetType().Name}");
    });

client.AddMessageHandler(
    Filter.Command("info"),
    async (c, msg) =>
    {
        Console.WriteLine($"[/info] from {msg.Chat.Id}");
        var userFull = await c.GetFullUserAsync(msg.Chat.Id);
        await msg.ReplyAsync(c, $"Chat ID: {msg.Chat.Id}\nUser info: {userFull.GetType().Name}");
    });

client.AddMessageHandler(
    Filter.Command("doc"),
    async (c, msg) =>
    {
        Console.WriteLine($"[/doc] from {msg.Chat.Id}");
        await using var ms = new MemoryStream(Encoding.UTF8.GetBytes($"PyroNet sample file generated at {DateTimeOffset.UtcNow:u}\n"));
        await c.SendDocumentAsync(msg.Chat.Id, ms, "pyronet_sample.txt", caption: "Uploaded with PyroNet SendDocumentAsync");
    });

client.AddMessageHandler(
    Filter.Command("edit") & Filter.Reply,
    async (c, msg) =>
    {
        Console.WriteLine($"[/edit] from {msg.Chat.Id}");
        await msg.EditAsync(c, "Updated via MessageExtensions.EditAsync!");
        await msg.PinAsync(c, silent: true);
    });

client.AddMessageHandler(
    Filter.Command("call") & Filter.Group,
    async (c, msg) =>
    {
        Console.WriteLine($"[/call] from {msg.Chat.Id}");
        await c.CreateGroupCallAsync(msg.Chat.Id, title: "PyroNet Voice Chat");
        await msg.ReplyAsync(c, "Group call created.");
    });

client.AddMessageHandler(
    Filter.Text & Filter.Private & !Filter.Outgoing & !Filter.Regex("^/"),
    async (c, msg) =>
    {
        Console.WriteLine($"[echo] from {msg.Chat.Id}: {msg.Text}");
        await msg.ReplyAsync(c, $"Echo: {msg.Text}");
    });

client.OnCallbackQuery += async update =>
{
    Console.WriteLine($"[callback] {update.Query.Data}");
    var text = update.Query.Data switch
    {
        "cb_ping" => $"Pong! ({DateTimeOffset.UtcNow:u})",
        "cb_me" => "PyroNet .NET 8 MTProto Client",
        _ => $"Pressed: {update.Query.Data}",
    };
    await client.AnswerCallbackAsync(update.Query.Id, text, showAlert: false);
    if (update.Query.Message is not null)
    {
        await client.SendMessageAsync(update.Query.Message.Chat.Id, text);
    }
};

await client.StartAsync();
Console.WriteLine("BasicBot (Rich + InlineKeyboard + Filters + Echo + Media + Calls) is running!");
await Task.Delay(Timeout.Infinite);
