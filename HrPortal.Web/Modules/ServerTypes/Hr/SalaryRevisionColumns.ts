import { ColumnsBase, fieldsProxy } from "@serenity-is/corelib";
import { Column } from "@serenity-is/sleekgrid";
import { SalaryRevisionRow } from "./SalaryRevisionRow";

export interface SalaryRevisionColumns {
    SalaryRevisionId: Column<SalaryRevisionRow>;
    EmployeeCode: Column<SalaryRevisionRow>;
    EffectiveDate: Column<SalaryRevisionRow>;
    AnnualCtc: Column<SalaryRevisionRow>;
    Reason: Column<SalaryRevisionRow>;
}

export class SalaryRevisionColumns extends ColumnsBase<SalaryRevisionRow> {
    static readonly columnsKey = 'Hr.SalaryRevision';
    static readonly Fields = fieldsProxy<SalaryRevisionColumns>();
}