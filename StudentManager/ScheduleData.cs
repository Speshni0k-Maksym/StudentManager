using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManager
{
    public static class ScheduleData
    {
        public static List<Schedule> GetDefaultSchedule()
        {
            return new List<Schedule>
        {
            new Schedule { Id = 1, Subject = "Mathematics", Day = DayOfWeek.Monday,
                StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(10, 30, 0), Room = "A101" },
            new Schedule { Id = 2, Subject = "Physics", Day = DayOfWeek.Monday,
                StartTime = new TimeSpan(11, 0, 0), EndTime = new TimeSpan(12, 30, 0), Room = "B202" },
            new Schedule { Id = 3, Subject = "Programming", Day = DayOfWeek.Monday,
                StartTime = new TimeSpan(14, 0, 0), EndTime = new TimeSpan(15, 30, 0), Room = "Lab 3" },
            new Schedule { Id = 4, Subject = "English", Day = DayOfWeek.Tuesday,
                StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(10, 30, 0), Room = "C305" },
            new Schedule { Id = 5, Subject = "Algorithms", Day = DayOfWeek.Tuesday,
                StartTime = new TimeSpan(11, 0, 0), EndTime = new TimeSpan(12, 30, 0), Room = "Lab 5" },
            new Schedule { Id = 6, Subject = "Database", Day = DayOfWeek.Wednesday,
                StartTime = new TimeSpan(10, 0, 0), EndTime = new TimeSpan(11, 30, 0), Room = "D410" },
            new Schedule { Id = 7, Subject = "Web Development", Day = DayOfWeek.Wednesday,
                StartTime = new TimeSpan(13, 0, 0), EndTime = new TimeSpan(14, 30, 0), Room = "Lab 7" },
            new Schedule { Id = 8, Subject = "Networks", Day = DayOfWeek.Thursday,
                StartTime = new TimeSpan(9, 30, 0), EndTime = new TimeSpan(11, 0, 0), Room = "E512" },
            new Schedule { Id = 9, Subject = "Software Engineering", Day = DayOfWeek.Thursday,
                StartTime = new TimeSpan(12, 0, 0), EndTime = new TimeSpan(13, 30, 0), Room = "F615" },
            new Schedule { Id = 10, Subject = "Project", Day = DayOfWeek.Friday,
                StartTime = new TimeSpan(14, 0, 0), EndTime = new TimeSpan(16, 0, 0), Room = "Lab 10" }
        };
        }
    }
}
