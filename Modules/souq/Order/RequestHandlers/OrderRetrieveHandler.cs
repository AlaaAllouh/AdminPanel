using Serenity.Services;
using MyRequest = Serenity.Services.RetrieveRequest;
using MyResponse = Serenity.Services.RetrieveResponse<_adminPanel.souq.OrderRow>;
using MyRow = _adminPanel.souq.OrderRow;

namespace _adminPanel.souq;

public interface IOrderRetrieveHandler : IRetrieveHandler<MyRow, MyRequest, MyResponse> { }

public class OrderRetrieveHandler : RetrieveRequestHandler<MyRow, MyRequest, MyResponse>, IOrderRetrieveHandler
{
    public OrderRetrieveHandler(IRequestContext context)
            : base(context)
    {
    }
}