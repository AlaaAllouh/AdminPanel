using Microsoft.AspNetCore.Mvc;
using Serenity.Web;

namespace _adminPanel.souq.Pages;

[PageAuthorize(typeof(ProductRow))]
public class ProductPage : Controller
{
    [Route("souq/Product")]
    public ActionResult Index()
    {
        return this.GridPage<ProductRow>("@/souq/Product/ProductPage");
    }
}