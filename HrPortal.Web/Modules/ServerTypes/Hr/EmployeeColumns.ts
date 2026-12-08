import { ColumnsBase, fieldsProxy } from "@serenity-is/corelib";
import { Column } from "@serenity-is/sleekgrid";
import { EmployeeRow } from "./EmployeeRow";
import { EmployeeStage } from "./EmployeeStage";

export interface EmployeeColumns {
    EmployeeId: Column<EmployeeRow>;
    Username: Column<EmployeeRow>;
    EmployeeCode: Column<EmployeeRow>;
    FullName: Column<EmployeeRow>;
    Designation: Column<EmployeeRow>;
    Department: Column<EmployeeRow>;
    JoinDate: Column<EmployeeRow>;
    Stage: Column<EmployeeRow>;
}

export class EmployeeColumns extends ColumnsBase<EmployeeRow> {
    static readonly columnsKey = 'Hr.Employee';
    static readonly Fields = fieldsProxy<EmployeeColumns>();
}

[EmployeeStage]; // referenced types