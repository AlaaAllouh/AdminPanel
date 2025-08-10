using Serenity.Services;
using MyRequest = Serenity.Services.RetrieveRequest;
using MyResponse = Serenity.Services.RetrieveResponse<_adminPanel.souq.ReviewRow>;
using MyRow = _adminPanel.souq.ReviewRow;

namespace _adminPanel.souq;

public interface IReviewRetrieveHandler : IRetrieveHandler<MyRow, MyRequest, MyResponse> { }

public class ReviewRetrieveHandler : RetrieveRequestHandler<MyRow, MyRequest, MyResponse>, IReviewRetrieveHandler
{
    public ReviewRetrieveHandler(IRequestContext context)
            : base(context)
    {
    }
}