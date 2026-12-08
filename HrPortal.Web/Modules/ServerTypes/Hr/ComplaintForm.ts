import { DateEditor, EnumEditor, initFormType, LookupEditor, PrefixedContext, StringEditor, TextAreaEditor } from "@serenity-is/corelib";
import { ComplaintStatus } from "./ComplaintStatus";

export interface ComplaintForm {
    EmployeeId: LookupEditor;
    Category: StringEditor;
    Subject: StringEditor;
    Details: TextAreaEditor;
    Status: EnumEditor;
    CreatedOn: DateEditor;
    ResolutionNote: StringEditor;
}

export class ComplaintForm extends PrefixedContext {
    static readonly formKey = 'Hr.Complaint';
    declare private static init: boolean;

    constructor(...args: ConstructorParameters<typeof PrefixedContext>) {
        super(...args);

        if (!ComplaintForm.init) {
            ComplaintForm.init = true;

            initFormType(ComplaintForm, [
                'EmployeeId', LookupEditor,
                'Category', StringEditor,
                'Subject', StringEditor,
                'Details', TextAreaEditor,
                'Status', EnumEditor,
                'CreatedOn', DateEditor,
                'ResolutionNote', StringEditor
            ]);
        }
    }
}

[ComplaintStatus]; // referenced types