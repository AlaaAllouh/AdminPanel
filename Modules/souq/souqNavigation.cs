using Serenity.Navigation;
using MyPages = _adminPanel.souq.Pages;

[assembly: NavigationLink(int.MaxValue, "souq/Category", typeof(MyPages.CategoryPage), icon: null)]
[assembly: NavigationLink(int.MaxValue, "souq/Product", typeof(MyPages.ProductPage), icon: null)]
[assembly: NavigationLink(int.MaxValue, "souq/Product Images", typeof(MyPages.ProductImagesPage), icon: null)]
[assembly: NavigationLink(int.MaxValue, "souq/Cart", typeof(MyPages.CartPage), icon: null)]
[assembly: NavigationLink(int.MaxValue, "souq/Review", typeof(MyPages.ReviewPage), icon: null)]
[assembly: NavigationLink(int.MaxValue, "souq/Order", typeof(MyPages.OrderPage), icon: null)]