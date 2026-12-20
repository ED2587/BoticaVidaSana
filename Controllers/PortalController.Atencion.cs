using BoticaVidaSana_CSharp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BoticaVidaSana_CSharp.Controllers;

public partial class PortalController
{
    [Authorize(Roles = ChatHub.RolesPersonal)]
    public IActionResult Atencion() => View();
}
