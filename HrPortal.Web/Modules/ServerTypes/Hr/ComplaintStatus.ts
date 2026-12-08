import { registerEnum } from "@serenity-is/corelib";

export enum ComplaintStatus {
    Open = 0,
    Resolved = 1
}
registerEnum(ComplaintStatus, 'HrPortal.Hr.ComplaintStatus', 'Hr.ComplaintStatus');