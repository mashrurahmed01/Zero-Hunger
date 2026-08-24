using AutoMapper;
using BLL.DTOs;
using DAL.EF.Tables;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BLL.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CollectionRequest, CollectionRequestDTO>()
                .ForMember(d => d.RestaurantName, o => o.MapFrom(s => s.Restaurant != null ? s.Restaurant.Name : null))
                .ForMember(d => d.EmployeeName, o => o.MapFrom(s => s.Employee != null ? s.Employee.Name : null))
                .ForMember(d => d.DistributionLocation, o => o.MapFrom(s => s.Distribution != null ? s.Distribution.Location : null));

            CreateMap<Restaurant, RestaurantDTO>();
            CreateMap<Employee, EmployeeDTO>();
            CreateMap<RegisterRestaurantDTO, Restaurant>()
                .ForMember(d => d.PasswordHash, o => o.Ignore());
            CreateMap<RegisterEmployeeDTO, Employee>()
                .ForMember(d => d.PasswordHash, o => o.Ignore())
                .ForMember(d => d.IsAvailable, o => o.Ignore());
        }
    }
}