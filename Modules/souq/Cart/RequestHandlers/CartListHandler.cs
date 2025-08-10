using Serenity.Services;
using MyRequest = Serenity.Services.ListRequest;
using MyResponse = Serenity.Services.ListResponse<_adminPanel.souq.CartRow>;
using MyRow = _adminPanel.souq.CartRow;

namespace _adminPanel.souq;

public interface ICartListHandler : IListHandler<MyRow, MyRequest, MyResponse> { }

public class CartListHandler : ListRequestHandler<MyRow, MyRequest, MyResponse>, ICartListHandler
{
    public CartListHandler(IRequestContext context)
            : base(context)
    {
    }
}