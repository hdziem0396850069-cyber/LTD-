using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Abp.Authorization;
using Microsoft.AspNetCore.Mvc;
using TOEIC.Authorization;
using TOEIC.Controllers;

namespace TOEIC.Web.Controllers;

[AbpMvcAuthorize]
public class HomeController : TOEICControllerBase
{
    public async Task<ActionResult> Index()
    {
        if (await PermissionChecker.IsGrantedAsync(PermissionNames.Pages_Exams_Manage))
        {
            return RedirectToAction("Index", "Exams");
        }

        return RedirectToAction("Index", "Test");
    }
}
