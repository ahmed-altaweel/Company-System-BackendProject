using System.Text.Json;
using Company.DTO;
using Company.Filters;
using Company.RequestFeauter;
using Company.Services;
using Marvin.Cache.Headers;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
namespace Company.Controllers
{
    [Route("api/Company/{CompanyId}/employees")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IServiceManager _service;
        public EmployeeController(IServiceManager service) => _service = service;


        [HttpGet]
        [ServiceFilter(typeof(ValidateMediaTypeAttribute))]
        public async Task<IActionResult> GetEmployee(Guid CompanyId, [FromQuery] EmployeeParameters employeeParameters)
        {
            var links = new LinkParameters(employeeParameters, HttpContext);

            var employees = await _service.EmployeeService.GetEmployeesAsyncPaged(CompanyId, links, false);
            Response.Headers.Add("X-Pagination", JsonSerializer.Serialize(employees.metaData));
            /*
            var emp = new Entity();
            var sb = new StringBuilder();
            using(var writer=XmlWriter.Create(sb,new XmlWriterSettings { Indent=true}))
            {
                emp.Write(employees.employees, writer);
                writer.Flush();
            }

            return Content(sb.ToString(),"text/xml");
            */

            return employees.linkResponse.HasLinks ? Ok(employees.linkResponse.LinkedEntities) : Ok(employees.linkResponse.ShapedEntity);
        }

        [HttpGet("{id}", Name = "GetEmployeeForCompany")]
        [HttpCacheExpiration(CacheLocation = CacheLocation.Public, MaxAge = 60)]
        [HttpCacheValidation(MustRevalidate = false)]
        public IActionResult GetEmployeeById(Guid CompanyId, Guid id)
        {
            var employee = _service.EmployeeService.GetEmployee(CompanyId, id, false);
            return Ok(employee);
        }
        [HttpPost]
        public IActionResult CeateEmployee(Guid CompanyId, [FromBody] EmployeeForCreationDto employee)
        {
            if (!ModelState.IsValid)
                return UnprocessableEntity(ModelState);

            var createdEmployee = _service.EmployeeService.CreateEmployee(CompanyId, employee);
            return CreatedAtRoute("GetEmployeeForCompany", new { CompanyId, id = createdEmployee.Id }, createdEmployee);
        }
        [HttpDelete("{id:guid}")]
        public IActionResult DeleteEmployeeForCompany(Guid companyId, Guid id)
        {
            _service.EmployeeService.DeleteEmployee(companyId, id, false);
            return NoContent();
        }


        [HttpPatch]

        public IActionResult PartialUpdateEmployee(Guid CompanyId, Guid id, [FromBody] JsonPatchDocument<EmployeeForUpdateDto> patchDoc)
        {
            if (patchDoc is null)
            {
                return BadRequest("Patch object is null");

            }


            var result = _service.EmployeeService.GetEmployeeForPatch(CompanyId, id, false, true);
            patchDoc.ApplyTo(result.employeeToPatch, ModelState);
            TryValidateModel(result.employeeToPatch);
            if (!ModelState.IsValid)
                return UnprocessableEntity(ModelState);
            _service.EmployeeService.SaveChangesForPatch(result.employeeToPatch, result.employeeEntity);
            var emp = _service.EmployeeService.GetEmployee(CompanyId, id, false);
            return Ok(emp);
        }
    }
}
