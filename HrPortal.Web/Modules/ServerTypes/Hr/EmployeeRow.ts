import { fieldsProxy, getLookup, getLookupAsync } from "@serenity-is/corelib";
import { EmployeeStage } from "./EmployeeStage";

export interface EmployeeRow {
    EmployeeId?: number;
    UserId?: number;
    EmployeeCode?: string;
    FullName?: string;
    Designation?: string;
    Department?: string;
    JoinDate?: string;
    Stage?: EmployeeStage;
    Username?: string;
}

export abstract class EmployeeRow {
    static readonly idProperty = 'EmployeeId';
    static readonly nameProperty = 'EmployeeCode';
    static readonly localTextPrefix = 'Hr.Employee';
    static readonly lookupKey = 'Hr.Employee';

    /** [DEPRECATED] use getLookupAsync instead */
    static getLookup() { return getLookup<EmployeeRow>('Hr.Employee') }
    static async getLookupAsync() { return getLookupAsync<EmployeeRow>('Hr.Employee') }

    static readonly deletePermission = 'Hr:Employees:Manage';
    static readonly insertPermission = 'Hr:Employees:Manage';
    static readonly readPermission = 'Hr:Employees:Read';
    static readonly updatePermission = 'Hr:Employees:Manage';

    static readonly Fields = fieldsProxy<EmployeeRow>();
}