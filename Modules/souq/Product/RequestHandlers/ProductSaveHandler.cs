using Serenity.Services;
using MyRequest = Serenity.Services.SaveRequest<_adminPanel.souq.ProductRow>;
using MyResponse = Serenity.Services.SaveResponse;
using MyRow = _adminPanel.souq.ProductRow;

namespace _adminPanel.souq;

public interface IProductSaveHandler : ISaveHandler<MyRow, MyRequest, MyResponse> { }

public class ProductSaveHandler : SaveRequestHandler<MyRow, MyRequest, MyResponse>, IProductSaveHandler
{
    public ProductSaveHandler(IRequestContext context)
            : base(context)
    {
    }
}