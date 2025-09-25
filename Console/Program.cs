using Console.Entities;

List<Student> students = new List<Student>
{
    new Student { StudentId = 1, Name = "Alice", DateOfBirth = new DateTime(2000, 5, 15) },
    new Student { StudentId = 2, Name = "Bob", DateOfBirth = new DateTime(1999, 8, 25) },
    new Student { StudentId = 3, Name = "Charlie", DateOfBirth = new DateTime(2001, 3, 10) }
};


List<Course> courses = new List<Course>
{
    new Course { CourseId = 101, Title = "Mathematics", Credits = 4 },
    new Course { CourseId = 102, Title = "Computer Science", Credits = 3 },
    new Course { CourseId = 103, Title = "Physics", Credits = 4 }
};


List<Enrollment> enrollments = new List<Enrollment>
{
    new Enrollment { EnrollmentId = 1, StudentId = 1, CourseId = 101, EnrollmentDate = new DateTime(2023, 1, 15) },
    new Enrollment { EnrollmentId = 2, StudentId = 1, CourseId = 102, EnrollmentDate = new DateTime(2023, 1, 20) },
    new Enrollment { EnrollmentId = 3, StudentId = 2, CourseId = 101, EnrollmentDate = new DateTime(2023, 1, 18) },
    new Enrollment { EnrollmentId = 4, StudentId = 3, CourseId = 103, EnrollmentDate = new DateTime(2023, 1, 22) },
    new Enrollment { EnrollmentId = 5, StudentId = 3, CourseId = 101, EnrollmentDate = new DateTime(2023, 1, 25) },
    new Enrollment { EnrollmentId = 6, StudentId = 3, CourseId = 102, EnrollmentDate = new DateTime(2023, 1, 30) }
};

#region Task1

//Find all students who are enrolled in the "Mathematics" course.
var mathStudents = enrollments
    .Join(courses,
        e => e.CourseId,
        c => c.CourseId,
        (e, c) => new { Enrollment = e, Course = c })
    .Where(ec => ec.Course.Title == "Mathematics")
    .Join(students,
        ec => ec.Enrollment.StudentId,
        s => s.StudentId,
        (ec, s) => s)
    .ToList();

foreach (var student in mathStudents)
{
    System.Console.WriteLine($"Student's name: {student.Name}, Date of birth: {student.DateOfBirth.ToShortDateString()}");
}


#endregion
#region Task2

//Find all courses that "Charlie" is enrolled in.
var charlieCourses = students
    .Where(s => s.Name == "Charlie")
    .Join(enrollments,
        s => s.StudentId,
        e => e.StudentId,
        (s, e) => e)
    .Join(courses,
        e => e.CourseId,
        c => c.CourseId,
        (e, c) => c)
    .ToList();

foreach (var course in charlieCourses)
{
    System.Console.WriteLine($"Course: {course.Title}, Credits: {course.Credits}");
}


#endregion
#region Task3

//Using SelectMany with Hierarchical Data: Flatten a list of enrollments and select students who are enrolled in multiple courses.
var studentsWithMultipleCourses = enrollments
    .GroupBy(e => e.StudentId)
    .Where(g => g.Count() > 1)
    .Join(students,
        g => g.Key,
        s => s.StudentId,
        (g, s) => s)
    .ToList();

foreach (var student in studentsWithMultipleCourses)
{
    System.Console.WriteLine($"Студент: {student.Name}");
}

#endregion
#region Task4
//Group students by age range and then by course, and calculate the average age for each group

#endregion
#region Task5
//Join Student, Enrollment, and Course and filter by enrollment date and course credits.
DateTime filterDate = new DateTime(2025, 1, 1);
int minCredits = 3;

var filteredEnrollments = enrollments
    .Where(e => e.EnrollmentDate >= filterDate)
    .Join(students, e => e.StudentId, s => s.StudentId, (e, s) => new { e, s })
    .Join(courses, es => es.e.CourseId, c => c.CourseId, (es, c) => new
    {
        Student = es.s.Name,
        Course = c.Title,
        Credits = c.Credits,
        Date = es.e.EnrollmentDate
    })
    .Where(x => x.Credits >= minCredits);

foreach (var entry in filteredEnrollments)
{
    System.Console.WriteLine($"{entry.Student} — {entry.Course}, Кредиты: {entry.Credits}, Дата: {entry.Date.ToShortDateString()}");
}


#endregion
#region Task6
//Calculate the total credits each student has enrolled in.

var totalCreditsPerStudent = enrollments
    .Join(courses, e => e.CourseId, c => c.CourseId, (e, c) => new { e.StudentId, c.Credits })
    .GroupBy(x => x.StudentId)
    .Select(g => new
    {
        StudentId = g.Key,
        TotalCredits = g.Sum(x => x.Credits)
    })
    .Join(students, g => g.StudentId, s => s.StudentId, (g, s) => new
    {
        Student = s.Name,
        Credits = g.TotalCredits
    });

foreach (var entry in totalCreditsPerStudent)
{
    System.Console.WriteLine($"{entry.Student} — Total loans: {entry.Credits}"); 
}


#endregion
#region Task7
//Find the number of students enrolled in each course.
var studentCountPerCourse = enrollments
    .GroupBy(e => e.CourseId)
    .Select(g => new
    {
        CourseId = g.Key,
        StudentCount = g.Count()
    })
    .Join(courses, g => g.CourseId, c => c.CourseId, (g, c) => new
    {
        Course = c.Title,
        Count = g.StudentCount
    });

foreach (var entry in studentCountPerCourse)
{
    System.Console.WriteLine($"{entry.Course} — Студентов: {entry.Count}");
}


#endregion
#region Task8
//Find all courses that a specific student, say "Bob", is not enrolled in.

var bobId = students.FirstOrDefault(s => s.Name == "Bob")?.StudentId;

var bobCourseIds = enrollments
    .Where(e => e.StudentId == bobId)
    .Select(e => e.CourseId)
    .ToHashSet();

var coursesNotEnrolled = courses
    .Where(c => !bobCourseIds.Contains(c.CourseId))
    .ToList();

foreach (var course in coursesNotEnrolled)
{
    System.Console.WriteLine($"Курс: {course.Title}");
}


#endregion