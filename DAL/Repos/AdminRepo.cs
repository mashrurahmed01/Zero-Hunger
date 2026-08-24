using DAL.EF;
using DAL.EF.Tables;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Repos
{
    public class AdminRepo
    {
        ZeroHungerDbContext db;
        public AdminRepo(ZeroHungerDbContext db)
        {
            this.db = db;
        }
        public Admin GetById(int id)
        {
            return db.Admins.Find(id);
        }
        public Admin GetByEmail(string email)
        {
            return db.Admins.FirstOrDefault(a => a.Email.ToLower() == email.ToLower());
        }
    }
}
