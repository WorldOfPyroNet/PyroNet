using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class UsersApi
{
    public Task<List<IRequirementToContact>> GetRequirementsToContactAsync(List<IInputUser> id, CancellationToken ct = default)
    {
        var req = new UsersGetRequirementsToContactFunc
        {
            Id = id,
        };
        return _client.CallAsync(req, ct);
    }
}
