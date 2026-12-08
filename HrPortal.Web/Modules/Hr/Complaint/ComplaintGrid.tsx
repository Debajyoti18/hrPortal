import { EntityGrid } from "@serenity-is/corelib";
import { ComplaintColumns, ComplaintRow, ComplaintService } from "../../ServerTypes/Hr";
import { ReviewComplaintDialog } from "./ReviewComplaintDialog";

export class ComplaintGrid extends EntityGrid<ComplaintRow> {
    static override [Symbol.typeInfo] = this.registerClass("HrPortal.Hr.");

    protected override getAddButtonCaption() { return "Raise a complaint"; }
    protected override getColumnsKey() { return ComplaintColumns.columnsKey; }
    protected override getDialogType() { return ReviewComplaintDialog; }
    protected override getRowDefinition() { return ComplaintRow; }
    protected override getService() { return ComplaintService.baseUrl; }
}