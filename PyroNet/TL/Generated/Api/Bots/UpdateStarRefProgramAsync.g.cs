using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class BotsApi
{
    public Task<IStarRefProgram> UpdateStarRefProgramAsync(IInputUser bot, int commissionPermille, int? durationMonths = null, CancellationToken ct = default)
    {
        var req = new BotsUpdateStarRefProgramFunc
        {
            Bot = bot,
            CommissionPermille = commissionPermille,
            DurationMonths = durationMonths,
        };
        return _client.CallAsync(req, ct);
    }
}
