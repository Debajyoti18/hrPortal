import { EntityDialog } from "@serenity-is/corelib";
import { EmployeeForm, EmployeeRow, EmployeeService } from "../../ServerTypes/Hr";

export class EmployeeDialog extends EntityDialog<EmployeeRow, any> {
    static override [Symbol.typeInfo] = this.registerClass("HrPortal.Hr.");

    protected override getFormKey() { return EmployeeForm.formKey; }
    protected override getRowDefinition() { return EmployeeRow; }
    protected override getService() { return EmployeeService.baseUrl; }

    protected form = new EmployeeForm(this);
}