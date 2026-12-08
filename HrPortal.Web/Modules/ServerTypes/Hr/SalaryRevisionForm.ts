import { DateEditor, DecimalEditor, initFormType, LookupEditor, PrefixedContext, StringEditor } from "@serenity-is/corelib";

export interface SalaryRevisionForm {
    EmployeeId: LookupEditor;
    EffectiveDate: DateEditor;
    AnnualCtc: DecimalEditor;
    Reason: StringEditor;
}

export class SalaryRevisionForm extends PrefixedContext {
    static readonly formKey = 'Hr.SalaryRevision';
    declare private static init: boolean;

    constructor(...args: ConstructorParameters<typeof PrefixedContext>) {
        super(...args);

        if (!SalaryRevisionForm.init) {
            SalaryRevisionForm.init = true;

            initFormType(SalaryRevisionForm, [
                'EmployeeId', LookupEditor,
                'EffectiveDate', DateEditor,
                'AnnualCtc', DecimalEditor,
                'Reason', StringEditor
            ]);
        }
    }
}