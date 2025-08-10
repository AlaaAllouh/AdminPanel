using Microsoft.AspNetCore.Mvc;
using Serenity.Web;

namespace _adminPanel.souq.Pages;

[PageAuthorize(typeof(CategoryRow))]
public class CategoryPage : Controller
{
    [Route("souq/Category")]
    public ActionResult Index()
    {
        return this.GridPage<CategoryRow>("@/souq/Category/CategoryPage");
    }
}