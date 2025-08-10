using Microsoft.AspNetCore.Mvc;
using Serenity.Web;

namespace _adminPanel.souq.Pages;

[PageAuthorize(typeof(ReviewRow))]
public class ReviewPage : Controller
{
    [Route("souq/Review")]
    public ActionResult Index()
    {
        return this.GridPage<ReviewRow>("@/souq/Review/ReviewPage");
    }
}