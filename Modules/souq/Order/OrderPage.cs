using Microsoft.AspNetCore.Mvc;
using Serenity.Web;

namespace _adminPanel.souq.Pages;

[PageAuthorize(typeof(OrderRow))]
public class OrderPage : Controller
{
    [Route("souq/Order")]
    public ActionResult Index()
    {
        return this.GridPage<OrderRow>("@/souq/Order/OrderPage");
    }
}