using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Model;
using Newtonsoft.Json;
using DataAccessLayer;
using System.Threading;

namespace BusinessLogic
{
    public class Logic
    {
        private FileSystemWatcher _fileWatcher;
        private bool _isUpdating = false;
        const string path = @"C:\Programming\IKIT\OP 3 semestr 1 pr\TextFile1.txt";

        public event EventHandler FileChanged;
        public List<Student> students { get; set; } = new List<Student>();
        IRepository<Student> _repository;

        public Logic()
        {
            _repository= new EntityRepository(new EFContext());
            _ = LoadStudentsFromFile(); 
            WatchFile();
        }

        public void AddStudent(string name, string speciality, string group)
        {
            Student addStudent=new Student()
            {
                Name = name,
                Speciality = speciality,
                Group = group,
                Id=(int)DateTime.Now.Ticks
            };
            _repository.Create(addStudent);
            
        }

        public async Task LoadStudentsFromFile()
        {
            if (!File.Exists(path)) return;

            try
            {
                using (StreamReader reader = new StreamReader(path))
                {
                    List<Student> newStudents = new List<Student>();
                    while (true)
                    {
                        var str = await reader.ReadLineAsync();
                        if (str == null) break;

                        var student = DeserializeStudents(str);
                        if (student != null)
                        {
                            newStudents.Add(student);
                        }
                    }
                    students.Clear();
                    students.AddRange(newStudents);
                }
            }
            catch (Exception)
            {

            }
        }

        public void UpdateFile()
        {
            using (StreamWriter writer = new StreamWriter(path, false))
            {
                foreach (var student in students)
                {
                    writer.WriteLine(SerializeStudents(student));
                }
            }
        }

        public string SerializeStudents(Student student)
        {
            return JsonConvert.SerializeObject(student);
        }

        public Student DeserializeStudents(string str)
        {
            return JsonConvert.DeserializeObject<Student>(str);
        }

        public void DeleteStudent(string name, string speciality, string group)
        {
            int index = students.FindIndex(s =>
                s.Name.Trim().Equals(name.Trim(), StringComparison.OrdinalIgnoreCase) &&
                s.Speciality.Trim().Equals(speciality.Trim(), StringComparison.OrdinalIgnoreCase) &&
                s.Group.Trim().Equals(group.Trim(), StringComparison.OrdinalIgnoreCase));

            if (index >= 0)
            {
                students.RemoveAt(index);
                UpdateFile();
                FileChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        public List<string[]> StudentsView()
        {
            return students.Select(s => new[] { s.Name, s.Speciality, s.Group }).ToList();
        }

        public void WatchFile()
        {
            _fileWatcher = new FileSystemWatcher(@"C:\Programming\IKIT\OP 3 semestr 1 pr", @"TextFile1.txt");
            _fileWatcher.EnableRaisingEvents = true;

            _fileWatcher.Changed += async (s, e) =>
            {
                if (_isUpdating) return;
                _isUpdating = true;

                try
                {
                    await Task.Delay(100); 
                    await LoadStudentsFromFile();
                    FileChanged?.Invoke(this, EventArgs.Empty);
                }
                finally
                {
                    _isUpdating = false;
                }
            };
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