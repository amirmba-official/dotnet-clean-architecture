using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Origin.Presentation.Attributes;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public class MaxFileSizeAttribute : ActionFilterAttribute
{
    private readonly long _maxFileSize;
    public MaxFileSizeAttribute(long maxFileSize)

    {
        _maxFileSize = maxFileSize;
    }

    public override void OnActionExecuting(ActionExecutingContext context)

    {
        if (context.ActionArguments.TryGetValue("file", out var value) && value is IFormFile file)

        {
            if (file.Length > _maxFileSize)
            {

                context.Result = new BadRequestObjectResult($"File size exceeds the limit of {(_maxFileSize / (1024 * 1024))} MB.");
            }
        }

        base.OnActionExecuting(context);
    }
}