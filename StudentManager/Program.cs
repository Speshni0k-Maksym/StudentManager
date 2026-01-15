using StudentManager;

class Program
{
    static void Main()
    {
        Student student = new Student
        {
            Name = "John Doe",
            Schedules = ScheduleData.GetDefaultSchedule()
        };

        TimetableManager manager = new TimetableManager(student);

        while (true)
        {
            Console.Clear();
            Console.WriteLine($"Student: {student.Name}");
            Console.WriteLine($"Current time: {DateTime.Now:dd.MM.yyyy HH:mm}");
            Console.WriteLine("====================================");

            Console.WriteLine("\n1. Current class");
            Console.WriteLine("2. Next class");
            Console.WriteLine("3. Today classes");
            Console.WriteLine("4. Tomorrow classes");
            Console.WriteLine("5. Week remaining classes");
            Console.WriteLine("6. View full schedule");
            Console.WriteLine("7. Exit");

            Console.Write("\nSelect option: ");
            string choice = Console.ReadLine();

            DateTime now = DateTime.Now;

            switch (choice)
            {
                case "1":
                    DisplayClass(manager.GetCurrentClass(now), "CURRENT CLASS");
                    break;
                case "2":
                    DisplayClass(manager.GetNextClass(now), "NEXT CLASS");
                    break;
                case "3":
                    DisplayClasses(manager.GetTodayClasses(now), "TODAY'S CLASSES");
                    break;
                case "4":
                    DisplayClasses(manager.GetTomorrowClasses(now), "TOMORROW'S CLASSES");
                    break;
                case "5":
                    DisplayClasses(manager.GetWeekRemainingClasses(now), "WEEK REMAINING CLASSES");
                    break;
                case "6":
                    DisplayClasses(student.Schedules.OrderBy(s => s.Day).ThenBy(s => s.StartTime).ToList(), "FULL SCHEDULE");
                    break;
                case "7":
                    return;
                default:
                    Console.WriteLine("Invalid option");
                    break;
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }

    static void DisplayClass(Schedule schedule, string title)
    {
        Console.WriteLine($"\n--- {title} ---");
        if (schedule == null)
            Console.WriteLine("No class at this time");
        else
            Console.WriteLine($"{schedule.Subject}\nTime: {schedule.StartTime:hh\\:mm} - {schedule.EndTime:hh\\:mm}\nRoom: {schedule.Room}\nDay: {schedule.Day}");
    }

    static void DisplayClasses(List<Schedule> schedules, string title)
    {
        Console.WriteLine($"\n--- {title} ---");
        if (schedules.Count == 0)
        {
            Console.WriteLine("No classes found");
            return;
        }

        var groupedByDay = schedules.GroupBy(s => s.Day);

        foreach (var dayGroup in groupedByDay)
        {
            Console.WriteLine($"\n{dayGroup.Key}:");
            Console.WriteLine("------------------");
            foreach (var s in dayGroup.OrderBy(s => s.StartTime))
            {
                Console.WriteLine($"{s.StartTime:hh\\:mm} - {s.EndTime:hh\\:mm} | {s.Subject} | Room: {s.Room}");
            }
        }

        Console.WriteLine($"\nTotal: {schedules.Count} classes");
    }
}