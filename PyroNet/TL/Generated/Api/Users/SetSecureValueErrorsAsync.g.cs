using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class UsersApi
{
    public Task<bool> SetSecureValueErrorsAsync(IInputUser id, List<ISecureValueError> errors, CancellationToken ct = default)
    {
        var req = new UsersSetSecureValueErrorsFunc
        {
            Id = id,
            Errors = errors,
        };
        return _client.CallAsync(req, ct);
    }
}
