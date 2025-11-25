using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using Dapper;
namespace DataAccessLayer
{
    public class DapperRepository: IRepository <Student>
    {
        private string connectionString;
        public DapperRepository(string connectionString)
        {
            this.connectionString = connectionString;
        }
        public void UseScript(string script)
        {
            if (!string.IsNullOrEmpty(script))
            {
                using(IDbConnection db = new SqlConnection(connectionString))
                {
                    db.Execute(script);
                }
            }
        }
       
        public void Create(Student student)
        {
            //string script = @"INSERT INTO Students (Name, Speciality, [Group]) 
            //         VALUES ('"+student.Name+"', '"+student.Speciality.+"', '"+student.Group+"')";
            //UseScript(script);
        }
        public IEnumerable<Student> ReadAll()
        {
            string script = "SELECT * FROM Students";

            using (IDbConnection db = new SqlConnection(connectionString))
            {
                return db.Query<Student>(script).ToList();
            }
            
        }
        public Student ReadById(int id)
        {
            string script = "SELECT * FROM Students WHERE ID="+id;
            using (IDbConnection db = new SqlConnection(connectionString))
            { 

                return db.QueryFirstOrDefault<Student>(script);
            }
                       
        }
        public void Update(Student obj)
        {

        }
        public void Delete(Student student)
        {
            string script = "DELETE FROM Students WHERE Id=" + student.Id;
            UseScript(script);
        }
    }
}
