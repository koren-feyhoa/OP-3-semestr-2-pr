using DataAccessLayer;
using Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Threading;
using System.Threading.Tasks;

namespace BusinessLogic
{
    

    public class Logic
    {
        private bool _isUpdating = false;
        private string connectionString = @"Data Source = (LocalDB)\MSSQLLocalDB;AttachDbFilename='C:\Programming\IKIT\OP 3 semestr 2 pr version 3.0\OP 3 semestr 1 pr (2)\OP 3 semestr 1 pr\DataAccessLayer\Database.mdf';Integrated Security = True; Connect Timeout = 30";

        public event EventHandler FileChanged;
        public List<Student> students { get; set; } = new List<Student>();
        IRepository<Student> _repository;

        public Logic()
        {
            //_repository= new EntityRepository(new EFContext());
            _repository = new DapperRepository(connectionString);
            LoadStudentsFromFile(); 
            
        }

        public void AddStudent(string name, string speciality, string group)
        {
            Student addStudent=new Student()
            {
                Name = name,
                Speciality = speciality,
                Group = group,
                
            };
            _repository.Create(addStudent);
            LoadStudentsFromFile();
            FileChanged?.Invoke(this, EventArgs.Empty);
        }

        public async Task LoadStudentsFromFile()
        {
            students.Clear();
            students = _repository.ReadAll().ToList()?? new List<Student>();
        }

        public void DeleteStudent(int studentId)
        {
            var student = _repository.ReadById(studentId);
            if (student != null)
            {
                _repository.Delete(student);
                LoadStudentsFromFile();
                FileChanged?.Invoke(this, EventArgs.Empty);
            }

        }

        public List<string[]> StudentsView()
        {
            return students.Select(s => new[] {s.Id.ToString(), s.Name, s.Speciality, s.Group }).ToList();
        }

        

        public Dictionary<string, int> UpdateHistogram()
        {
            if (students == null)
                return new Dictionary<string, int>();

            return students
                .Where(s => s != null && !string.IsNullOrEmpty(s.Speciality))
                .GroupBy(s => s.Speciality.Trim())
                .ToDictionary(g => g.Key, g => g.Count());
        }
    }
}