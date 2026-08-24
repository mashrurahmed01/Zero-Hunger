using AutoMapper;
using BLL.DTOs;
using DAL.Repos;

namespace BLL.Services
{
    public class RestaurantService
    {
        RestaurantRepo restaurantRepo;
        IMapper mapper;

        public RestaurantService(RestaurantRepo restaurantRepo, IMapper mapper)
        {
            this.restaurantRepo = restaurantRepo;
            this.mapper = mapper;
        }

        public List<RestaurantDTO> GetAll()
        {
            return mapper.Map<List<RestaurantDTO>>(restaurantRepo.GetAll());
        }

        public RestaurantDTO GetById(int id)
        {
            var restaurant = restaurantRepo.GetById(id);
            if (restaurant == null) return null;
            return mapper.Map<RestaurantDTO>(restaurant);
        }
    }
}