import { registerEnum } from "@serenity-is/corelib";

export enum LifecycleRequestType {
    Promotion = 0,
    Transfer = 1,
    SalaryRevision = 2,
    Resignation = 3,
    ExitClearance = 4
}
registerEnum(LifecycleRequestType, 'HrPortal.Hr.LifecycleRequestType', 'Hr.LifecycleRequestType');