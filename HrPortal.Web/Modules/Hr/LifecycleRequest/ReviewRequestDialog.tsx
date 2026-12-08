import { Authorization, notifySuccess, SubDialogHelper, ToolButton } from "@serenity-is/corelib";
import { LifecycleRequestRow, LifecycleRequestStatus, RequestDecisionService } from "../../ServerTypes/Hr";
import { noteDialog } from "../Workflow/NoteDialog";
import { LifecycleRequestDialog } from "./LifecycleRequestDialog";

export class ReviewRequestDialog extends LifecycleRequestDialog {
    protected override getPropertyItems() {
        const items = super.getPropertyItems();
        return Authorization.hasPermission(LifecycleRequestRow.updatePermission)
            ? items : items.filter(item => item.name !== LifecycleRequestRow.Fields.EmployeeId);
    }

    protected override getToolbarButtons(): ToolButton[] {
        const buttons = super.getToolbarButtons();
        for (const button of buttons) {
            if (button.cssClass?.includes("save-and-close-button") || button.cssClass?.includes("apply-changes-button"))
                button.visible = () => this.isNew() && this.hasInsertPermission();
        }

        const visible = () => this.isEditMode() && !this.isDeleted() &&
            this.entity?.Status === LifecycleRequestStatus.Pending &&
            Authorization.hasPermission(LifecycleRequestRow.updatePermission);

        buttons.push({
            title: "Approve", icon: "fa fa-check", visible,
            onClick: () => this.decide(LifecycleRequestStatus.Approved)
        }, {
            title: "Reject", icon: "fa fa-times", visible,
            onClick: () => this.decide(LifecycleRequestStatus.Rejected)
        });

        return buttons;
    }

    private decide(decision: LifecycleRequestStatus) {
        const action = decision === LifecycleRequestStatus.Approved ? "Approve" : "Reject";
        noteDialog(`${action} request`, "Decision note", action, async note => {
            await RequestDecisionService.Decide({ RequestId: this.entityId, Decision: decision, Note: note });
            notifySuccess(decision === LifecycleRequestStatus.Approved ? "Request approved." : "Request rejected.");
            SubDialogHelper.triggerDataChange(this);
            this.dialogClose();
        });
    }
}
