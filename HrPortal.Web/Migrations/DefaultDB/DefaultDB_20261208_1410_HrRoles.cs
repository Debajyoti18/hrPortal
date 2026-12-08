using FluentMigrator;
using HrPortal.Hr;

namespace HrPortal.Migrations.DefaultDB;

[DefaultDB, MigrationKey(20261208_1410)]
public sealed class DefaultDB_20261208_1410_HrRoles : Migration
{
    public override void Up()
    {
        Insert.IntoTable("Roles").Row(new { RoleName = "HR" }).Row(new { RoleName = "Employee" });

        string[] employeePermissions = [
            HrPermissions.Employees.Read, HrPermissions.Salary.Read,
            HrPermissions.Requests.Read, HrPermissions.Requests.Create,
            HrPermissions.Complaints.Read, HrPermissions.Complaints.Create
        ];

        foreach (var permission in employeePermissions)
            Grant("Employee", permission);

        foreach (var permission in employeePermissions.Concat([
            HrPermissions.Employees.Manage, HrPermissions.Salary.Manage,
            HrPermissions.Requests.Manage, HrPermissions.Complaints.Manage]))
            Grant("HR", permission);
    }

    private void Grant(string role, string permission)
    {
        Execute.Sql($"""
            INSERT INTO RolePermissions (RoleId, PermissionKey)
            SELECT RoleId, '{permission}' FROM Roles WHERE RoleName = '{role}'
            """);
    }

    public override void Down()
    {
        Execute.Sql("DELETE FROM UserRoles WHERE RoleId IN (SELECT RoleId FROM Roles WHERE RoleName IN ('HR', 'Employee'))");
        Execute.Sql("DELETE FROM RolePermissions WHERE RoleId IN (SELECT RoleId FROM Roles WHERE RoleName IN ('HR', 'Employee'))");
        Execute.Sql("DELETE FROM Roles WHERE RoleName IN ('HR', 'Employee')");
    }
}
