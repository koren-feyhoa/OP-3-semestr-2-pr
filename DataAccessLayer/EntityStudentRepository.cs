using Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Linq;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class EntityStudentRepository: IRepository<Student>
    {
        private EFContext _context;
        public EntityStudentRepository(EFContext context)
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
            if (student != null)
            {
                _context.Students.Remove(student);
                _context.SaveChanges();
            }

        }
        public void Update(Student student)
        {
            var changeStudent = _context.Students.Find(student.Id);
            if (changeStudent != null)
            {
                changeStudent.Name = student.Name;
                changeStudent.SpecialityStudent=student.SpecialityStudent;
                changeStudent.Group=student.Group;
                _context.SaveChanges();
            }
        }
        public IEnumerable<Student> ReadAll()
        {          
            return _context.Students.Include(c => c.SpecialityStudent);
        }
        public Student ReadById(int id)
        {
            return _context.Students.Find(id);
        }
    }
}
