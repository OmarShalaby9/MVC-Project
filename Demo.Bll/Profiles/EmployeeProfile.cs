using AutoMapper;
using Demo.Bll.DataTransferObjects.Employees;
using Demo.DAL.Models;
using Microsoft.Extensions.Options;

namespace Demo.Bll.Profiles;

public class EmployeeProfile : Profile
{
    public EmployeeProfile()
    {
        CreateMap<Employee,EmployeeDetailsResponse>()
            .ForMember(d => d.Department,
            options => options.MapFrom(s => s.Department.Name));
        CreateMap<Employee,EmployeeResponse>();

        CreateMap<EmployeeRequest,Employee>();
        CreateMap<EmployeeUpdateRequest,Employee>();
    }
}
