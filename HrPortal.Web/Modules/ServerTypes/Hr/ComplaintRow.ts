import { fieldsProxy } from "@serenity-is/corelib";
import { ComplaintStatus } from "./ComplaintStatus";

export interface ComplaintRow {
    ComplaintId?: number;
    EmployeeId?: number;
    Category?: string;
    Subject?: string;
    Details?: string;
    Status?: ComplaintStatus;
    CreatedOn?: string;
    ResolutionNote?: string;
    OwnerUserId?: number;
    EmployeeCode?: string;
}

export abstract class ComplaintRow {
    static readonly idProperty = 'ComplaintId';
    static readonly nameProperty = 'Subject';
    static readonly localTextPrefix = 'Hr.Complaint';
    static readonly deletePermission = 'Hr:Complaints:Manage';
    static readonly insertPermission = 'Hr:Complaints:Create';
    static readonly readPermission = 'Hr:Complaints:Read';
    static readonly updatePermission = 'Hr:Complaints:Manage';

    static readonly Fields = fieldsProxy<ComplaintRow>();
}