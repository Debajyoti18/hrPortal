import { Authorization, notifySuccess, SubDialogHelper, ToolButton } from "@serenity-is/corelib";
import { ComplaintResolutionService, ComplaintRow, ComplaintStatus } from "../../ServerTypes/Hr";
import { noteDialog } from "../Workflow/NoteDialog";
import { ComplaintDialog } from "./ComplaintDialog";

export class ReviewComplaintDialog extends ComplaintDialog {
    protected override getPropertyItems() {
        const items = super.getPropertyItems();
        return Authorization.hasPermission(ComplaintRow.updatePermission)
            ? items : items.filter(item => item.name !== ComplaintRow.Fields.EmployeeId);
    }

    protected override getToolbarButtons(): ToolButton[] {
        return [...super.getToolbarButtons(), {
            title: "Resolve complaint",
            icon: "fa fa-check",
            visible: () => this.isEditMode() && this.entity?.Status === ComplaintStatus.Open &&
                Authorization.hasPermission(ComplaintRow.updatePermission),
            onClick: () => noteDialog("Resolve complaint", "Resolution note", "Resolve", async note => {
                await ComplaintResolutionService.Resolve({ ComplaintId: this.entityId, Note: note });
                notifySuccess("Complaint resolved.");
                SubDialogHelper.triggerDataChange(this);
                this.dialogClose();
            })
        }];
    }
}
