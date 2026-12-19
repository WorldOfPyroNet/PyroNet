using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IPaymentsPaymentReceipt> GetPaymentReceiptAsync(IInputPeer peer, int msgId, CancellationToken ct = default)
    {
        var req = new PaymentsGetPaymentReceiptFunc
        {
            Peer = peer,
            MsgId = msgId,
        };
        return _client.CallAsync(req, ct);
    }
}
