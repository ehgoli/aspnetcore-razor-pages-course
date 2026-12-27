using Microsoft.AspNetCore.Mvc.Filters;

namespace RazorPagesDemo.Filters;

// ============================================================================
// Sessions 27 to 29: A global Page Filter (Global) of type Async
// This filter is registered in Program.cs with AddMvcOptions for "all pages".
// Its job is to add a header to the response so it can be seen in Developer Tools.
// ============================================================================
public class GlobalHeaderFilter : IAsyncPageFilter
{
    // This method runs after handler selection and before model binding.
    public Task OnPageHandlerSelectionAsync(PageHandlerSelectedContext context)
    {
        return Task.CompletedTask;
    }

    // This method surrounds handler execution:
    // Code before next() runs before the handler, and code after next() runs after the handler.
    public async Task OnPageHandlerExecutionAsync(PageHandlerExecutingContext context, PageHandlerExecutionDelegate next)
    {
        context.HttpContext.Response.Headers["X-Course-Filter"] = "GlobalHeaderFilter";

        // Call the next middleware in the pipeline (eventually the page handler itself runs)
        await next();
    }
}
