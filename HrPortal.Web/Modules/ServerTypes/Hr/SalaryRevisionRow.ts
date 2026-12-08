import { fieldsProxy } from "@serenity-is/corelib";

export interface SalaryRevisionRow {
    SalaryRevisionId?: number;
    EmployeeId?: number;
    EffectiveDate?: string;
    AnnualCtc?: number;
    Reason?: string;
    OwnerUserId?: number;
    EmployeeCode?: string;
}

export abstract class SalaryRevisionRow {
    static readonly idProperty = 'SalaryRevisionId';
    static readonly nameProperty = 'Reason';
    static readonly localTextPrefix = 'Hr.SalaryRevision';
    static readonly deletePermission = 'Hr:Salary:Manage';
    static readonly insertPermission = 'Hr:Salary:Manage';
    static readonly readPermission = 'Hr:Salary:Read';
    static readonly updatePermission = 'Hr:Salary:Manage';

    static readonly Fields = fieldsProxy<SalaryRevisionRow>();
}