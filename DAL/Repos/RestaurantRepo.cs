using DAL.EF;
using DAL.EF.Tables;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Repos
{
    public class RestaurantRepo
    {
        ZeroHungerDbContext db;
        public RestaurantRepo(ZeroHungerDbContext db)
        {
            this.db = db;
        }
        public List<Restaurant> GetAll()
        {
            return db.Restaurants.ToList();
        }
        public Restaurant GetById(int id)
        {
            return db.Restaurants.Find(id);
        }
        public Restaurant GetByEmail(string email)
        {
            return db.Restaurants.FirstOrDefault(r => r.Email.ToLower() == email.ToLower());
        }
        public bool Add(Restaurant restaurant)
        {
            db.Restaurants.Add(restaurant);
            return db.SaveChanges() > 0;
        }
    }
}
