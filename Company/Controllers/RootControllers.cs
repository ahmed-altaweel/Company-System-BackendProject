using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Net.Http.Headers;
using Company.RequestFeauter;
namespace Company.Controllers
{
    [Route("api")]
    [ApiController]
    public class RootControllers : ControllerBase
    {
        private readonly LinkGenerator _linkGenerator;

        public RootControllers(LinkGenerator linkGenerator)
        {
            _linkGenerator = linkGenerator;
        }


        [HttpGet(Name ="GetRoot")]
        public IActionResult GetRoot([FromHeader(Name ="Accept")] string mediaType)
        {
            if (mediaType.Contains("application/vnd.codemaze.apiroot"))
            {
                var list = new List<Links>
                {
                    new Links
                    {
                        Href=_linkGenerator.GetUriByName(HttpContext,nameof(GetRoot),new {}),
                        Rel="self",
                        Method="GET"
                    },
                    new Links
                    {
                        Href=_linkGenerator.GetUriByName(HttpContext,"GetCompanies",new{}),
                        Rel="companies",
                        Method="GET"
                    },
                    new Links
                    {
                        Href=_linkGenerator.GetUriByName(HttpContext,"CreateCompany",new{}),
                        Rel="create_company",
                        Method="POST"
                    }
                };
                return Ok(list);
            }
            return NoContent();
        }
    }
}
