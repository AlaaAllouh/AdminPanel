using Serenity.Services;
using MyRequest = Serenity.Services.DeleteRequest;
using MyResponse = Serenity.Services.DeleteResponse;
using MyRow = _adminPanel.souq.CartRow;

namespace _adminPanel.souq;

public interface ICartDeleteHandler : IDeleteHandler<MyRow, MyRequest, MyResponse> { }

public class CartDeleteHandler : DeleteRequestHandler<MyRow, MyRequest, MyResponse>, ICartDeleteHandler
{
    public CartDeleteHandler(IRequestContext context)
            : base(context)
    {
    }
}