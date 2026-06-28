using Company.DTO;
using Company.RequestFeauter;
using Microsoft.Net.Http.Headers;
namespace Company.Constracts.Repository
{
    public class EmployeeLinks : IEmployeeLinks
    {
        private readonly LinkGenerator _linkGenerator;
        private readonly IDataShaper<EmployeeDTO> _dataShaper;


        public Dictionary<string, MediaTypeHeaderValue> AcceptHeader { get; set; } =
            new Dictionary<string, MediaTypeHeaderValue>();

        public EmployeeLinks(LinkGenerator linkGenerator, IDataShaper<EmployeeDTO> dataShaper)
        {
            _linkGenerator = linkGenerator;
            _dataShaper = dataShaper;
        }

        public LinkResponse TryGenerateLinks(IEnumerable<EmployeeDTO> employeesDTO, string fields, Guid companyId
            , HttpContext httContext)
        {
            var shapedEmployee = ShapeData(employeesDTO, fields);
            if (ShouldGenerateLinks(httContext))
            {
                return ReturnLinkedEmployee(employeesDTO, fields, companyId, httContext, shapedEmployee);
            }

            return ReturnShapedEmployee(shapedEmployee);
        }
        private List<Entity> ShapeData(IEnumerable<EmployeeDTO> employeesDto, string fields)
        {
            return _dataShaper.ShapeData(employeesDto, fields).Select(e => e.Entity).ToList();
        }

        private bool ShouldGenerateLinks(HttpContext httpContext)
        {
            var mediaType = (MediaTypeHeaderValue)httpContext.Items["AcceptHeaderMediaType"];
            return mediaType.SubTypeWithoutSuffix.EndsWith("hateoas", StringComparison.InvariantCultureIgnoreCase);
        }

        private LinkResponse ReturnShapedEmployee(List<Entity> shapedEmployee)
        {
            return new LinkResponse { ShapedEntity = shapedEmployee };
        }

        private LinkResponse ReturnLinkedEmployee(IEnumerable<EmployeeDTO> employeesDto,
            string fields, Guid companyId, HttpContext httpContext, List<Entity> shapedEmployee)
        {
            var EmployeeDtoList = employeesDto.ToList();
            for (var index = 0; index < EmployeeDtoList.Count; index++)
            {
                var employeeLinks = CreateLinksForEmployees(httpContext, companyId, EmployeeDtoList[index].Id, fields);
                shapedEmployee[index].Add("Links", employeeLinks);
            }
            var employeeCollection = new LinksCollectionsWrapper<Entity>(shapedEmployee);
            var linkedEmployees = CreateLinksForEmployees(httpContext, employeeCollection);
            return new LinkResponse { HasLinks = true, LinkedEntities = linkedEmployees };
        }

        private List<Links> CreateLinksForEmployees(HttpContext httpContext, Guid companyId, Guid id, string fields = "")
        {
            var links = new List<Links>
            {
                new Links(_linkGenerator.GetUriByAction(httpContext,"GetEmployeeById",values:new {companyId,id}),
                "self",
                "GET"),
                new Links(_linkGenerator.GetUriByAction(httpContext,"DeleteEmployeeForCompany",values:new {companyId,id}),
                "delete_employee",
                "DELETE"),
                new Links(_linkGenerator.GetUriByAction(httpContext,"UpdateEmployeeForCompany",values:new {companyId,id}),
                "put_employee",
                "PUT"),
                new Links(_linkGenerator.GetUriByAction(httpContext,"PartialUpdateEmployee",values:new {companyId,id}),
                "partially_update_employee",
                "PATCH")
            };
            return links;
        }

        private LinksCollectionsWrapper<Entity> CreateLinksForEmployees(HttpContext httpContext,
            LinksCollectionsWrapper<Entity> entityCollections)
        {
            entityCollections.Links.Add(new Links(_linkGenerator.GetUriByAction(httpContext, "GetEmployeeById", values: new { }),
                "self",
                "GET"));
            return entityCollections;
        }


    }
}
