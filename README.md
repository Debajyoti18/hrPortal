# HrPortal

An employee self-service portal built from the Serene 10.12.1 template. It uses ASP.NET Core on .NET 10, TypeScript, Serenity and SQLite.

## Run on your desktop

1. Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) and [Node.js 24 LTS](https://nodejs.org/). Node.js includes npm. The first build downloads dependencies from NuGet and npm.
2. Extract the ZIP and open PowerShell or Terminal in the extracted `HrPortal` folder.
3. Run these commands from that folder.

   ```sh
   cd HrPortal.Web
   npm install
   dotnet build
   dotnet run --no-build --launch-profile Kestrel
   ```

4. Open [http://localhost:5000](http://localhost:5000) in your desktop browser. Keep the terminal open while you use the portal. Press **Ctrl+C** to stop it.

SQLite starts automatically. The database is `HrPortal.Web/App_Data/HrPortal.db`. The first launch applies the migrations and creates the demo accounts. Later launches keep your changes. If port 5000 is already in use, add `--urls http://localhost:5050` to the last command and open that address instead. On Windows, you can also open `HrPortal.slnx` in a Visual Studio version that supports .NET 10 and run the Kestrel profile.

## Demo logins

All three demo accounts use `HrPortalDemo!2026`.

| Username | Role | What you can try |
| --- | --- | --- |
| `hr.demo` | HR | Review the pending queue, resolve complaints, add salary revisions and manage employee records. |
| `maya.patel` | Employee | View Maya’s stage and salary history, submit a request and raise a complaint. |
| `arjun.mehta` | Employee | View Arjun’s separate salary history, pending salary request and open complaint. |

Use separate browser profiles or private windows to keep an HR and an employee session open at the same time. To try the entire lifecycle, sign in as Maya, submit a resignation, approve it as HR and refresh Maya’s dashboard. Start exit clearance from the dashboard and approve it as HR to move Maya to Exit.

The project seeds sample data only in Development when `DemoData:Enabled` is true. Keep the demo accounts and the Serene template’s default admin credentials on a local demo database.

tenancy/using_serenity_service_behaviors)
