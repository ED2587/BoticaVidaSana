using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Filters;
namespace BoticaVidaSana_CSharp.Services;

[Authorize]
public class PanelHub : Hub { }

public class NotificarCambios : IAsyncActionFilter
{
    readonly IHubContext<PanelHub> hub;
    readonly ILogger<NotificarCambios> log;
    public NotificarCambios(IHubContext<PanelHub> hub,ILogger<NotificarCambios> log){this.hub=hub;this.log=log;}
    public async Task OnActionExecutionAsync(ActionExecutingContext ctx,ActionExecutionDelegate next)
    {
        var result=await next();
        if(HttpMethods.IsPost(ctx.HttpContext.Request.Method)&&result.Exception==null)
        {
            try{await hub.Clients.All.SendAsync("Actualizar");}
            catch(Exception e){log.LogWarning(e,"No se pudo avisar al panel.");}
        }
    }
}
