using Serenity.ComponentModel;

namespace _adminPanel.souq.Forms;

[FormScript("souq.Review")]
[BasedOnRow(typeof(ReviewRow), CheckNames = true)]
public class ReviewForm
{
    public string Email { get; set; }
    public string Subject { get; set; }
    public string Description { get; set; }
    public string Name { get; set; }
}