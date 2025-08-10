using Serenity.ComponentModel;
using System.ComponentModel;

namespace _adminPanel.souq.Columns;

[ColumnsScript("souq.ProductImages")]
[BasedOnRow(typeof(ProductImagesRow), CheckNames = true)]
public class ProductImagesColumns
{
    [EditLink, DisplayName("Db.Shared.RecordId"), AlignRight]
    public int Id { get; set; }
    public string ProductName { get; set; }
    [EditLink]
    public string Images { get; set; }
    public string MainImage { get; set; }
}