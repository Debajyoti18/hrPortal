using Serenity.Navigation;
using MyPages = HrPortal.Hr.Pages;

[assembly: NavigationLink(2010, "Employees", typeof(MyPages.EmployeePage), icon: "fa-users")]
[assembly: NavigationLink(2020, "Salary history", typeof(MyPages.SalaryRevisionPage), icon: "fa-line-chart")]
[assembly: NavigationLink(2030, "Lifecycle requests", typeof(MyPages.LifecycleRequestPage), icon: "fa-list-alt")]
[assembly: NavigationLink(2040, "Complaints", typeof(MyPages.ComplaintPage), icon: "fa-comment-o")]
