using Microsoft.AspNetCore.Mvc;
using Serenity.Web;

namespace _adminPanel.souq.Pages;

[PageAuthorize(typeof(ProductImagesRow))]
public class ProductImagesPage : Controller
{
    [Route("souq/ProductImages")]
    public ActionResult Index()
    {
        return this.GridPage<ProductImagesRow>("@/souq/ProductImages/ProductImagesPage");
    }
}