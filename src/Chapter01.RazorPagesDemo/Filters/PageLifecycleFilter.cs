using Microsoft.AspNetCore.Mvc.Filters;

namespace RazorPagesDemo.Filters;

// ============================================================================
// Session 27: Demonstrate the lifecycle of a Page Filter synchronously (Sync)
// This filter is applied as an attribute on the FiltersDemo page.
// Method execution order:
//   1) OnPageHandlerSelected   → after handler selection, before model binding
//   2) OnPageHandlerExecuting  → after model binding, before handler execution
//   3) OnPageHandlerExecuted   → after handler execution, before result execution
// ============================================================================
public class PageLifecycleFilter : Attribute, IPageFilter
{
    public void OnPageHandlerSelected(PageHandlerSelectedContext context)
    {
        context.HttpContext.Response.Headers["X-Filter-Lifecycle"] = "Selected";
    }

    public void OnPageHandlerExecuting(PageHandlerExecutingContext context)
    {
        // If we want to stop handler execution (short-circuit), we can
        // set context.Result here.
        context.HttpContext.Response.Headers["X-Filter-Lifecycle"] =
            $"{context.HttpContext.Response.Headers["X-Filter-Lifecycle"]},Executing";
    }

    public void OnPageHandlerExecuted(PageHandlerExecutedContext context)
    {
        context.HttpContext.Response.Headers["X-Filter-Lifecycle"] =
            $"{context.HttpContext.Response.Headers["X-Filter-Lifecycle"]},Executed";
    }
}
