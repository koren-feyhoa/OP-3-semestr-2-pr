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
using Ninject;

namespace BusinessLogic
{
    

    public class Logic
    {
        private static string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\kk964\OneDrive\Dokumente\op\OP 3 semestr 2 pr version 3.0\OP 3 semestr 1 pr (2)\OP 3 semestr 1 pr\DataAccessLayer\Database.mdf;Integrated Security=True";
        public event EventHandler FileChanged;
        IRepository<Student> studentRepository;
        IRepository<Speciality> specialityRepository;

        
        public Logic(IRepository<Student> repositoryStudent, IRepository<Speciality> repositorySpeciality)
        {
            studentRepository = repositoryStudent;
            specialityRepository = repositorySpeciality;
            
        }

        public void AddStudent(string name, int idSpeciality, string group)
        {
            var specialities = specialityRepository.ReadAll();
            Student addStudent=new Student()
            {
                Name = name,
                Speciality = specialityRepository.ReadById(idSpeciality),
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
                .Where(s => s != null && s.Speciality != null) 
                .Select(s => new string[]
                {
            s.Id.ToString(),
            s.Name ?? string.Empty,
            s.Speciality.NameSpeciality ?? string.Empty,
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
                .Where(s => s != null && s.Speciality != null)
                .GroupBy(s => s.Speciality.NameSpeciality)
                .ToDictionary(g => g.Key, g => g.Count());
        }

        public List<string[]> SpecialitiesReadAll()
        {
            return specialityRepository.ReadAll().Select(s => new[]
            {
                s.Id.ToString(),
                s.NameSpeciality
            }).ToList();
        }

        public void UpdateStudent(int studentId, string name, int specialityId, string group)
        {
            Student student = new Student()
            {
                Id = studentId,
                Name = name,
                Speciality = specialityRepository.ReadById(specialityId),
                Group = group
            };
            studentRepository.Update(student);
        }
         
    }
}