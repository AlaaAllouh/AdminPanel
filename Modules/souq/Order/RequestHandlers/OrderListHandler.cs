using Serenity.Services;
using MyRequest = Serenity.Services.ListRequest;
using MyResponse = Serenity.Services.ListResponse<_adminPanel.souq.OrderRow>;
using MyRow = _adminPanel.souq.OrderRow;

namespace _adminPanel.souq;

public interface IOrderListHandler : IListHandler<MyRow, MyRequest, MyResponse> { }

public class OrderListHandler : ListRequestHandler<MyRow, MyRequest, MyResponse>, IOrderListHandler
{
    public OrderListHandler(IRequestContext context)
            : base(context)
    {
    }
}