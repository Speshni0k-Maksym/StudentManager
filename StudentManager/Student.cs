using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManager
{
    public class Student
    {
        public string Name { get; set; }
        public List<Schedule> Schedules { get; set; }

        public Student()
        {
            Schedules = new List<Schedule>();
        }
    }
}
