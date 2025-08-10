using Serenity.Services;
using MyRequest = Serenity.Services.ListRequest;
using MyResponse = Serenity.Services.ListResponse<_adminPanel.souq.ReviewRow>;
using MyRow = _adminPanel.souq.ReviewRow;

namespace _adminPanel.souq;

public interface IReviewListHandler : IListHandler<MyRow, MyRequest, MyResponse> { }

public class ReviewListHandler : ListRequestHandler<MyRow, MyRequest, MyResponse>, IReviewListHandler
{
    public ReviewListHandler(IRequestContext context)
            : base(context)
    {
    }
}