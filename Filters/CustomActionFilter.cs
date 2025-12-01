using Microsoft.AspNetCore.Mvc.Filters;

namespace MinimalApiWithFilters.Filters
{
    public class CustomActionFilter : ActionFilterAttribute
    {
      
        public override void OnActionExecuted(ActionExecutedContext context)
        {
            // Only add header when there is no exception
            if (context.Exception == null && context.HttpContext.Response != null)
            {
                // If header exists, skip or overwrite 
                context.HttpContext.Response.Headers["X-Custom-Header"] = "HeaderValue123";
            }

            base.OnActionExecuted(context);
        }
    }
}
