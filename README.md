<div align="center">
  <img src="assets/logo_sm.png" width="128" alt="PyroNet" />
  <h1>PyroNet</h1>
  <p>Telegram MTProto 2.0 client library for .NET 8.</p>
  <p>
    <a href="https://github.com/WorldOfPyroNet/PyroNet/actions/workflows/build.yml"><img src="https://github.com/WorldOfPyroNet/PyroNet/actions/workflows/build.yml/badge.svg" alt="Build &amp; Publish NuGet" /></a>
    <a href="https://worldofpyronet.github.io/PyroNet/"><img src="https://img.shields.io/badge/docs-online-0088cc" alt="Docs" /></a>
    <a href="https://www.nuget.org/packages/PyroNet"><img src="https://img.shields.io/nuget/v/PyroNet?color=004880&label=NuGet" alt="NuGet" /></a>
    <img src="https://img.shields.io/badge/.NET-8.0-512BD4" alt=".NET 8.0" />
    <a href="LICENSE"><img src="https://img.shields.io/badge/License-LGPL--3.0-blue.svg" alt="License: LGPL-3.0" /></a>
  </p>
</div>

---

PyroNet implements Telegram's MTProto 2.0 protocol in C# (.NET 8) with no external runtime dependencies. It supports both bot accounts and user accounts, composable message filters, media uploads, string sessions, and call signaling.

