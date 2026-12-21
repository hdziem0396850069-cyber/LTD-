using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using TOEIC.Controllers;

namespace TOEIC.Web.Controllers;

[AbpMvcAuthorize]
public class AboutController : TOEICControllerBase
{
    public ActionResult Index()
    {
        return RedirectToAction("Index", "Home");
    }
}
