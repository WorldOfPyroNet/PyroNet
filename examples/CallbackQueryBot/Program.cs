using System.Text;
using PyroNet;
using PyroNet.Filters;
using PyroNet.TL.Schema;

await using var client = new PyroNetClient(new PyroNetOptions(
    SessionName: "callback_bot",
    ApiId: 123456,
    ApiHash: "your_api_hash",
    BotToken: "your_bot_token"));

client.AddMessageHandler(Filter.Command("menu"), async (c, msg) =>
{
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
                        Text = "Click Me",
                        Type = new InlineButtonTypeCallback { Data = Encoding.UTF8.GetBytes("btn_click") },
                    },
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
        message: "Choose an option:",
        randomId: Random.Shared.NextInt64(),
        replyMarkup: markup);
});

client.OnCallbackQuery += async update =>
{
    await client.AnswerCallbackAsync(update.Query.Id, $"You pressed: {update.Query.Data}", showAlert: true);
};

await client.StartAsync();
Console.WriteLine("CallbackQueryBot is running. Press Enter to exit.");
Console.ReadLine();