Full documentation: [Docs](https://worldofpyronet.github.io/PyroNet/)
## Features

- Available Transports:
  - Tcp transport
  - Obfuscation Transport
- Available Framing:
  - Full
  - Abridged
  - Intermediate
  - Padded Intermediate
- AES-256-IGE encryption and Diffie-Hellman key exchange
- Automatic data center migration (`USER_MIGRATE_X`, `PHONE_MIGRATE_X`)
- Bot token sign-in, user phone code sign-in, and Two-Step Verification (2FA SRP)
- Portable `StringSession` export/import and local JSON session storage
- Opt-in structured logging (`EnableConsoleLogging` / `SetLogCallback`)
- Composable message filters (`&`, `|`, `!`)
- NativeAOT-compatible (`IsAotCompatible`) with automatic reconnect and `bad_msg_notification` recovery
- Strongly typed Telegram TL types and RPC methods

## Requirements

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or newer
- An `api_id` and `api_hash` from [my.telegram.org](https://my.telegram.org)

## Installation

Install from NuGet.org (once published):

```bash
dotnet add package PyroNet
```

Or install from a local `.nupkg` package:

```bash
dotnet pack PyroNet/PyroNet.csproj -c Release -o nupkg
dotnet add package PyroNet --source ./nupkg
```

Or clone and build from source:

```bash
git clone https://github.com/WorldOfPyroNet/PyroNet.git
cd PyroNet
dotnet build PyroNet.sln -c Release
```

## Quick Start

### Bot

```csharp
using PyroNet;
using PyroNet.Filters;

await using var client = new PyroNetClient(new PyroNetOptions(
    SessionName: "my_bot",
    ApiId: 123456,
    ApiHash: "your_api_hash",
    BotToken: "your_bot_token"));

client.AddMessageHandler(
    Filter.Command("start") & Filter.Private,
    async (c, msg) =>
    {
        await msg.ReplyAsync(c, "Hello!");
    });

await client.StartAsync();
Console.ReadLine();
```

### User Account

```csharp
await using var client = new PyroNetClient(new PyroNetOptions(
    SessionName: "my_user",
    ApiId: 123456,
    ApiHash: "your_api_hash",
    PhoneNumber: "+1234567890"));

await client.StartAsync();
var sentBytes = await client.SendCodeAsync("+1234567890");
// Extract phoneCodeHash from AuthSentCode, then sign in:
await client.SignInAsync("+1234567890", phoneCodeHash, "12345");
// If 2FA is enabled (SESSION_PASSWORD_NEEDED):
await client.CheckPasswordAsync("your_2fa_password");
```

### Logging

Logging is off by default and can be enabled globally or per client:

```csharp
PyroNetClient.EnableConsoleLogging(PyroNetLogLevel.Debug);

// Or attach a custom callback:
PyroNetClient.SetLogCallback(log =>
    Console.WriteLine($"[{log.Level}] {log.Category}: {log.Message}"));
```

### Transports and Framing

MTProto supports various [Framing](https://core.telegram.org/mtproto/mtproto-transports) (defined in official documentation as "MTProto Transports") sent over various [Transports](https://core.telegram.org/mtproto#transport).  By default, PyroNet uses Abridged framing over the Tcp transport.  You can use a different frame or transport by providing a new framing in the options.

Both the IFrame and ITransport interfaces may be implemented by you and provided if a frame/transport is not officially supported.

```csharp
await using var client = new PyroNetClient(new PyroNetOptions(
    SessionName: "example",
    ApiId:       apiId,
    ApiHash:     apiHash,
    
    /* Choose ONE of the follow or provide your own as long as it implements IFrame */
    
    // Intermediate framing over Tcp
    FrameFactory: session => new IntermediateFrame(new TcpTransport())),
    // Padded Intermediate framing over Tcp
    FrameFactory: session => new PaddedIntermediateFrame(new TcpTransport())),
    // Padded Intermediate framing first obfuscated and then sent over Tcp
    FrameFactory: session => new PaddedIntermediateFrame(new ObfuscationTransport(new TcpTransport(), session)),
    // Full framing over Tcp (note that, in practice, Telegram does not support obfuscation of the full frame)
    FrameFactory: session => new FullFrame(new TcpTransport())),
));
```

### String Session

To generate a portable string session from the CLI (pass `--save` to also send it to Saved Messages):

```bash
dotnet run --project examples/StringSessionGenerator/StringSessionGenerator.csproj
```

Or export and reuse one in code:

```csharp
string sessionString = client.ExportSessionString();

await using var client = new PyroNetClient(new PyroNetOptions(
    SessionName: "memory",
    ApiId: 123456,
    ApiHash: "your_api_hash",
    SessionString: sessionString));
```

## Filters

Filters can be combined with `&`, `|`, and `!`:

```csharp
var pingFilter = Filter.Command("ping") & (Filter.Private | Filter.Group) & !Filter.User(999999);

client.AddMessageHandler(pingFilter, async (c, msg) =>
{
    await msg.ReplyAsync(c, "Pong!");
});
```

Built-in filters: `All`, `Text`, `Media`, `Reply`, `Private`, `Group`, `Channel`, `Incoming`, `Outgoing`, `Command`, `Regex`, `User`, `Chat`, and `Custom`.

## Examples

Runnable sample projects are in [examples/](examples/):

- [BasicBot](examples/BasicBot)
- [EchoBot](examples/EchoBot)
- [CommandBot](examples/CommandBot)
- [FiltersBot](examples/FiltersBot)
- [CallbackQueryBot](examples/CallbackQueryBot)
- [ConversationBot](examples/ConversationBot)
- [RichMediaBot](examples/RichMediaBot)
- [GroupCallBot](examples/GroupCallBot)
- [StringSessionGenerator](examples/StringSessionGenerator)
- [UserbotCalls](examples/UserbotCalls) — YouTube audio/video group call streaming using NTgCalls .NET bindings

## Running Tests

```bash
dotnet test PyroNet.sln -c Release
```

## Building the NuGet Package

```bash
dotnet pack PyroNet/PyroNet.csproj -c Release -o nupkg
```

## Community

- **Updates:** [@PyroNetUpdates](https://t.me/PyroNetUpdates)
- **Support Chat:** [@PyroNetChat](https://t.me/PyroNetChat)

## Credits

- **Author:** [Podili Santhosh](https://github.com/PODILI-SANTHOSH)
- **Inspiration:** [Pyrogram](https://github.com/pyrogram/pyrogram) (Python MTProto client design)
- **Ecosystem Pioneer:** [WTelegramClient](https://github.com/wiz0u/WTelegramClient) (pioneering .NET MTProto client library)

## Contributing

See [CONTRIBUTING.md](CONTRIBUTING.md) and [CODE_OF_CONDUCT.md](CODE_OF_CONDUCT.md).

## License

GNU Lesser General Public License v3.0 (LGPL-3.0). See [LICENSE](LICENSE).
