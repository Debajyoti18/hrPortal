import { registerEnum } from "@serenity-is/corelib";

export enum LifecycleRequestStatus {
    Pending = 0,
    Approved = 1,
    Rejected = 2
}
registerEnum(LifecycleRequestStatus, 'HrPortal.Hr.LifecycleRequestStatus', 'Hr.LifecycleRequestStatus');