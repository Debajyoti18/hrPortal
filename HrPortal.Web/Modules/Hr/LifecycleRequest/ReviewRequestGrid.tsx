import { Authorization, EnumEditor } from "@serenity-is/corelib";
import { LifecycleRequestRow, LifecycleRequestStatus } from "../../ServerTypes/Hr";
import { LifecycleRequestGrid } from "./LifecycleRequestGrid";
import { ReviewRequestDialog } from "./ReviewRequestDialog";

export class ReviewRequestGrid extends LifecycleRequestGrid {
    protected override getDialogType() { return ReviewRequestDialog; }

    protected override getAddButtonCaption() { return "New request"; }

    protected override getButtons() {
        const buttons = super.getButtons();
        return Authorization.hasPermission(LifecycleRequestRow.updatePermission)
            ? buttons : buttons.filter(button => !button.cssClass?.includes("add-button"));
    }

    protected override getQuickFilters() {
        const filters = super.getQuickFilters();
        const status = filters.find(filter => filter.field === LifecycleRequestRow.Fields.Status);
        if (status && Authorization.hasPermission(LifecycleRequestRow.updatePermission))
            status.init = widget => { (widget as EnumEditor).value = String(LifecycleRequestStatus.Pending); };

        return filters;
    }
}
