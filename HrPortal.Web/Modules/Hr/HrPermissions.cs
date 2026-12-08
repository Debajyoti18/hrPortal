namespace HrPortal.Hr;

[NestedPermissionKeys, DisplayText("HR portal")]
public static class HrPermissions
{
    public static class Employees
    {
        public const string Read = "Hr:Employees:Read";
        public const string Manage = "Hr:Employees:Manage";
    }

    public static class Salary
    {
        public const string Read = "Hr:Salary:Read";
        public const string Manage = "Hr:Salary:Manage";
    }

    public static class Requests
    {
        public const string Read = "Hr:Requests:Read";
        public const string Create = "Hr:Requests:Create";
        public const string Manage = "Hr:Requests:Manage";
    }

    public static class Complaints
    {
        public const string Read = "Hr:Complaints:Read";
        public const string Create = "Hr:Complaints:Create";
        public const string Manage = "Hr:Complaints:Manage";
    }
}
