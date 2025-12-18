using Dapper;
using Model;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace DataAccessLayer
{
    public class DapperStudentRepository: IRepository <Student>
    {
        private string connectionString;
        public DapperStudentRepository()
        {
            connectionString =ConfigurationManager.ConnectionStrings["Default"].ConnectionString;
        }
        public void UseScript(string script, object parameters = null)
        {
            if (!string.IsNullOrEmpty(script))
            {
                using (IDbConnection db = new SqlConnection(connectionString))
                {
                    db.Execute(script, parameters); // Добавьте параметры
                }
            }
        }
        public void Create(Student student)
        {
            string script = @"INSERT INTO Students (Name, SpecialityStudent, [Group]) 
                     VALUES (@Name,@SpecialityStudent, @Group)";
            UseScript(script, new
            {
                Name = student.Name,
                SpecialityStudent = student.Speciality,
                Group = student.Group
            });
        }
        public IEnumerable<Student> ReadAll()
        {
            string sql = @"
            SELECT s.Id, s.Name, s.[Group], s.SpecialityStudent_IdSpeciality as SpecialityId,
                   sp.IdSpeciality, sp.NameSpeciality 
            FROM Students s 
            LEFT JOIN Specialities sp ON s.SpecialityStudent_IdSpeciality = sp.IdSpeciality";

            using (var db = new SqlConnection(connectionString))
            {
                return db.Query<Student, Speciality, Student>(
                    sql,
                    (student, speciality) =>
                    {
                        student.Speciality = speciality;
                        return student;
                    },
                    splitOn: "IdSpeciality"
                ).ToList();
            }
        }

        
        public Student ReadById(int id)
        {
            string script = "SELECT * FROM Students WHERE Id=@Id";
            using (IDbConnection db = new SqlConnection(connectionString))
            {

                return db.QueryFirstOrDefault<Student>(script, new {Id=id});
            }
                       
        }
        public void Update(Student student)
        {
            string script = @"UPDATE Students 
                     SET Name = @Name, 
                         Speciality = @SpecialityStudent, 
                         [Group] = @Group 
                     WHERE Id = @Id";

            using (IDbConnection db = new SqlConnection(connectionString))
            {
                db.Execute(script, new
                {
                    Name = student.Name,
                    Speciality = student.Speciality,
                    Group = student.Group,
                    Id = student.Id
                });
            }
        }
        public void Delete(Student student)
        {
            string script = "DELETE FROM Students WHERE Id=@Id";
            UseScript(script, new {Id=student.Id});
        }
    }
}
