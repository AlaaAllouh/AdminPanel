using Serenity.ComponentModel;
using Serenity.Data;
using Serenity.Data.Mapping;
using System.ComponentModel;

namespace _adminPanel.souq;

[ConnectionKey("souq"), Module("souq"), TableName("Order")]
[DisplayName("Order"), InstanceName("Order")]
[ReadPermission("Administration:General")]
[ModifyPermission("Administration:General")]
[ServiceLookupPermission("Administration:General")]
public sealed class OrderRow : Row<OrderRow.RowFields>, IIdRow, INameRow
{
    [DisplayName("Id"), Column("id"), Identity, IdProperty]
    public int? Id { get => fields.Id[this]; set => fields.Id[this] = value; }

    [DisplayName("Name"), QuickSearch, NameProperty]
    public string Name { get => fields.Name[this]; set => fields.Name[this] = value; }

    [DisplayName("Email")]
    public string Email { get => fields.Email[this]; set => fields.Email[this] = value; }

    [DisplayName("Aderss"), Column("aderss")]
    public string Aderss { get => fields.Aderss[this]; set => fields.Aderss[this] = value; }

    [DisplayName("Mobile"), Column("mobile")]
    public string Mobile { get => fields.Mobile[this]; set => fields.Mobile[this] = value; }

    [DisplayName("User Id")]
    public string UserId { get => fields.UserId[this]; set => fields.UserId[this] = value; }

    [DisplayName("Total"), Size(18)]
    public decimal? Total { get => fields.Total[this]; set => fields.Total[this] = value; }

    [DisplayName("Status")]
    public string Status { get => fields.Status[this]; set => fields.Status[this] = value; }

    public class RowFields : RowFieldsBase
    {
        public Int32Field Id;
        public StringField Name;
        public StringField Email;
        public StringField Aderss;
        public StringField Mobile;
        public StringField UserId;
        public DecimalField Total;
        public StringField Status;

    }
}