using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Net.Http.Headers;
namespace Company.Filters
{
    public class ValidateMediaTypeAttribute : IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context)
        {
            var acceptHeaderPresent = context.HttpContext.Request.Headers.ContainsKey("Accept");
            if (!acceptHeaderPresent)
            {
                context.Result = new BadRequestObjectResult("Accept header is missing.");
                return;
            }

            var mediaType = context.HttpContext.Request.Headers["Accept"].FirstOrDefault();

            if (!MediaTypeHeaderValue.TryParse(mediaType, out MediaTypeHeaderValue? paredMediaType))
            {
                context.Result = new BadRequestObjectResult("Media type not present. Please add accept header with the required media type");
                return;
            }
            context.HttpContext.Items.Add("AcceptHeaderMediaType", paredMediaType);

        }

        public void OnActionExecuted(ActionExecutedContext context) { }
    }
}
