using Abp.Application.Navigation;
using Abp.Authorization;
using Abp.Localization;
using TOEIC.Authorization;

namespace TOEIC.Web.Startup;

/// <summary>
/// Menu điều hướng chính của hệ thống TOEICLab (Tiếng Việt).
/// </summary>
public class TOEICNavigationProvider : NavigationProvider
{
    public override void SetNavigation(INavigationProviderContext context)
    {
        context.Manager.MainMenu
            .AddItem(
                new MenuItemDefinition(
                    PageNames.Exams,
                    new FixedLocalizableString("Đề thi"),
                    url: "Exams",
                    icon: "fas fa-book-open",
                    permissionDependency: new SimplePermissionDependency(PermissionNames.Pages_Exams_Manage)
                )
            )
            .AddItem(
                new MenuItemDefinition(
                    PageNames.ExamImport,
                    new FixedLocalizableString("Import đề"),
                    url: "Exams/Import",
                    icon: "fas fa-file-word",
                    permissionDependency: new SimplePermissionDependency(PermissionNames.Pages_Exams_Manage)
                )
            )
            .AddItem(
                new MenuItemDefinition(
                    PageNames.Statistics,
                    new FixedLocalizableString("Thống kê"),
                    url: "Statistics",
                    icon: "fas fa-chart-bar",
                    permissionDependency: new SimplePermissionDependency(PermissionNames.Pages_Exams_Manage)
                )
            )
            .AddItem(
                new MenuItemDefinition(
                    PageNames.Users,
                    new FixedLocalizableString("Tài khoản"),
                    url: "Users",
                    icon: "fas fa-users",
                    permissionDependency: new SimplePermissionDependency(PermissionNames.Pages_Users)
                )
            )
            .AddItem(
                new MenuItemDefinition(
                    PageNames.Roles,
                    new FixedLocalizableString("Vai trò"),
                    url: "Roles",
                    icon: "fas fa-user-shield",
                    permissionDependency: new SimplePermissionDependency(PermissionNames.Pages_Roles)
                )
            );
    }
}
