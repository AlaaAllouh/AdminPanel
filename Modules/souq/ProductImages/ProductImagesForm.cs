using Serenity.ComponentModel;

namespace _adminPanel.souq.Forms;

[FormScript("souq.ProductImages")]
[BasedOnRow(typeof(ProductImagesRow), CheckNames = true)]
public class ProductImagesForm
{
    public int ProductId { get; set; }
    public string Images { get; set; }
    public string MainImage { get; set; }
}