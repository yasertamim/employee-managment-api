using AutoMapper;
using EmployeeManagement.Api.DTOs;
using EmployeeManagement.Api.Models;

namespace EmployeeManagement.Api.Mapping
{
    public class EmployeeProfile : Profile
    {
        public EmployeeProfile()
        {

            CreateMap<Employee, EmployeeResponseDto>();
            CreateMap<EmployeeCreateDto, Employee>();
            CreateMap<EmployeeUpdateDto, Employee>();
        }
    }
}
