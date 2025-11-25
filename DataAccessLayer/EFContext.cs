using Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class EFContext: DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Speciality> Specialities { get; set; }
        public EFContext() : base("name=Default") 
        {
            //Database.SetInitializer(new DropCreateDatabaseIfModelChanges<EFContext>());
            Database.SetInitializer<EFContext>(null);

        }
    }
}
