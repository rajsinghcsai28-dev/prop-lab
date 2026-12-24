
using System;
using System.Collections.Generic;
using System.Linq;

public class StudentService
{
    // Record DTOs
    public record Student(int Id, string Name, string Department, int Age, double GPA);

    public record CourseEnrollment(int StudentId, string CourseName);

    // Get all students
    public List<Student> GetStudents()
    {
        return
        [
            new(1, "Aarav", "CS", 20, 8.9),
            new(2, "Priya", "CS", 21, 9.4),
            new(3, "Rohan", "ECE", 22, 7.2),
            new(4, "Ananya", "MECH", 20, 8.1),
            new(5, "Vikram", "CS", 23, 6.5),
            new(6, "Neha", "ECE", 21, 8.9),
            new(7, "Kabir", "MECH", 22, 7.8)
        ];
    }

    // Get course enrollments
    public List<CourseEnrollment> GetCourseEnrollments()
    {
        return new List<CourseEnrollment>
        {
            new(1, "Data Structures"),
            new(1, "Operating Systems"),
            new(2, "AI & ML"),
            new(3, "Digital Circuits"),
            new(6, "Embedded Systems")
        };
    }

    // Query 1 - Filtering using Where
    public List<Student> FilterData()
    {
        var students = GetStudents();

        var csStudents = students.Where(s => s.Department == "CS");

        return csStudents.ToList();
    }

    // Query 2 - Pagination using Skip and Take
    public List<Student> Pagination(int pageNumber = 1, int pageSize = 3)
    {
        if (pageNumber < 1)
            pageNumber = 1;

        if (pageSize < 1)
            pageSize = 3;

        var students = GetStudents();

        return students
            .OrderByDescending(s => s.GPA)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToList();
    }

    // Query 3 - First student retrieval
    public Student? GetFirstStudent()
    {
        var students = GetStudents();

        return students.FirstOrDefault();
    }

    // Query 8 - Safe Single Item Lookup
    public Student? SafeSingleTimeRetrival()
    {
        var students = GetStudents();

        return students.FirstOrDefault(
            s => s.Department == "CIVIL");
    }

    // Query 10 - Checking Conditions using Any and All
    public (bool hasLowGpa, bool isAllAreAdults) CheckingConditions()
    {
        var students = GetStudents();

        bool hasLowGpa = students.Any(s => s.GPA < 7.0);

        bool isAllAreAdults = students.All(s => s.Age >= 18);

        return (hasLowGpa, isAllAreAdults);
    }

    // Query 11 - Basic Aggregations
    // Count, Average, Max and Min
    public (int totalCsStudents, double averageGpa,
            double highestGpa, double lowestGpa) BasicAggregations()
    {
        var students = GetStudents();

        int csCount = students.Count(s => s.Department == "CS");

        double avgGpa = students.Average(s => s.GPA);

        double highestGpa = students.Max(s => s.GPA);

        double lowestGpa = students.Min(s => s.GPA);

        return (csCount, avgGpa, highestGpa, lowestGpa);
    }
}

// Main Program
public class Program
{
    public static void Main(string[] args)
    {
        StudentService service = new StudentService();

        // 1. First Student
        Console.WriteLine("===== FIRST STUDENT =====");

        var first = service.GetFirstStudent();

        Console.WriteLine(first?.Name ?? "No student found");

        // 2. Safe Single Item Lookup
        Console.WriteLine("\n===== CIVIL STUDENT =====");

        var civilStudent = service.SafeSingleTimeRetrival();

        if (civilStudent != null)
        {
            Console.WriteLine(civilStudent.Name);
        }
        else
        {
            Console.WriteLine("No CIVIL student found.");
        }

        // 3. Pagination
        Console.WriteLine("\n===== PAGINATION =====");

        var result = service.Pagination(1, 3);

        foreach (var student in result)
        {
            Console.WriteLine($"{student.Name} - {student.GPA}");
        }

        // 4. Filter Students
        Console.WriteLine("\n===== CS STUDENTS =====");

        foreach (var student in service.FilterData())
        {
            Console.WriteLine($"{student.Name} - {student.Department}");
        }

        // 5. Checking Conditions
        Console.WriteLine("\n===== CHECKING CONDITIONS =====");

        var conditions = service.CheckingConditions();

        Console.WriteLine(
            $"Any student has GPA below 7.0: {conditions.hasLowGpa}");

        Console.WriteLine(
            $"All students are adults: {conditions.isAllAreAdults}");

        // 6. Basic Aggregations
        Console.WriteLine("\n===== BASIC AGGREGATIONS =====");

        var aggregation = service.BasicAggregations();

        Console.WriteLine(
            $"Total CS Students: {aggregation.totalCsStudents}");

        Console.WriteLine(
            $"Average GPA: {aggregation.averageGpa:F2}");

        Console.WriteLine(
            $"Highest GPA: {aggregation.highestGpa}");

        Console.WriteLine(
            $"Lowest GPA: {aggregation.lowestGpa}");
    }
}
