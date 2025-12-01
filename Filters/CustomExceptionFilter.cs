using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using MinimalApiWithFilters.Exceptions;

namespace MinimalApiWithFilters.Filters
{
    public class CustomExceptionFilter : IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            if (context.Exception is MyCustomException customEx)
            {
                var payload = new
                {
                    error = customEx.Message,
                };

                context.Result = new JsonResult(payload)
                {
                    StatusCode = StatusCodes.Status400BadRequest
                };

                context.ExceptionHandled = true;
            }
           
        }
    }
}
