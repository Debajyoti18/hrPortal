using Dapper;
using HrPortal.Administration;

namespace HrPortal.Hr;

internal static class HrDemoData
{
    private const string DemoPassword = "HrPortalDemo!2026";
    private const string HrUsername = "hr.demo";

    internal static void Seed(ISqlConnections connections) =>
        Seed(connections, DemoPassword, DemoPassword, adminPassword: null);

    internal static void SeedHosted(ISqlConnections connections, string? hrPassword, string? employeePassword, string? adminPassword)
    {
        string[] passwords = [
            HostedPassword(hrPassword, "HostedDemo__HrPassword"),
            HostedPassword(employeePassword, "HostedDemo__EmployeePassword"),
            HostedPassword(adminPassword, "HostedDemo__AdminPassword")
        ];

        if (passwords.Distinct(StringComparer.Ordinal).Count() != passwords.Length)
            throw new InvalidOperationException("Use different passwords for the hosted demo roles.");

        Seed(connections, passwords[0], passwords[1], passwords[2]);
    }

    private static string HostedPassword(string? password, string setting)
    {
        if (string.IsNullOrWhiteSpace(password) || password.Length < 16 || password.Length > 50 ||
            password != password.Trim() || password == DemoPassword)
            throw new InvalidOperationException($"Set {setting} to a generated password of 16 to 50 characters.");

        return password;
    }

    private static void Seed(ISqlConnections connections, string hrPassword, string employeePassword, string? adminPassword)
    {
        using var connection = connections.NewByKey("Default");
        using var uow = new UnitOfWork(connection);
        if (adminPassword is not null)
        {
            ReplaceDefaultPassword(connection, "admin", "serenity", adminPassword);
            ReplaceDefaultPassword(connection, HrUsername, DemoPassword, hrPassword);
            ReplaceDefaultPassword(connection, "maya.patel", DemoPassword, employeePassword);
            ReplaceDefaultPassword(connection, "arjun.mehta", DemoPassword, employeePassword);
        }

        if (connection.QuerySingle<int>("SELECT COUNT(*) FROM Users WHERE Username = @Username",
            new { Username = HrUsername }) != 0)
        {
            uow.Commit();
            return;
        }

        CreateUser(connection, HrUsername, hrPassword, "HR demo", "HR");
        var maya = CreateEmployee(connection, "maya.patel", employeePassword, "Maya Patel", "EMP-101",
            "Software engineer", "Engineering", new DateTime(2023, 7, 10), EmployeeStage.Confirmed);
        var arjun = CreateEmployee(connection, "arjun.mehta", employeePassword, "Arjun Mehta", "EMP-102",
            "People operations associate", "People operations", new DateTime(2024, 8, 5), EmployeeStage.Probation);

        AddSalary(connection, maya, new DateTime(2023, 7, 10), 780_000m, "Starting compensation");
        AddSalary(connection, maya, new DateTime(2025, 4, 1), 920_000m, "Annual review");
        AddSalary(connection, maya, new DateTime(2026, 4, 1), 1_080_000m, "Annual review");
        AddSalary(connection, arjun, new DateTime(2024, 8, 5), 620_000m, "Starting compensation");
        AddSalary(connection, arjun, new DateTime(2025, 10, 1), 695_000m, "Compensation adjustment");

        var now = DateTime.UtcNow;
        connection.Insert(new LifecycleRequestRow
        {
            EmployeeId = arjun,
            RequestType = LifecycleRequestType.SalaryRevision,
            Status = LifecycleRequestStatus.Pending,
            RequestedOn = now.AddDays(-1)
        });

        connection.Insert(new ComplaintRow
        {
            EmployeeId = arjun,
            Category = "Workplace facilities",
            Subject = "Meeting room access",
            Details = "Please check why my badge no longer opens the fourth-floor meeting room.",
            Status = ComplaintStatus.Open,
            CreatedOn = now.AddDays(-2)
        });

        uow.Commit();
    }

    private static void ReplaceDefaultPassword(IDbConnection connection, string username, string defaultPassword, string replacement)
    {
        var salt = connection.QuerySingleOrDefault<string>("SELECT PasswordSalt FROM Users WHERE Username = @Username",
            new { Username = username });
        if (salt is null)
            return;

        string? replacementSalt = null;
        var replacementHash = UserHelper.GenerateHash(replacement, ref replacementSalt);
        new SqlUpdate("Users")
            .Set("PasswordHash", replacementHash)
            .Set("PasswordSalt", replacementSalt)
            .Where(new Criteria("Username") == username &
                new Criteria("PasswordHash") == UserHelper.CalculateHash(defaultPassword, salt))
            .Execute(connection, ExpectedRows.ZeroOrOne);
    }

    private static int CreateUser(IDbConnection connection, string username, string password, string displayName, string role)
    {
        string? salt = null;
        var hash = UserHelper.GenerateHash(password, ref salt);
        var email = username + "@example.test";
        var userId = (int)new SqlInsert("Users")
            .Set("Username", username)
            .Set("NormalizedUsername", BaseUserRetrieveService.NormalizeUsername(username))
            .Set("DisplayName", displayName)
            .Set("Email", email)
            .Set("NormalizedEmail", BaseUserRetrieveService.NormalizeEmail(email))
            .Set("PasswordHash", hash)
            .Set("PasswordSalt", salt)
            .Set("Source", "site")
            .Set("InsertDate", DateTime.UtcNow)
            .Set("InsertUserId", 1)
            .ExecuteAndGetID(connection)!.Value;
        var roleId = connection.QuerySingle<int>("SELECT RoleId FROM Roles WHERE RoleName = @Role", new { Role = role });
        new SqlInsert("UserRoles").Set("UserId", userId).Set("RoleId", roleId).Execute(connection);
        return userId;
    }

    private static int CreateEmployee(IDbConnection connection, string username, string password, string fullName,
        string code, string designation, string department, DateTime joinedOn, EmployeeStage stage)
    {
        return (int)connection.InsertAndGetID(new EmployeeRow
        {
            UserId = CreateUser(connection, username, password, fullName, "Employee"),
            EmployeeCode = code,
            FullName = fullName,
            Designation = designation,
            Department = department,
            JoinDate = joinedOn,
            Stage = stage
        })!.Value;
    }

    private static void AddSalary(IDbConnection connection, int employeeId, DateTime effectiveDate,
        decimal annualCtc, string reason)
    {
        connection.Insert(new SalaryRevisionRow
        {
            EmployeeId = employeeId,
            EffectiveDate = effectiveDate,
            AnnualCtc = annualCtc,
            Reason = reason
        });
    }
}
