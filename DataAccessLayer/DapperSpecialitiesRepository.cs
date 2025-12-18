using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using Dapper;
using DataAccessLayer.Migrations;
using System.Configuration;
namespace DataAccessLayer
{
    public class DapperSpecialitiesRepository: IRepository<Speciality>
    {
        private string connectionString;
        public DapperSpecialitiesRepository()
        {
            connectionString = ConfigurationManager.ConnectionStrings["Default"].ConnectionString;
        }
        public void UseScript(string script, object parameters = null)
        {
            if (!string.IsNullOrEmpty(script))
            {
                using (IDbConnection db = new SqlConnection(connectionString))
                {
                    db.Execute(script, parameters); 
                }
            }
        }
        public void Create(Speciality speciality)
        {
            string script = @"INSERT INTO Specialities (IdSpeciality, NameSpeciality) 
                     VALUES (@IdSpeciality,@NameSpeciality)";
            UseScript(script, new
            {
                IdSpeciality=speciality.Id,
                NameSpeciality=speciality.NameSpeciality,
            });
        }
        public IEnumerable<Speciality> ReadAll()
        {
            string script = "SELECT * FROM Specialities";

            using (IDbConnection db = new SqlConnection(connectionString))
            {
                return db.Query<Speciality>(script).ToList();
            }

        }
        public Speciality ReadById(int id)
        {
            string script = "SELECT * FROM Specialities WHERE IdSpeciality=@IdSpeciality";
            using (IDbConnection db = new SqlConnection(connectionString))
            {

                return db.QueryFirstOrDefault<Speciality>(script);
            }

        }
        public void Update(Speciality speciality)
        {
            string script = @"UPDATE Specialities 
                     SET IdSpeciality = @IdSpeciality, 
                         NameSpeciality = @NameSpeciality, 
                     WHERE IdSpeciality = @IdSpeciality";

            using (IDbConnection db = new SqlConnection(connectionString))
            {
                db.Execute(script, new
                {
                    IdSpeciality = speciality.Id,
                    NameSpeciality = speciality.NameSpeciality,
                    
                });
            }
        }
        public void Delete(Speciality speciality)
        {
            string script = "DELETE FROM Specialities WHERE IdSpeciality=@IdSpeciality";
            UseScript(script);
        }
    }
}

