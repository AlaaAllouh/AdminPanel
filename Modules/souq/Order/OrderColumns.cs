using Serenity.ComponentModel;
using System.ComponentModel;

namespace _adminPanel.souq.Columns;

[ColumnsScript("souq.Order")]
[BasedOnRow(typeof(OrderRow), CheckNames = true)]
public class OrderColumns
{
    [EditLink, DisplayName("Db.Shared.RecordId"), AlignRight]
    public int Id { get; set; }
    [EditLink]
    public string Name { get; set; }
    public string Email { get; set; }
    public string Aderss { get; set; }
    public string Mobile { get; set; }
    public string UserId { get; set; }
    public decimal Total { get; set; }
    public string Status { get; set; }
}