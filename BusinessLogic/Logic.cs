using DataAccessLayer;
using Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Metadata.Edm;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Threading;
using System.Threading.Tasks;

namespace BusinessLogic
{
    

    public class Logic
    {

        public event EventHandler FileChanged;
        IRepository<Student> studentRepository;
        IRepository<Speciality> specialityRepository;
        public EFContext _context;
        public Logic()
        {
            _context = new EFContext();
            studentRepository= new EntityStudentRepository(_context);
            specialityRepository = new EntitySpecialityRepository(_context);
            
        }

        public void AddStudent(string name, int idSpeciality, string group)
        {
            var speciality = _context.Specialities.Find(idSpeciality);
            Student addStudent=new Student()
            {
                Name = name,
                SpecialityStudent = speciality,
                Group = group,
            };
            studentRepository.Create(addStudent);
            FileChanged?.Invoke(this, EventArgs.Empty);
        }

        public void DeleteStudent(int studentId)
        {
            var student = studentRepository.ReadById(studentId);
            if (student != null)
            {
                studentRepository.Delete(student);
                FileChanged?.Invoke(this, EventArgs.Empty);
            }

        }

        public List<string[]> StudentsView()
        {
            var students = studentRepository.ReadAll();

            if (students == null || !students.Any())
                return new List<string[]>();

            return students
                .Where(s => s != null && s.SpecialityStudent != null) // Фильтруем null
                .Select(s => new string[]
                {
            s.Id.ToString(),
            s.Name ?? string.Empty,
            s.SpecialityStudent.NameSpeciality ?? string.Empty,
            s.Group ?? string.Empty
                })
                .ToList();
          
        }

        

        public Dictionary<string, int> UpdateHistogram()
        {
            var students = studentRepository.ReadAll();
            if (students == null || !students.Any())
                return new Dictionary<string, int>();

            return students
                .Where(s => s != null && s.SpecialityStudent != null)
                .GroupBy(s => s.SpecialityStudent.NameSpeciality)
                .ToDictionary(g => g.Key, g => g.Count());
        }

        public List<string[]> SpecialitiesReadAll()
        {
            return specialityRepository.ReadAll().Select(s => new[]
            {
                s.IdSpeciality.ToString(),
                s.NameSpeciality
            }).ToList();
        }

        public void UpdateStudent(int studentId, string name, int specialityId, string group)
        {
            Student student = new Student()
            {
                Id = studentId,
                Name = name,
                SpecialityStudent=_context.Specialities.Find(specialityId),
                Group = group
            };
            studentRepository.Update(student);
        }
         
    }
}