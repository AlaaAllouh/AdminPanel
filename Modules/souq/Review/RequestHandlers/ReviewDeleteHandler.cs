using Serenity.Services;
using MyRequest = Serenity.Services.DeleteRequest;
using MyResponse = Serenity.Services.DeleteResponse;
using MyRow = _adminPanel.souq.ReviewRow;

namespace _adminPanel.souq;

public interface IReviewDeleteHandler : IDeleteHandler<MyRow, MyRequest, MyResponse> { }

public class ReviewDeleteHandler : DeleteRequestHandler<MyRow, MyRequest, MyResponse>, IReviewDeleteHandler
{
    public ReviewDeleteHandler(IRequestContext context)
            : base(context)
    {
    }
}