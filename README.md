# HrPortal

HrPortal is an employee self-service portal built with Serenity (Serene 10.12.1), ASP.NET Core on .NET 10, TypeScript, and SQLite. Employees can view their compensation history and submit requests or complaints. HR can review those submissions, record decisions, and manage employee records.






## Screenshots

### Sign in

Employees and HR staff use the same sign-in page. Their role determines which workspace they see.

<img width="1917" height="892" alt="Screenshot 2026-12-09 092709" src="https://github.com/user-attachments/assets/f2186f0f-c129-495f-8933-4877a18e4139" />


### HR workspace

HR can review pending requests, resolve open complaints, manage employee profiles, and add salary revisions.

<img width="1913" height="892" alt="Screenshot 2026-12-09 092820" src="https://github.com/user-attachments/assets/cbd2acc5-cd78-4697-ada7-8899a260e406" />


### Employee dashboard

Employees can see their employment stage, current annual compensation, salary history, and recent requests. Exit clearance becomes available after HR approves a resignation.

<img width="1908" height="863" alt="Screenshot 2026-12-09 092922" src="https://github.com/user-attachments/assets/832ac6d8-8383-410c-b9f9-786efd653fb8" />

## Workflow demo

Maya submits a resignation and HR approves it with a note. That unlocks exit clearance. After Maya submits the clearance request and HR approves it, her dashboard shows the **Exit** stage and both approval notes.


<img width="1120" height="800" alt="lifecycle-flow" src="https://github.com/user-attachments/assets/7647c3d4-381d-4395-adb0-f8327053560a" />

## What you can do

| Role | Main actions |
| --- | --- |
| Employee | View your own salary records, file a complaint, or submit a promotion review, transfer, salary revision, resignation, or exit clearance request. |
| HR | Manage employee profiles and salary revisions, approve or reject lifecycle requests with a note, and resolve complaints. |

The ASP.NET Core services check permissions on the server. Employee access is scoped to the signed-in user's own records.

## Run on your desktop

1. Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) and [Node.js 24 LTS](https://nodejs.org/).
2. Clone this repository or extract the source ZIP. Open a terminal in the folder containing `HrPortal.slnx`.
3. Run the following commands.

   ```sh
   cd HrPortal.Web
   npm install
   dotnet build
   dotnet run --no-build --launch-profile Kestrel
   ```

4. Open [http://localhost:5000](http://localhost:5000). Press **Ctrl+C** in the terminal to stop the app.

The first Development launch applies database migrations and seeds demo records in `HrPortal.Web/App_Data/HrPortal.db`. Local changes are saved in that file.

## Local demo accounts

The local Development demo accounts use `HrPortalDemo!2026`.

| Username | Role | What you can try |
| --- | --- | --- |
| `hr.demo` | HR | Review requests, resolve complaints, add salary revisions, and manage employee records. |
| `maya.patel` | Employee | View Maya's stage and salary history, submit a request, or raise a complaint. |
| `arjun.mehta` | Employee | View Arjun's own salary history, pending request, and open complaint. |

Use separate browser profiles to keep an employee and HR signed in at the same time. To try the lifecycle workflow, submit a resignation as Maya, approve it as HR, then refresh Maya's dashboard to unlock exit clearance.

The Render deployment uses its own generated passwords. [See the deployment instructions](DEPLOY.md).
