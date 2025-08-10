using Microsoft.AspNetCore.Mvc;
using Serenity.Web;

namespace _adminPanel.souq.Pages;

[PageAuthorize(typeof(CartRow))]
public class CartPage : Controller
{
    [Route("souq/Cart")]
    public ActionResult Index()
    {
        return this.GridPage<CartRow>("@/souq/Cart/CartPage");
    }
}