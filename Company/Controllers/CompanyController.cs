using Microsoft.AspNetCore.Mvc;
using Company.Constracts.Repository;
using Company.DTO;
using Company.Services;
using Company.Filters;
using Marvin.Cache.Headers;
using Microsoft.AspNetCore.Authorization;

namespace Company.Controllers
{
    [ApiVersion("1.0",Deprecated=true)]
    [Route("api/Company")]
    [ApiController]
    public class CompanyController : ControllerBase
    {
        private readonly IServiceManager _serviceManager;

        public CompanyController(IServiceManager service)
        {
            _serviceManager = service;
        }

        // ====== Sync ======

        [HttpGet("sync")]
        public IActionResult GetAllCompany()
        {
            var companies = _serviceManager.CompanyService.GetAllCompanies(false);
            return Ok(companies);
        }

        [HttpGet("sync/{id}", Name = "CompanyByIdSync")]
        public IActionResult GetCompany(Guid id)
        {
            var company = _serviceManager.CompanyService.GetCompany(id, false);
            return Ok(company);
        }

        [HttpPost("sync")]
        public IActionResult CreateCompany([FromBody] CompanyForCreationDto companyDto)
        {
            if (companyDto is null)
                return BadRequest("CompanyForCreation Object is null");

            var createCompany = _serviceManager.CompanyService.CreateCompany(companyDto);
            return CreatedAtRoute("CompanyByIdSync", new { id = createCompany.Id }, createCompany);
        }

        [HttpDelete("sync/{id:guid}")]
        public IActionResult DeleteCompany(Guid id)
        {
            _serviceManager.CompanyService.DeleteCompany(id, trackChanges: false);
            return NoContent();
        }

        // ====== Async ======

        [HttpGet("async", Name = "GetCompanies")]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> GetCompanies()
        {
            var companies = await _serviceManager.CompanyService.GetAllCompaniesAsync(trackChanges: false);
            return Ok(companies);
        }

        [HttpGet("async/{id:guid}", Name = "CompanyByIdAsync")]
      //  [ResponseCache(CacheProfileName="120Duration")]
      [HttpCacheExpiration(CacheLocation=CacheLocation.Public,MaxAge=60)]
      [HttpCacheValidation(MustRevalidate =false)]
        public async Task<IActionResult> GetCompanyAsync(Guid id)
        {
            var company = await _serviceManager.CompanyService.GetCompanyAsync(id, trackChange: false);
            return Ok(company);
        }

        [HttpPost("async",Name ="CreateCompany")]
        [ServiceFilter(typeof(ValidationFilterAttribute))]
        public async Task<IActionResult> CreateCompanyAsync([FromBody] CompanyForCreationDto company)
        {
          

            var createdCompany = await _serviceManager.CompanyService.CreateCompanyAsync(company);
            return CreatedAtRoute("CompanyByIdAsync", new { id = createdCompany.Id }, createdCompany);
        }

        [HttpDelete("async/{id:guid}")]
        public async Task<IActionResult> DeleteCompanyAsync(Guid id)
        {
            await _serviceManager.CompanyService.DeleteCompanyAsync(id, trackChanges: false);
            return NoContent();
        }

        [HttpOptions]
        public IActionResult GetCompaniesOptions()
        {
            Response.Headers.Add("Allow", "Get,Options,Post");
            return Ok();
        }
    }
}
