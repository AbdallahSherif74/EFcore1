using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFcore1.Models
{
    internal class Course
    {
        public int Id { get; set; } 
        public string Name { get; set; }
        public string Description { get; set; }
        public int duaration {  get; set; }
        public Topic topic { get; set; } = null!;

        public ICollection<Student> students { get; set; } = new HashSet<Student>();
        public ICollection<Instructor> instructors { get;set; } = new HashSet<Instructor>();
    }
}
