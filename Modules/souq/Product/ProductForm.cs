using Serenity.ComponentModel;
using System;

namespace _adminPanel.souq.Forms;

[FormScript("souq.Product")]
[BasedOnRow(typeof(ProductRow), CheckNames = true)]
public class ProductForm
{
    public string Name { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    public string Photo { get; set; }
    public int Catid { get; set; }
    public string Type { get; set; }
    public DateTime EntryDate { get; set; }
    public string ReviewUrl { get; set; }
    public string SupplierName { get; set; }
    public int Qty { get; set; }
}