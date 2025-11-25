using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
namespace DataAccessLayer
{
    public class EntitySpecialityRepository: IRepository<Speciality>, IAddSpecialities
    {
        EFContext _context;
       
        public EntitySpecialityRepository(EFContext context) 
        { 
            _context = context;
        }
        public void Create(Speciality speciality)
        {
            _context.Set<Speciality>().Add(speciality);
            _context.SaveChanges();
        }
        public void Delete(Speciality speciality)
        {
            if (speciality != null)
            {
                _context.Set<Speciality>().Remove(speciality);
                _context.SaveChanges();
            }

        }
        public Speciality ReadById(int id)
        {
            return _context.Set<Speciality>().Find(id);
        }
        public IEnumerable<Speciality> ReadAll()
        {
            return _context.Set<Speciality>();
        }
        public void Update(Speciality speciality)
        {

        }

        public void AddSpecialities()
        {
            if (!_context.Specialities.Any())
            {
                var defaultSpecialities = new[]
                {
                new Speciality { NameSpeciality = "Информатика и вычислительная техника"},
                new Speciality { NameSpeciality = "Программирование в компьютерных системах" },
                new Speciality {NameSpeciality = "Прикладная информатика"}
            };

                _context.Specialities.AddRange(defaultSpecialities);
                _context.SaveChanges();
            }
        }
    }
}
