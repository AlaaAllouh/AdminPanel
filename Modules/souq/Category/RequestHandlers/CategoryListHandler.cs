using Serenity.Services;
using MyRequest = Serenity.Services.ListRequest;
using MyResponse = Serenity.Services.ListResponse<_adminPanel.souq.CategoryRow>;
using MyRow = _adminPanel.souq.CategoryRow;

namespace _adminPanel.souq;

public interface ICategoryListHandler : IListHandler<MyRow, MyRequest, MyResponse> { }

public class CategoryListHandler : ListRequestHandler<MyRow, MyRequest, MyResponse>, ICategoryListHandler
{
    public CategoryListHandler(IRequestContext context)
            : base(context)
    {
    }
}