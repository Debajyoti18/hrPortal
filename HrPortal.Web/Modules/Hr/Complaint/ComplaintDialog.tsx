import { EntityDialog } from "@serenity-is/corelib";
import { ComplaintForm, ComplaintRow, ComplaintService } from "../../ServerTypes/Hr";

export class ComplaintDialog extends EntityDialog<ComplaintRow, any> {
    static override [Symbol.typeInfo] = this.registerClass("HrPortal.Hr.");

    protected override getFormKey() { return ComplaintForm.formKey; }
    protected override getRowDefinition() { return ComplaintRow; }
    protected override getService() { return ComplaintService.baseUrl; }

    protected form = new ComplaintForm(this);
}