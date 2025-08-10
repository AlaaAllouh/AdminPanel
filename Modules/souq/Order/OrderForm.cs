using Serenity.ComponentModel;

namespace _adminPanel.souq.Forms;

[FormScript("souq.Order")]
[BasedOnRow(typeof(OrderRow), CheckNames = true)]
public class OrderForm
{
    public string Name { get; set; }
    public string Email { get; set; }
    public string Aderss { get; set; }
    public string Mobile { get; set; }
    public string UserId { get; set; }
    public decimal Total { get; set; }
    public string Status { get; set; }
}