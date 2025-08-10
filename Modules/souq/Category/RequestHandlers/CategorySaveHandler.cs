using Serenity.Services;
using MyRequest = Serenity.Services.SaveRequest<_adminPanel.souq.CategoryRow>;
using MyResponse = Serenity.Services.SaveResponse;
using MyRow = _adminPanel.souq.CategoryRow;

namespace _adminPanel.souq;

public interface ICategorySaveHandler : ISaveHandler<MyRow, MyRequest, MyResponse> { }

public class CategorySaveHandler : SaveRequestHandler<MyRow, MyRequest, MyResponse>, ICategorySaveHandler
{
    public CategorySaveHandler(IRequestContext context)
            : base(context)
    {
    }
}