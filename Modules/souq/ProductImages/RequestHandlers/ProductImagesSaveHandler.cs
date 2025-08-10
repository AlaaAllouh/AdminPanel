using Serenity.Services;
using MyRequest = Serenity.Services.SaveRequest<_adminPanel.souq.ProductImagesRow>;
using MyResponse = Serenity.Services.SaveResponse;
using MyRow = _adminPanel.souq.ProductImagesRow;

namespace _adminPanel.souq;

public interface IProductImagesSaveHandler : ISaveHandler<MyRow, MyRequest, MyResponse> { }

public class ProductImagesSaveHandler : SaveRequestHandler<MyRow, MyRequest, MyResponse>, IProductImagesSaveHandler
{
    public ProductImagesSaveHandler(IRequestContext context)
            : base(context)
    {
    }
}