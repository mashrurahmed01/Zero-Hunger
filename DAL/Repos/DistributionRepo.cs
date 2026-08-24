using DAL.EF;
using DAL.EF.Tables;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Repos
{
        public class DistributionRepo
        {
            ZeroHungerDbContext db;
            public DistributionRepo(ZeroHungerDbContext db)
            {
                this.db = db;
            }
            public Distribution GetByCollectRequestId(int collectRequestId)
            {
                return db.Distributions.FirstOrDefault(d => d.CollectRequestId == collectRequestId);
            }
            public bool Add(Distribution distribution)
            {
                db.Distributions.Add(distribution);
                return db.SaveChanges() > 0;
            }
        }
    }

