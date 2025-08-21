using Microsoft.AspNetCore.Mvc.Filters;
using System.Diagnostics;

public class LogActionFilter : IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context)
    {
        Console.Log($"[Log] Executing: {context.ActionDescriptor.DisplayName}");

    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
        Console.Log($"[Log] Executed: {context.ActionDescriptor.DisplayName}");
    }
}