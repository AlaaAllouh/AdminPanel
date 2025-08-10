using Serenity.Services;
using MyRequest = Serenity.Services.SaveRequest<_adminPanel.souq.OrderRow>;
using MyResponse = Serenity.Services.SaveResponse;
using MyRow = _adminPanel.souq.OrderRow;

namespace _adminPanel.souq;

public interface IOrderSaveHandler : ISaveHandler<MyRow, MyRequest, MyResponse> { }

public class OrderSaveHandler : SaveRequestHandler<MyRow, MyRequest, MyResponse>, IOrderSaveHandler
{
    public OrderSaveHandler(IRequestContext context)
            : base(context)
    {
    }
}