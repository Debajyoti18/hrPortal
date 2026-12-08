import { DateEditor, EnumEditor, initFormType, LookupEditor, PrefixedContext, StringEditor } from "@serenity-is/corelib";
import { EmployeeStage } from "./EmployeeStage";

export interface EmployeeForm {
    UserId: LookupEditor;
    EmployeeCode: StringEditor;
    FullName: StringEditor;
    Designation: StringEditor;
    Department: StringEditor;
    JoinDate: DateEditor;
    Stage: EnumEditor;
}

export class EmployeeForm extends PrefixedContext {
    static readonly formKey = 'Hr.Employee';
    declare private static init: boolean;

    constructor(...args: ConstructorParameters<typeof PrefixedContext>) {
        super(...args);

        if (!EmployeeForm.init) {
            EmployeeForm.init = true;

            initFormType(EmployeeForm, [
                'UserId', LookupEditor,
                'EmployeeCode', StringEditor,
                'FullName', StringEditor,
                'Designation', StringEditor,
                'Department', StringEditor,
                'JoinDate', DateEditor,
                'Stage', EnumEditor
            ]);
        }
    }
}

[EmployeeStage]; // referenced types