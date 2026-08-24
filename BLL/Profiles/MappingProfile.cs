using AutoMapper;
using BLL.DTOs;
using DAL.EF.Tables;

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

            CreateMap<CreateCollectionRequestDTO, CollectionRequest>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.RestaurantId, o => o.Ignore())
                .ForMember(d => d.EmployeeId, o => o.Ignore())
                .ForMember(d => d.Status, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore())
                .ForMember(d => d.AcceptedAt, o => o.Ignore())
                .ForMember(d => d.CollectedAt, o => o.Ignore())
                .ForMember(d => d.CompletedAt, o => o.Ignore())
                .ForMember(d => d.Restaurant, o => o.Ignore())
                .ForMember(d => d.Employee, o => o.Ignore())
                .ForMember(d => d.Distribution, o => o.Ignore());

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