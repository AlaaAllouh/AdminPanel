using Serenity.Services;
using MyRequest = Serenity.Services.ListRequest;
using MyResponse = Serenity.Services.ListResponse<_adminPanel.souq.ProductImagesRow>;
using MyRow = _adminPanel.souq.ProductImagesRow;

namespace _adminPanel.souq;

public interface IProductImagesListHandler : IListHandler<MyRow, MyRequest, MyResponse> { }

public class ProductImagesListHandler : ListRequestHandler<MyRow, MyRequest, MyResponse>, IProductImagesListHandler
{
    public ProductImagesListHandler(IRequestContext context)
            : base(context)
    {
    }
}