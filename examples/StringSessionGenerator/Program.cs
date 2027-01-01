using PyroNet;
using PyroNet.TL;
using PyroNet.TL.Schema;

int apiId;
string apiHash;
string phone;

var saveToSaved = args.Contains("--save");

if (args.Length >= 4 && args[0] == "--send-code")
{
    apiId = int.Parse(args[1]);
    apiHash = args[2];
    phone = args[3];

    await using var client = new PyroNetClient(new PyroNetOptions(
        SessionName: "string_session_temp",
        ApiId: apiId,
        ApiHash: apiHash,
        PhoneNumber: phone));

    await client.StartAsync();
    var sentBytes = await client.SendCodeAsync(phone);
    var sent = TLRegistry.Read(new TLReader(sentBytes)) as AuthSentCode
        ?? throw new InvalidOperationException("Unexpected response from auth.sendCode.");

    Console.WriteLine($"PHONE_CODE_HASH={sent.PhoneCodeHash}");
    return;
}

if (args.Length >= 6 && args[0] == "--sign-in")
{
    apiId = int.Parse(args[1]);
    apiHash = args[2];
    phone = args[3];
    var phoneCodeHash = args[4];
    var code = args[5];
    var password = args.Length >= 7 && args[6] != "--save" ? args[6] : null;

    await using var client = new PyroNetClient(new PyroNetOptions(
        SessionName: "string_session_temp",
        ApiId: apiId,
        ApiHash: apiHash,
        PhoneNumber: phone));

    await client.StartAsync();
    try
    {
        await client.SignInAsync(phone, phoneCodeHash, code);
    }
    catch (RpcException ex) when (ex.ErrorCode == 401 && ex.ErrorMessage == "SESSION_PASSWORD_NEEDED")
    {
        if (string.IsNullOrEmpty(password))
        {
            Console.WriteLine("SESSION_PASSWORD_NEEDED");
            return;
        }
        await client.CheckPasswordAsync(password);
    }

    await OutputSessionAsync(client, saveToSaved);
    return;
}

if (args.Length >= 5 && args[0] == "--password")
{
    apiId = int.Parse(args[1]);
    apiHash = args[2];
    phone = args[3];
    var password = args[4];

    await using var client = new PyroNetClient(new PyroNetOptions(
        SessionName: "string_session_temp",
        ApiId: apiId,
        ApiHash: apiHash,
        PhoneNumber: phone));

    await client.StartAsync();
    await client.CheckPasswordAsync(password);

    await OutputSessionAsync(client, saveToSaved);
    return;
}

Console.Write("Enter API ID: ");
apiId = int.Parse(Console.ReadLine() ?? throw new InvalidOperationException("API ID required."));

Console.Write("Enter API Hash: ");
apiHash = Console.ReadLine() ?? throw new InvalidOperationException("API Hash required.");

Console.Write("Enter Phone Number (with country code, e.g. +1234567890): ");
phone = Console.ReadLine() ?? throw new InvalidOperationException("Phone number required.");

await using var interactiveClient = new PyroNetClient(new PyroNetOptions(
    SessionName: "string_session_temp",
    ApiId: apiId,
    ApiHash: apiHash,
    PhoneNumber: phone));

await interactiveClient.StartAsync();
var bytes = await interactiveClient.SendCodeAsync(phone);
var authSent = TLRegistry.Read(new TLReader(bytes)) as AuthSentCode
    ?? throw new InvalidOperationException("Unexpected response from auth.sendCode.");

Console.Write("Enter OTP Code: ");
var otp = Console.ReadLine() ?? string.Empty;

try
{
    await interactiveClient.SignInAsync(phone, authSent.PhoneCodeHash, otp);
}
catch (RpcException ex) when (ex.ErrorCode == 401 && ex.ErrorMessage == "SESSION_PASSWORD_NEEDED")
{
    Console.Write("Enter 2FA Password: ");
    var pwd = Console.ReadLine() ?? string.Empty;
    await interactiveClient.CheckPasswordAsync(pwd);
}

if (!saveToSaved)
{
    Console.Write("\nSave string session to Saved Messages? [y/N]: ");
    saveToSaved = string.Equals(Console.ReadLine()?.Trim(), "y", StringComparison.OrdinalIgnoreCase);
}
await OutputSessionAsync(interactiveClient, saveToSaved);

static async Task OutputSessionAsync(PyroNetClient client, bool saveToSavedMessages)
{
    var sessionString = client.ExportSessionString();
    Console.WriteLine("\nYour PyroNet String Session:\n");
    Console.WriteLine(sessionString);

    if (saveToSavedMessages)
    {
        await client.SendMessageAsync(
            new PyroNet.TL.InputPeerSelf(),
            $"PyroNet String Session (keep this private, do not share):\n\n{sessionString}");
        Console.WriteLine("\nSaved string session to your Saved Messages.");
    }
}
