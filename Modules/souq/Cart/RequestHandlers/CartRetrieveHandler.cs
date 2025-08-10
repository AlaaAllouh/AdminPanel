using Serenity.Services;
using MyRequest = Serenity.Services.RetrieveRequest;
using MyResponse = Serenity.Services.RetrieveResponse<_adminPanel.souq.CartRow>;
using MyRow = _adminPanel.souq.CartRow;

namespace _adminPanel.souq;

public interface ICartRetrieveHandler : IRetrieveHandler<MyRow, MyRequest, MyResponse> { }

public class CartRetrieveHandler : RetrieveRequestHandler<MyRow, MyRequest, MyResponse>, ICartRetrieveHandler
{
    public CartRetrieveHandler(IRequestContext context)
            : base(context)
    {
    }
}