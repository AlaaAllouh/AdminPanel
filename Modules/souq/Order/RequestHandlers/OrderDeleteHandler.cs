using Serenity.Services;
using MyRequest = Serenity.Services.DeleteRequest;
using MyResponse = Serenity.Services.DeleteResponse;
using MyRow = _adminPanel.souq.OrderRow;

namespace _adminPanel.souq;

public interface IOrderDeleteHandler : IDeleteHandler<MyRow, MyRequest, MyResponse> { }

public class OrderDeleteHandler : DeleteRequestHandler<MyRow, MyRequest, MyResponse>, IOrderDeleteHandler
{
    public OrderDeleteHandler(IRequestContext context)
            : base(context)
    {
    }
}