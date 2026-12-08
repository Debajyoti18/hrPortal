import { registerEnum } from "@serenity-is/corelib";

export enum EmployeeStage {
    Onboarding = 0,
    Probation = 1,
    Confirmed = 2,
    Resignation = 3,
    Exit = 4
}
registerEnum(EmployeeStage, 'HrPortal.Hr.EmployeeStage', 'Hr.EmployeeStage');