# Sample Bots & Examples

Each folder is a standalone runnable .NET 8 project demonstrating a specific feature of **PyroNet**:

| Example | Description |
| :--- | :--- |
| [BasicBot](BasicBot/) | Starter bot with `/start`, `/ping`, `/info`, `/edit`, `/upload`, `/call`, and `/config`. |
| [EchoBot](EchoBot/) | Echoes incoming private text messages back to the sender. |
| [CommandBot](CommandBot/) | Handles `/start`, `/help`, `/ping`, and `/me` commands. |
| [FiltersBot](FiltersBot/) | Demonstrates composable filters (`Filter.Regex`, `Filter.User`, `Filter.Group`, `Filter.Custom`). |
| [CallbackQueryBot](CallbackQueryBot/) | Sends inline keyboard buttons and answers callback queries. |
| [ConversationBot](ConversationBot/) | Multi-step stateful `/register` conversation flow. |
| [RichMediaBot](RichMediaBot/) | Uploads documents and photos using `SendDocumentAsync` and `SendPhotoAsync`. |
| [GroupCallBot](GroupCallBot/) | Creates group calls and fetches call participants. |
| [StringSessionGenerator](StringSessionGenerator/) | Interactive CLI to generate a reusable `StringSession` string. |

## Running an Example

```bash
dotnet run --project examples/EchoBot/EchoBot.csproj
```
