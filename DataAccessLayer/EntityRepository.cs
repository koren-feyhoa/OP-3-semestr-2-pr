using Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Linq;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class EntityRepository: IRepository<Student>
    {
        private EFContext _context;
        public EntityRepository(EFContext context)
        {
            _context = context;
        }
        public void Create(Student student)
        {
            _context.Set<Student>().Add(student);
            _context.SaveChanges();
        }
        
        public void Delete(Student student)
        {
            Student studentFirst = _context.Students.Find(student.Id);
            if (studentFirst != null)
            {
                _context.Students.Remove(studentFirst);
                _context.SaveChanges();
            }

        }
        public void Update(Student student)
        {
            
        }
        public IEnumerable<Student> ReadAll()
        {
            return _context.Set<Student>();
        }
        public Student ReadById(int id)
        {
            return _context.Students.Find(id);
        }
    }
}
