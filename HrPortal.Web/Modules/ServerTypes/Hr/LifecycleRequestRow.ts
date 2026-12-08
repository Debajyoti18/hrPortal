import { fieldsProxy } from "@serenity-is/corelib";
import { LifecycleRequestStatus } from "./LifecycleRequestStatus";
import { LifecycleRequestType } from "./LifecycleRequestType";

export interface LifecycleRequestRow {
    RequestId?: number;
    EmployeeId?: number;
    RequestType?: LifecycleRequestType;
    Status?: LifecycleRequestStatus;
    RequestedOn?: string;
    DecidedOn?: string;
    DecisionNote?: string;
    OwnerUserId?: number;
    EmployeeCode?: string;
}

export abstract class LifecycleRequestRow {
    static readonly idProperty = 'RequestId';
    static readonly nameProperty = 'DecisionNote';
    static readonly localTextPrefix = 'Hr.LifecycleRequest';
    static readonly deletePermission = 'Hr:Requests:Manage';
    static readonly insertPermission = 'Hr:Requests:Create';
    static readonly readPermission = 'Hr:Requests:Read';
    static readonly updatePermission = 'Hr:Requests:Manage';

    static readonly Fields = fieldsProxy<LifecycleRequestRow>();
}