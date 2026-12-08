import { confirmDialog, notifySuccess, resolveUrl } from "@serenity-is/corelib";
import {
    ComplaintService, ComplaintStatus, EmployeeRow, EmployeeService, EmployeeStage,
    LifecycleRequestRow, LifecycleRequestService, LifecycleRequestStatus, LifecycleRequestType,
    SalaryRevisionRow, SalaryRevisionService
} from "../../ServerTypes/Hr";

const stages = ["Onboarding", "Probation", "Confirmed", "Resignation", "Exit"];
const requestTypes = [
    { title: "Promotion review", action: "Request promotion review", icon: "fa-arrow-up" },
    { title: "Transfer", action: "Request transfer", icon: "fa-exchange" },
    { title: "Salary revision", action: "Request salary revision", icon: "fa-line-chart" },
    { title: "Resignation", action: "Submit resignation", icon: "fa-sign-out" },
    { title: "Exit clearance", action: "Start exit clearance", icon: "fa-check-square-o" }
];

const dateFormat = new Intl.DateTimeFormat("en-IN", { day: "numeric", month: "short", year: "numeric", timeZone: "UTC" });
const money = new Intl.NumberFormat("en-IN", { style: "currency", currency: "INR", maximumFractionDigits: 2 });

function date(value?: string) {
    return value ? dateFormat.format(new Date(value)) : "—";
}

function link(path: string) {
    return resolveUrl("~/" + path);
}

function icon(name: string) {
    return <i class={"fa " + name} aria-hidden="true"></i>;
}

function stageTracker(stage: EmployeeStage) {
    return <section class="hr-panel hr-journey" aria-labelledby="stage-title">
        <header class="hr-panel-head">
            <h2 id="stage-title">Employment journey</h2>
            <span class="hr-badge hr-active">{stages[stage]}</span>
        </header>
        <ol class="hr-steps">
            {stages.map((name, index) => <li class={index === stage ? "is-current" : index < stage ? "is-done" : ""}
                aria-current={index === stage ? "step" : undefined}>
                <span class="hr-step-dot">{index < stage ? icon("fa-check") : index + 1}</span>
                <span>{name}</span>
            </li>)}
        </ol>
    </section>;
}

function salaryHistory(salaries: SalaryRevisionRow[]) {
    return <section class="hr-panel" aria-labelledby="salary-title">
        <header class="hr-panel-head">
            <h2 id="salary-title">Salary history</h2>
            <a href={link("Hr/SalaryRevision")}>View salary records {icon("fa-arrow-right")}</a>
        </header>
        {salaries.length ? <div class="hr-table-wrap"><table class="hr-table">
            <thead><tr><th>Effective date</th><th>Change reason</th><th class="hr-number">Annual CTC</th></tr></thead>
            <tbody>{salaries.slice(0, 6).map(row => <tr>
                <td>{date(row.EffectiveDate)}</td><td>{row.Reason}</td>
                <td class="hr-number">{money.format(row.AnnualCtc)}</td>
            </tr>)}</tbody>
        </table></div> : <p class="hr-empty">No salary revisions are recorded yet.</p>}
    </section>;
}

function recentRequests(requests: LifecycleRequestRow[]) {
    const statuses = ["Pending", "Approved", "Rejected"];
    const styles = ["hr-pending", "hr-active", "hr-rejected"];
    return <section class="hr-panel" aria-labelledby="requests-title">
        <header class="hr-panel-head">
            <h2 id="requests-title">Recent requests</h2>
            <a href={link("Hr/LifecycleRequest")}>View requests {icon("fa-arrow-right")}</a>
        </header>
        {requests.length ? <div class="hr-table-wrap"><table class="hr-table">
            <thead><tr><th>Request</th><th>Submitted</th><th>Status</th></tr></thead>
            <tbody>{requests.slice(0, 5).map(row => <tr>
                <td>
                    <strong>{requestTypes[row.RequestType]?.title}</strong>
                    {row.DecisionNote && <small class="hr-note">{row.DecisionNote}</small>}
                </td>
                <td>{date(row.RequestedOn)}</td>
                <td><span class={"hr-badge " + styles[row.Status]}>{statuses[row.Status]}</span></td>
            </tr>)}</tbody>
        </table></div> : <p class="hr-empty">Your submitted requests will appear here.</p>}
    </section>;
}

