import { StringEditor, DecimalEditor, PrefixedContext, initFormType } from "@serenity-is/corelib";

export interface OrderForm {
    Name: StringEditor;
    Email: StringEditor;
    Aderss: StringEditor;
    Mobile: StringEditor;
    UserId: StringEditor;
    Total: DecimalEditor;
    Status: StringEditor;
}

export class OrderForm extends PrefixedContext {
    static readonly formKey = 'souq.Order';
    private static init: boolean;

    constructor(prefix: string) {
        super(prefix);

        if (!OrderForm.init)  {
            OrderForm.init = true;

            var w0 = StringEditor;
            var w1 = DecimalEditor;

            initFormType(OrderForm, [
                'Name', w0,
                'Email', w0,
                'Aderss', w0,
                'Mobile', w0,
                'UserId', w0,
                'Total', w1,
                'Status', w0
            ]);
        }
    }
}