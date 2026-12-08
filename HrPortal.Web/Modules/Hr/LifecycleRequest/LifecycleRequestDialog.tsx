import { EntityDialog } from "@serenity-is/corelib";
import { LifecycleRequestForm, LifecycleRequestRow, LifecycleRequestService } from "../../ServerTypes/Hr";

export class LifecycleRequestDialog extends EntityDialog<LifecycleRequestRow, any> {
    static override [Symbol.typeInfo] = this.registerClass("HrPortal.Hr.");

    protected override getFormKey() { return LifecycleRequestForm.formKey; }
    protected override getRowDefinition() { return LifecycleRequestRow; }
    protected override getService() { return LifecycleRequestService.baseUrl; }

    protected form = new LifecycleRequestForm(this);
}