async function employeeDashboard(root: HTMLElement) {
    const [profile, salary, activity] = await Promise.all([
        EmployeeService.List({ Take: 1 }),
        SalaryRevisionService.List({ Sort: ["EffectiveDate DESC", "SalaryRevisionId DESC"] }),
        LifecycleRequestService.List({ Sort: ["RequestedOn DESC", "RequestId DESC"] })
    ]);

    const employee: EmployeeRow | undefined = profile.Entities?.[0];
    if (!employee) {
        root.replaceChildren(<section class="hr-panel hr-empty" role="status">
            Your account has no employee record yet. Contact HR to link your profile.
        </section>);
        return;
    }

    const salaries = salary.Entities ?? [];
    const requests = activity.Entities ?? [];
    const today = new Date().toISOString().slice(0, 10);
    const current = salaries.find(row => row.EffectiveDate?.slice(0, 10) <= today);
    const stage = employee.Stage ?? EmployeeStage.Onboarding;
    const resignationApproved = requests.some(row =>
        row.RequestType === LifecycleRequestType.Resignation && row.Status === LifecycleRequestStatus.Approved);
    const canStart = (type: LifecycleRequestType) => {
        if (requests.some(row => row.RequestType === type && row.Status === LifecycleRequestStatus.Pending))
            return false;
        if (stage === EmployeeStage.Exit)
            return false;
        if (type === LifecycleRequestType.ExitClearance)
            return stage === EmployeeStage.Resignation && resignationApproved;
        return type !== LifecycleRequestType.Resignation || stage !== EmployeeStage.Resignation;
    };

    function submit(type: LifecycleRequestType, button: HTMLButtonElement) {
        confirmDialog(`Send this ${requestTypes[type].title.toLowerCase()} request to HR?`, () => {
            button.disabled = true;
            void Promise.resolve(LifecycleRequestService.Create({ Entity: { RequestType: type } }))
                .then(async () => {
                    notifySuccess("Request sent to HR.");
                    await employeeDashboard(root);
                })
                .catch(() => { button.disabled = false; });
        });
    }

    root.replaceChildren(
        <header class="hr-page-head">
            <div>
                <p class="hr-context">Employee self-service</p>
                <h1>My dashboard</h1>
            </div>
            <a class="hr-button hr-secondary" href={link("Hr/Complaint")}>{icon("fa-comment-o")} My complaints</a>
        </header>,
        <section class="hr-hero" aria-label="Employee profile and current salary">
            <div class="hr-profile">
                <span class="hr-profile-icon">{icon("fa-id-card-o")}</span>
                <div>
                    <h2>{employee.FullName}</h2>
                    <p>{employee.Designation} · {employee.Department}</p>
                    <p class="hr-profile-detail">{employee.EmployeeCode} · Joined {date(employee.JoinDate)}</p>
                </div>
            </div>
            <div class="hr-current">
                <p>Current annual CTC</p>
                <strong>{current ? money.format(current.AnnualCtc) : "—"}</strong>
                <span>{current ? `Effective ${date(current.EffectiveDate)}` : "No effective revision yet"}</span>
            </div>
        </section>,
        stageTracker(stage),
        <div class="hr-dashboard-columns">
            <div class="hr-stack">{salaryHistory(salaries)}{recentRequests(requests)}</div>
            <section class="hr-panel hr-action-panel" aria-labelledby="actions-title">
                <header class="hr-panel-head"><h2 id="actions-title">Start a request</h2></header>
                <div class="hr-actions">
                    {requestTypes.map(({ action, icon: name }, index) =>
                        <button type="button" class="hr-action" disabled={!canStart(index)}
                            onClick={event => submit(index, event.currentTarget)}>
                            <span class="hr-action-icon">{icon(name)}</span>
                            <span>{action}</span>{icon("fa-angle-right")}
                        </button>)}
                </div>
                {stage !== EmployeeStage.Exit && !resignationApproved &&
                    <p class="hr-action-hint">{icon("fa-lock")} Exit clearance unlocks after HR approves your resignation.</p>}
            </section>
        </div>
    );
}

async function hrDashboard(root: HTMLElement) {
    const [employees, pending, open] = await Promise.all([
        EmployeeService.List({ Take: 1 }),
        LifecycleRequestService.List({ Take: 1, EqualityFilter: { Status: LifecycleRequestStatus.Pending } }),
        ComplaintService.List({ Take: 1, EqualityFilter: { Status: ComplaintStatus.Open } })
    ]);
    const shortcuts = [
        ["Pending requests", pending.TotalCount, "Hr/LifecycleRequest", "fa-inbox"],
        ["Open complaints", open.TotalCount, "Hr/Complaint", "fa-comment-o"],
        ["Employees", employees.TotalCount, "Hr/Employee", "fa-users"]
    ] as const;

    root.replaceChildren(
        <header class="hr-page-head">
            <div><p class="hr-context">Human resources</p><h1>HR workspace</h1></div>
            <a class="hr-button hr-primary" href={link("Hr/SalaryRevision")}>{icon("fa-line-chart")} Manage salary revisions</a>
        </header>,
        <section class="hr-hero" aria-label="HR work queues">
            <div class="hr-profile">
                <span class="hr-profile-icon">{icon("fa-briefcase")}</span>
                <div><h2>Employee operations</h2><p>Review requests, resolve complaints, and manage employee records.</p></div>
            </div>
        </section>,
        <section class="hr-shortcuts" aria-label="Work queues">
            {shortcuts.map(([title, count, path, symbol]) => <a class="hr-panel hr-shortcut" href={link(path)}>
                <span class="hr-action-icon">{icon(symbol)}</span>
                <span><strong>{count ?? "—"}</strong><span>{title}</span></span>
                {icon("fa-arrow-right")}
            </a>)}
        </section>
    );
}

export default async function init() {
    const root = document.getElementById("hr-dashboard");
    if (!root)
        return;

    try {
        await (root.dataset.isHr === "true" ? hrDashboard(root) : employeeDashboard(root));
    } catch {
        root.replaceChildren(<p class="hr-panel hr-empty" role="alert">
            The workspace could not load. Refresh the page to try again.
        </p>);
    }
}
