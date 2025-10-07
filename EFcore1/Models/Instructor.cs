using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFcore1.Models
{
    internal class Instructor
    {
        public int Id { get; set; }
        public string Name { get; set; }   
        public string Address { get; set; }
        public double Bonus {  get; set; }
        public double Salary {  get; set; }
        public double HourRate { get; set; }
        public int departmentID { get; set; }
        public ICollection<Course> Courses { get; set; } = new HashSet<Course>();
        public Department department { get; set; } = null!;
    }
}
