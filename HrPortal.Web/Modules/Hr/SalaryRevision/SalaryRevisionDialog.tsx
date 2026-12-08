import { Authorization, EntityDialog } from "@serenity-is/corelib";
import { SalaryRevisionForm, SalaryRevisionRow, SalaryRevisionService } from "../../ServerTypes/Hr";

export class SalaryRevisionDialog extends EntityDialog<SalaryRevisionRow, any> {
    static override [Symbol.typeInfo] = this.registerClass("HrPortal.Hr.");

    protected override getFormKey() { return SalaryRevisionForm.formKey; }
    protected override getRowDefinition() { return SalaryRevisionRow; }
    protected override getService() { return SalaryRevisionService.baseUrl; }

    protected override getPropertyItems() {
        const items = super.getPropertyItems();
        return Authorization.hasPermission(SalaryRevisionRow.updatePermission)
            ? items : items.filter(item => item.name !== SalaryRevisionRow.Fields.EmployeeId);
    }

    protected form = new SalaryRevisionForm(this);
}