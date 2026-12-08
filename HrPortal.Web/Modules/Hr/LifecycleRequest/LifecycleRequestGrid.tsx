import { EntityGrid } from "@serenity-is/corelib";
import { LifecycleRequestColumns, LifecycleRequestRow, LifecycleRequestService } from "../../ServerTypes/Hr";
import { LifecycleRequestDialog } from "./LifecycleRequestDialog";

export class LifecycleRequestGrid extends EntityGrid<LifecycleRequestRow> {
    static override [Symbol.typeInfo] = this.registerClass("HrPortal.Hr.");

    protected override getColumnsKey() { return LifecycleRequestColumns.columnsKey; }
    protected override getDialogType() { return LifecycleRequestDialog; }
    protected override getRowDefinition() { return LifecycleRequestRow; }
    protected override getService() { return LifecycleRequestService.baseUrl; }
}