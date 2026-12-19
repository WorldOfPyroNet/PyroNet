using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IEncryptedChat> RequestEncryptionAsync(IInputUser userId, int randomId, byte[] gA, CancellationToken ct = default)
    {
        var req = new MessagesRequestEncryptionFunc
        {
            UserId = userId,
            RandomId = randomId,
            GA = gA,
        };
        return _client.CallAsync(req, ct);
    }
}
