# Deploy HrPortal on Render Free

[![Deploy to Render](https://render.com/images/deploy-to-render-button.svg)](https://render.com/deploy?repo=https://github.com/Debajyoti18/hrPortal)

1. Push the deployment files to the root of your GitHub repo. The root should contain `render.yaml`, `Dockerfile`, and the `HrPortal.Web` folder.
2. Click **Deploy to Render** and sign in. Connect the GitHub repository if Render asks. The alternative in the Render dashboard is **New → Blueprint**.
3. Confirm that the instance plan is **Free** and create the Blueprint. Wait for the web service to show **Live**, then open its `.onrender.com` URL.
4. Open the service’s **Environment** tab to get the generated sign-in passwords.

| Username | Render environment variable for the password |
| --- | --- |
| `hr.demo` | `HostedDemo__HrPassword` |
| `maya.patel` or `arjun.mehta` | `HostedDemo__EmployeePassword` |
| `admin` | `HostedDemo__AdminPassword` |

The service runs with fictional demo records. The Free plan sleeps after 15 minutes without traffic, and the first visit after sleep can take about a minute. Render clears the temporary SQLite database on sleep, restart, or redeploy. On an empty database the app recreates the sample data and the same demo logins from the Render environment variables. Use this link to demonstrate the app with sample data. [Render Free services](https://render.com/docs/free)
