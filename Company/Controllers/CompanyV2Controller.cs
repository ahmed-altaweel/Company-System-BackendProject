using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Company.Services;
namespace Company.Controllers
{
    [ApiVersion("2.0")]
    [Route("api/company")]
    [ApiController]
    public class CompanyV2Controller : ControllerBase
    {
        private readonly IServiceManager _service;

        public CompanyV2Controller(IServiceManager service)
        {
            _service = service;
        }

        [HttpGet("async")]
        public async Task<IActionResult> GetCompaniess()
        {
            var companies = await _service.CompanyService.GetAllCompaniesAsync(trackChanges: false);
            return Ok(companies);
        }
    }
}
