import { StringEditor, PrefixedContext, initFormType } from "@serenity-is/corelib";

export interface ReviewForm {
    Email: StringEditor;
    Subject: StringEditor;
    Description: StringEditor;
    Name: StringEditor;
}

export class ReviewForm extends PrefixedContext {
    static readonly formKey = 'souq.Review';
    private static init: boolean;

    constructor(prefix: string) {
        super(prefix);

        if (!ReviewForm.init)  {
            ReviewForm.init = true;

            var w0 = StringEditor;

            initFormType(ReviewForm, [
                'Email', w0,
                'Subject', w0,
                'Description', w0,
                'Name', w0
            ]);
        }
    }
}