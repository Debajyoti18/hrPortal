import { DateEditor, EnumEditor, initFormType, LookupEditor, PrefixedContext, StringEditor } from "@serenity-is/corelib";
import { LifecycleRequestStatus } from "./LifecycleRequestStatus";
import { LifecycleRequestType } from "./LifecycleRequestType";

export interface LifecycleRequestForm {
    EmployeeId: LookupEditor;
    RequestType: EnumEditor;
    Status: EnumEditor;
    RequestedOn: DateEditor;
    DecidedOn: DateEditor;
    DecisionNote: StringEditor;
}

export class LifecycleRequestForm extends PrefixedContext {
    static readonly formKey = 'Hr.LifecycleRequest';
    declare private static init: boolean;

    constructor(...args: ConstructorParameters<typeof PrefixedContext>) {
        super(...args);

        if (!LifecycleRequestForm.init) {
            LifecycleRequestForm.init = true;

            initFormType(LifecycleRequestForm, [
                'EmployeeId', LookupEditor,
                'RequestType', EnumEditor,
                'Status', EnumEditor,
                'RequestedOn', DateEditor,
                'DecidedOn', DateEditor,
                'DecisionNote', StringEditor
            ]);
        }
    }
}

[LifecycleRequestType, LifecycleRequestStatus]; // referenced types