import { fieldsProxy } from "@serenity-is/corelib";

export interface OrderRow {
    Id?: number;
    Name?: string;
    Email?: string;
    Aderss?: string;
    Mobile?: string;
    UserId?: string;
    Total?: number;
    Status?: string;
}

export abstract class OrderRow {
    static readonly idProperty = 'Id';
    static readonly nameProperty = 'Name';
    static readonly localTextPrefix = 'souq.Order';
    static readonly deletePermission = 'Administration:General';
    static readonly insertPermission = 'Administration:General';
    static readonly readPermission = 'Administration:General';
    static readonly updatePermission = 'Administration:General';

    static readonly Fields = fieldsProxy<OrderRow>();
}