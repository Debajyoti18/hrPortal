import { EntityGrid } from "@serenity-is/corelib";
import { SalaryRevisionColumns, SalaryRevisionRow, SalaryRevisionService } from "../../ServerTypes/Hr";
import { SalaryRevisionDialog } from "./SalaryRevisionDialog";

export class SalaryRevisionGrid extends EntityGrid<SalaryRevisionRow> {
    static override [Symbol.typeInfo] = this.registerClass("HrPortal.Hr.");

    protected override getAddButtonCaption() { return "Add salary revision"; }
    protected override getButtons() {
        const buttons = super.getButtons();
        return this.hasInsertPermission() ? buttons : buttons.filter(button => button.action !== "add");
    }

    protected override getColumnsKey() { return SalaryRevisionColumns.columnsKey; }
    protected override getDialogType() { return SalaryRevisionDialog; }
    protected override getRowDefinition() { return SalaryRevisionRow; }
    protected override getService() { return SalaryRevisionService.baseUrl; }
}