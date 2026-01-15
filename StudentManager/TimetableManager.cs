using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManager
{
    public class TimetableManager
    {
        private Student student;

        public TimetableManager(Student student)
        {
            this.student = student;
        }

        public Schedule GetCurrentClass(DateTime now)
        {
            return student.Schedules.FirstOrDefault(s =>
                s.Day == now.DayOfWeek &&
                s.StartTime <= now.TimeOfDay &&
                s.EndTime > now.TimeOfDay);
        }

        public Schedule GetNextClass(DateTime now)
        {
            return student.Schedules
                .Where(s => s.Day == now.DayOfWeek && s.StartTime > now.TimeOfDay)
                .OrderBy(s => s.StartTime)
                .FirstOrDefault();
        }

        public List<Schedule> GetTodayClasses(DateTime now)
        {
            return student.Schedules
                .Where(s => s.Day == now.DayOfWeek)
                .OrderBy(s => s.StartTime)
                .ToList();
        }

        public List<Schedule> GetTomorrowClasses(DateTime now)
        {
            DayOfWeek tomorrow = now.AddDays(1).DayOfWeek;
            return student.Schedules
                .Where(s => s.Day == tomorrow)
                .OrderBy(s => s.StartTime)
                .ToList();
        }

        public List<Schedule> GetWeekRemainingClasses(DateTime now)
        {
            return student.Schedules
                .Where(s => s.Day >= now.DayOfWeek)
                .OrderBy(s => s.Day)
                .ThenBy(s => s.StartTime)
                .ToList();
        }
    }
}
