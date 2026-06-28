using Company.RequestFeauter;
namespace Company.DTO
{
    public class LinkParameters
    {
        public EmployeeParameters EmployeeParameters { get; set; }
        public HttpContext Context { get; set; }

        public LinkParameters(EmployeeParameters emp,HttpContext context)
        {
            EmployeeParameters = emp;
            Context = context;
        }
    }
}
