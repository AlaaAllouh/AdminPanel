import { StringEditor, DecimalEditor, ImageUploadEditor, ServiceLookupEditor, DateEditor, IntegerEditor, PrefixedContext, initFormType } from "@serenity-is/corelib";

export interface ProductForm {
    Name: StringEditor;
    Description: StringEditor;
    Price: DecimalEditor;
    Photo: ImageUploadEditor;
    Catid: ServiceLookupEditor;
    Type: StringEditor;
    EntryDate: DateEditor;
    ReviewUrl: StringEditor;
    SupplierName: StringEditor;
    Qty: IntegerEditor;
}

export class ProductForm extends PrefixedContext {
    static readonly formKey = 'souq.Product';
    private static init: boolean;

    constructor(prefix: string) {
        super(prefix);

        if (!ProductForm.init)  {
            ProductForm.init = true;

            var w0 = StringEditor;
            var w1 = DecimalEditor;
            var w2 = ImageUploadEditor;
            var w3 = ServiceLookupEditor;
            var w4 = DateEditor;
            var w5 = IntegerEditor;

            initFormType(ProductForm, [
                'Name', w0,
                'Description', w0,
                'Price', w1,
                'Photo', w2,
                'Catid', w3,
                'Type', w0,
                'EntryDate', w4,
                'ReviewUrl', w0,
                'SupplierName', w0,
                'Qty', w5
            ]);
        }
    }
}