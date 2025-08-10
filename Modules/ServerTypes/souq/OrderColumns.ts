import { ColumnsBase, fieldsProxy } from "@serenity-is/corelib";
import { Column } from "@serenity-is/sleekgrid";
import { OrderRow } from "./OrderRow";

export interface OrderColumns {
    Id: Column<OrderRow>;
    Name: Column<OrderRow>;
    Email: Column<OrderRow>;
    Aderss: Column<OrderRow>;
    Mobile: Column<OrderRow>;
    UserId: Column<OrderRow>;
    Total: Column<OrderRow>;
    Status: Column<OrderRow>;
}

export class OrderColumns extends ColumnsBase<OrderRow> {
    static readonly columnsKey = 'souq.Order';
    static readonly Fields = fieldsProxy<OrderColumns>();
}