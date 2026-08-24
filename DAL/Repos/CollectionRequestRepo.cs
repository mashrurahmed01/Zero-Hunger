using DAL.EF;
using DAL.EF.Tables;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Repos
{
        public class CollectionRequestRepo
        {
            ZeroHungerDbContext db;
            public CollectionRequestRepo(ZeroHungerDbContext db)
            {
                this.db = db;
            }
            public List<CollectionRequest> GetAll()
            {
                return db.CollectionRequests
                    .Include(c => c.Restaurant)
                    .Include(c => c.Employee)
                    .Include(c => c.Distribution)
                    .ToList();
            }
            public CollectionRequest GetById(int id)
            {
                return db.CollectionRequests.Find(id);
            }
            public CollectionRequest GetByIdWithDetails(int id)
            {
                return db.CollectionRequests
                    .Include(c => c.Restaurant)
                    .Include(c => c.Employee)
                    .Include(c => c.Distribution)
                    .FirstOrDefault(c => c.Id == id);
            }
            public List<CollectionRequest> GetByRestaurantId(int restaurantId)
            {
                return db.CollectionRequests
                    .Include(c => c.Restaurant)
                    .Include(c => c.Employee)
                    .Include(c => c.Distribution)
                    .Where(c => c.RestaurantId == restaurantId)
                    .ToList();
            }
            public List<CollectionRequest> GetByEmployeeId(int employeeId)
            {
                return db.CollectionRequests
                    .Include(c => c.Restaurant)
                    .Include(c => c.Distribution)
                    .Where(c => c.EmployeeId == employeeId)
                    .ToList();
            }
            public List<CollectionRequest> GetByStatus(string status)
            {
                return db.CollectionRequests
                    .Include(c => c.Restaurant)
                    .Where(c => c.Status == status)
                    .ToList();
            }
            public bool Add(CollectionRequest request)
            {
                db.CollectionRequests.Add(request);
                return db.SaveChanges() > 0;
            }
            public bool Update(CollectionRequest request)
            {
                db.Entry(request).State = EntityState.Modified;
                return db.SaveChanges() > 0;
            }
        }
    }

