using Serenity.ComponentModel;
using Serenity.Data;
using Serenity.Data.Mapping;
using System.ComponentModel;

namespace _adminPanel.souq;

[ConnectionKey("souq"), Module("souq"), TableName("ProductImages")]
[DisplayName("Product Images"), InstanceName("Product Images")]
[ReadPermission("ProductImages")]
[ModifyPermission("ProductImages")]
[ServiceLookupPermission("ProductImages")]
public sealed class ProductImagesRow : Row<ProductImagesRow.RowFields>, IIdRow, INameRow
{
    const string jProduct = nameof(jProduct);

    [DisplayName("Id"), Column("id"), Identity, IdProperty]
    public int? Id { get => fields.Id[this]; set => fields.Id[this] = value; }

    [DisplayName("Product"), Column("productId"), ForeignKey("Product", "id"), LeftJoin(jProduct), TextualField(nameof(ProductName))]
    public int? ProductId { get => fields.ProductId[this]; set => fields.ProductId[this] = value; }

    [DisplayName("Images"), QuickSearch, NameProperty,ImageUploadEditor]
    public string Images { get => fields.Images[this]; set => fields.Images[this] = value;

    }

    [DisplayName("Main Image"), Column("mainImage"),ImageUploadEditor]
    public string MainImage { get => fields.MainImage[this]; set => fields.MainImage[this] = value; }

    [DisplayName("Product Name"), Expression($"{jProduct}.[Name]")]
    public string ProductName { get => fields.ProductName[this]; set => fields.ProductName[this] = value; }

    public class RowFields : RowFieldsBase
    {
        public Int32Field Id;
        public Int32Field ProductId;
        public StringField Images;
        public StringField MainImage;

        public StringField ProductName;
    }
}