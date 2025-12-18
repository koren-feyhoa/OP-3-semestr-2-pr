using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Speciality
    {
        [Key]
        public int Id { get; set; }
        public string NameSpeciality { get; set; }

        public ICollection<Student> Students { get; set; }
    }
}
