using AutoMapper;
using Company.DTO;
using Company.Models;
namespace Company.Mapping
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            CreateMap<Models.Company, CompanyDTO>().ForMember(c => c.FullAddress, opt => opt.MapFrom(x => string.Join(" ", x.Address, x.Country)));
            CreateMap<Employee, EmployeeDTO>();
            CreateMap<CompanyForCreationDto, Models.Company>();
            CreateMap<EmployeeForCreationDto, Employee>();
            CreateMap<EmployeeForUpdateDto, Employee>().ReverseMap();
            CreateMap<UserForRegistrationDto, User>();
        }
        
    }
}
