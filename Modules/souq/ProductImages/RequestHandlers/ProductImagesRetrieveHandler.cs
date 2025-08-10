using Serenity.Services;
using MyRequest = Serenity.Services.RetrieveRequest;
using MyResponse = Serenity.Services.RetrieveResponse<_adminPanel.souq.ProductImagesRow>;
using MyRow = _adminPanel.souq.ProductImagesRow;

namespace _adminPanel.souq;

public interface IProductImagesRetrieveHandler : IRetrieveHandler<MyRow, MyRequest, MyResponse> { }

public class ProductImagesRetrieveHandler : RetrieveRequestHandler<MyRow, MyRequest, MyResponse>, IProductImagesRetrieveHandler
{
    public ProductImagesRetrieveHandler(IRequestContext context)
            : base(context)
    {
    }
}