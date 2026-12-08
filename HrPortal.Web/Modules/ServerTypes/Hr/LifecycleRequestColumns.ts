import { ColumnsBase, fieldsProxy } from "@serenity-is/corelib";
import { Column } from "@serenity-is/sleekgrid";
import { LifecycleRequestRow } from "./LifecycleRequestRow";
import { LifecycleRequestType } from "./LifecycleRequestType";

export interface LifecycleRequestColumns {
    RequestId: Column<LifecycleRequestRow>;
    EmployeeCode: Column<LifecycleRequestRow>;
    RequestType: Column<LifecycleRequestRow>;
    Status: Column<LifecycleRequestRow>;
    RequestedOn: Column<LifecycleRequestRow>;
    DecidedOn: Column<LifecycleRequestRow>;
    DecisionNote: Column<LifecycleRequestRow>;
}

export class LifecycleRequestColumns extends ColumnsBase<LifecycleRequestRow> {
    static readonly columnsKey = 'Hr.LifecycleRequest';
    static readonly Fields = fieldsProxy<LifecycleRequestColumns>();
}

[LifecycleRequestType]; // referenced types