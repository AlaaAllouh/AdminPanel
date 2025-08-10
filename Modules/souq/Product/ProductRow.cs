using Serenity.ComponentModel;
using Serenity.Data;
using Serenity.Data.Mapping;
using System;
using System.ComponentModel;

namespace _adminPanel.souq;

[ConnectionKey("souq"), Module("souq"), TableName("Product")]
[DisplayName("Product"), InstanceName("Product")]
[ReadPermission("Product")]
[ModifyPermission("Product")]
[ServiceLookupPermission("Product")]
public sealed class ProductRow : Row<ProductRow.RowFields>, IIdRow, INameRow
{
    const string jCatid = nameof(jCatid);

    [DisplayName("Id"), Column("id"), Identity, IdProperty]
    public int? Id { get => fields.Id[this]; set => fields.Id[this] = value; }

    [DisplayName("Name"), QuickSearch, NameProperty]
    public string Name { get => fields.Name[this]; set => fields.Name[this] = value; }

    [DisplayName("Description")]
    public string Description { get => fields.Description[this]; set => fields.Description[this] = value; }

    [DisplayName("Price"), Size(18)]
    public decimal? Price { get => fields.Price[this]; set => fields.Price[this] = value; }

    [DisplayName("Photo"),ImageUploadEditor]
    public string Photo { get => fields.Photo[this]; set => fields.Photo[this] = value; }
  
    [DisplayName("Catid"), Column("catid"), ForeignKey(typeof(CategoryRow)), LeftJoin(jCatid), TextualField(nameof(CatidName))]
    [ServiceLookupEditor(typeof(CategoryRow), Service = "souq/Category/List")]
    public int? Catid { get => fields.Catid[this]; set => fields.Catid[this] = value; }

    [DisplayName("Type"), Size(50)]
    public string Type { get => fields.Type[this]; set => fields.Type[this] = value; }

    [DisplayName("Entry Date")]
    public DateTime? EntryDate { get => fields.EntryDate[this]; set => fields.EntryDate[this] = value; }

    [DisplayName("Review Url"), Column("ReviewURL")]
    public string ReviewUrl { get => fields.ReviewUrl[this]; set => fields.ReviewUrl[this] = value; }

    [DisplayName("Supplier Name"), Size(50)]
    public string SupplierName { get => fields.SupplierName[this]; set => fields.SupplierName[this] = value; }

    [DisplayName("Qty")]
    public int? Qty { get => fields.Qty[this]; set => fields.Qty[this] = value; }

    [DisplayName("Catid Name"), Origin(jCatid, nameof(CategoryRow.Name))]
    public string CatidName { get => fields.CatidName[this]; set => fields.CatidName[this] = value; }

    public class RowFields : RowFieldsBase
    {
        public Int32Field Id;
        public StringField Name;
        public StringField Description;
        public DecimalField Price;
        public StringField Photo;
        public Int32Field Catid;
        public StringField Type;
        public DateTimeField EntryDate;
        public StringField ReviewUrl;
        public StringField SupplierName;
        public Int32Field Qty;

        public StringField CatidName;
    }
}