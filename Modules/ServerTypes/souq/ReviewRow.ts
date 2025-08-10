import { fieldsProxy } from "@serenity-is/corelib";

export interface ReviewRow {
    Id?: number;
    Email?: string;
    Subject?: string;
    Description?: string;
    Name?: string;
}

export abstract class ReviewRow {
    static readonly idProperty = 'Id';
    static readonly nameProperty = 'Email';
    static readonly localTextPrefix = 'souq.Review';
    static readonly deletePermission = 'Review';
    static readonly insertPermission = 'Review';
    static readonly readPermission = 'Review';
    static readonly updatePermission = 'Review';

    static readonly Fields = fieldsProxy<ReviewRow>();
}