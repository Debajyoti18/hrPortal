using Dapper;
using HrPortal.Administration;

namespace HrPortal.Hr;

internal static class HrDemoData
{
    private const string DemoPassword = "HrPortalDemo!2026";
    private const string HrUsername = "hr.demo";

    internal static void Seed(ISqlConnections connections)
    {
        using var connection = connections.NewByKey("Default");
        using var uow = new UnitOfWork(connection);
        if (connection.QuerySingle<int>("SELECT COUNT(*) FROM Users WHERE Username = @Username",
            new { Username = HrUsername }) != 0)
            return;

        CreateUser(connection, HrUsername, "HR demo", "HR");
        var maya = CreateEmployee(connection, "maya.patel", "Maya Patel", "EMP-101",
            "Software engineer", "Engineering", new DateTime(2023, 7, 10), EmployeeStage.Confirmed);
        var arjun = CreateEmployee(connection, "arjun.mehta", "Arjun Mehta", "EMP-102",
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

    private static int CreateUser(IDbConnection connection, string username, string displayName, string role)
    {
        string? salt = null;
        var hash = UserHelper.GenerateHash(DemoPassword, ref salt);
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

    private static int CreateEmployee(IDbConnection connection, string username, string fullName,
        string code, string designation, string department, DateTime joinedOn, EmployeeStage stage)
    {
        return (int)connection.InsertAndGetID(new EmployeeRow
        {
            UserId = CreateUser(connection, username, fullName, "Employee"),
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
