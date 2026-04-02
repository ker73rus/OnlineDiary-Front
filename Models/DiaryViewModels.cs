namespace OnlineDiary.Front.Models;

public class DashboardViewModel
{
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}

public class GradeViewModel
{
    public int Id { get; set; }
    public int Value { get; set; }
    public DateTime Date { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Student { get; set; } = string.Empty;
    public string Teacher { get; set; } = string.Empty;
    public string? Comment { get; set; }
}

public class HomeworkViewModel
{
    public int Id { get; set; }
    public DateTime LessonDate { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string SchoolClass { get; set; } = string.Empty;
    public string Teacher { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public class ScheduleViewModel
{
    public int Id { get; set; }
    public string DayOfWeek { get; set; } = string.Empty;
    public int LessonNumber { get; set; }
    public string Classroom { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Teacher { get; set; } = string.Empty;
    public string SchoolClass { get; set; } = string.Empty;
}

public class UserViewModel
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public int? SchoolClassId { get; set; }
}

public class SubjectViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
