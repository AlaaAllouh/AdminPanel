import { IntegerEditor, ImageUploadEditor, PrefixedContext, initFormType } from "@serenity-is/corelib";

export interface ProductImagesForm {
    ProductId: IntegerEditor;
    Images: ImageUploadEditor;
    MainImage: ImageUploadEditor;
}

export class ProductImagesForm extends PrefixedContext {
    static readonly formKey = 'souq.ProductImages';
    private static init: boolean;

    constructor(prefix: string) {
        super(prefix);

        if (!ProductImagesForm.init)  {
            ProductImagesForm.init = true;

            var w0 = IntegerEditor;
            var w1 = ImageUploadEditor;

            initFormType(ProductImagesForm, [
                'ProductId', w0,
                'Images', w1,
                'MainImage', w1
            ]);
        }
    }
}