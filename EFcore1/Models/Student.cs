using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFcore1.Models
{
    internal class Student
    {
        public int Id { get; set; }
        [Column("StudentFirstName", TypeName ="varchar(50)")]

        public string FName { get; set; }
        public string LName { get; set; }
        public string Address { get; set; }
        public int Age { get; set; }
        public ICollection<Course> Courses { get; set; }= new HashSet<Course>();
        public Department department { get; set; } = null!;
    }
}
