import { ColumnsBase, fieldsProxy } from "@serenity-is/corelib";
import { Column } from "@serenity-is/sleekgrid";
import { ComplaintRow } from "./ComplaintRow";
import { ComplaintStatus } from "./ComplaintStatus";

export interface ComplaintColumns {
    ComplaintId: Column<ComplaintRow>;
    EmployeeCode: Column<ComplaintRow>;
    Category: Column<ComplaintRow>;
    Subject: Column<ComplaintRow>;
    Status: Column<ComplaintRow>;
    CreatedOn: Column<ComplaintRow>;
    ResolutionNote: Column<ComplaintRow>;
}

export class ComplaintColumns extends ColumnsBase<ComplaintRow> {
    static readonly columnsKey = 'Hr.Complaint';
    static readonly Fields = fieldsProxy<ComplaintColumns>();
}

[ComplaintStatus]; // referenced types