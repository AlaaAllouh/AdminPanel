using Serenity.Services;
using MyRequest = Serenity.Services.SaveRequest<_adminPanel.souq.ReviewRow>;
using MyResponse = Serenity.Services.SaveResponse;
using MyRow = _adminPanel.souq.ReviewRow;

namespace _adminPanel.souq;

public interface IReviewSaveHandler : ISaveHandler<MyRow, MyRequest, MyResponse> { }

public class ReviewSaveHandler : SaveRequestHandler<MyRow, MyRequest, MyResponse>, IReviewSaveHandler
{
    public ReviewSaveHandler(IRequestContext context)
            : base(context)
    {
    }
}