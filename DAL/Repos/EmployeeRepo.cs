using DAL.EF;
using DAL.EF.Tables;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Repos
{
    public class EmployeeRepo
    {
        ZeroHungerDbContext db;
        public EmployeeRepo(ZeroHungerDbContext db)
        {
            this.db = db;
        }
        public List<Employee> GetAll()
        {
            return db.Employees.ToList();
        }
        public Employee GetById(int id)
        {
            return db.Employees.Find(id);
        }
        public Employee GetByEmail(string email)
        {
            return db.Employees.FirstOrDefault(e => e.Email.ToLower() == email.ToLower());
        }
        // For admin: who can be assigned to a collect request
        public List<Employee> GetAvailable()
        {
            return db.Employees.Where(e => e.IsAvailable == true).ToList();
        }
        public bool Add(Employee employee)
        {
            db.Employees.Add(employee);
            return db.SaveChanges() > 0;
        }
        // Used when assigning (IsAvailable = false) or completing (IsAvailable = true)
        public bool Update(Employee employee)
        {
            db.Entry(employee).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            return db.SaveChanges() > 0;
        }
    }
}
