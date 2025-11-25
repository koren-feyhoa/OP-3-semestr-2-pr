using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Speciality
    {
        [Key]
        public int IdSpeciality { get; set; }
        public string NameSpeciality { get; set; }

        public ICollection<Student> Students { get; set; }
    }
}
