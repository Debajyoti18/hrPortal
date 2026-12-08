import { proxyTexts } from "@serenity-is/corelib";

export const HrDbTexts: {
    asKey(): typeof HrDbTexts;
    asTry(): typeof HrDbTexts;
    Complaint: {
        asKey(): typeof HrDbTexts.Complaint;
        asTry(): typeof HrDbTexts.Complaint;
        readonly Category: string;
        readonly ComplaintId: string;
        readonly CreatedOn: string;
        readonly Details: string;
        readonly EmployeeCode: string;
        readonly EmployeeId: string;
        readonly EntityPlural: string;
        readonly EntitySingular: string;
        readonly OwnerUserId: string;
        readonly ResolutionNote: string;
        readonly Status: string;
        readonly Subject: string;
    };
    Employee: {
        asKey(): typeof HrDbTexts.Employee;
        asTry(): typeof HrDbTexts.Employee;
        readonly Department: string;
        readonly Designation: string;
        readonly EmployeeCode: string;
        readonly EmployeeId: string;
        readonly EntityPlural: string;
        readonly EntitySingular: string;
        readonly FullName: string;
        readonly JoinDate: string;
        readonly Stage: string;
        readonly UserId: string;
        readonly Username: string;
    };
    LifecycleRequest: {
        asKey(): typeof HrDbTexts.LifecycleRequest;
        asTry(): typeof HrDbTexts.LifecycleRequest;
        readonly DecidedOn: string;
        readonly DecisionNote: string;
        readonly EmployeeCode: string;
        readonly EmployeeId: string;
        readonly EntityPlural: string;
        readonly EntitySingular: string;
        readonly OwnerUserId: string;
        readonly RequestId: string;
        readonly RequestType: string;
        readonly RequestedOn: string;
        readonly Status: string;
    };
    SalaryRevision: {
        asKey(): typeof HrDbTexts.SalaryRevision;
        asTry(): typeof HrDbTexts.SalaryRevision;
        readonly AnnualCtc: string;
        readonly EffectiveDate: string;
        readonly EmployeeCode: string;
        readonly EmployeeId: string;
        readonly EntityPlural: string;
        readonly EntitySingular: string;
        readonly OwnerUserId: string;
        readonly Reason: string;
        readonly SalaryRevisionId: string;
    };
} = /*#__PURE__*/ proxyTexts({}, 'Db.Hr.', {
    Complaint: {},
    Employee: {},
    LifecycleRequest: {},
    SalaryRevision: {}
}) as any;