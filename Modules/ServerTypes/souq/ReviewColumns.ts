import { ColumnsBase, fieldsProxy } from "@serenity-is/corelib";
import { Column } from "@serenity-is/sleekgrid";
import { ReviewRow } from "./ReviewRow";

export interface ReviewColumns {
    Id: Column<ReviewRow>;
    Email: Column<ReviewRow>;
    Subject: Column<ReviewRow>;
    Description: Column<ReviewRow>;
    Name: Column<ReviewRow>;
}

export class ReviewColumns extends ColumnsBase<ReviewRow> {
    static readonly columnsKey = 'souq.Review';
    static readonly Fields = fieldsProxy<ReviewColumns>();
}