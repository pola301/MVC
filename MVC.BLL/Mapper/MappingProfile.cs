using AutoMapper;
using MVC.BLL.ModelVM;
using MVC.DAL.Entities;

namespace MVC.BLL.Mapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Employee, EmployeeVM>()
                .ForMember(dest => dest.DepartmentName,
                           opt => opt.MapFrom(src => src.Department.Name));
            CreateMap<EmployeeRegisterVM, Employee>();
            CreateMap<Employee, EditVM>()
    .ForMember(dest => dest.Image, opt => opt.Ignore()) // skip file input
    .ReverseMap();
        }
    }
}
