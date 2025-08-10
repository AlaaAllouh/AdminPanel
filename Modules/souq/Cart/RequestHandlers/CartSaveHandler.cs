using Serenity.Services;
using MyRequest = Serenity.Services.SaveRequest<_adminPanel.souq.CartRow>;
using MyResponse = Serenity.Services.SaveResponse;
using MyRow = _adminPanel.souq.CartRow;

namespace _adminPanel.souq;

public interface ICartSaveHandler : ISaveHandler<MyRow, MyRequest, MyResponse> { }

public class CartSaveHandler : SaveRequestHandler<MyRow, MyRequest, MyResponse>, ICartSaveHandler
{
    public CartSaveHandler(IRequestContext context)
            : base(context)
    {
    }
}