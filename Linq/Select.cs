using System;
using System.Collections.Generic;
using System.Linq;

class LinqDemo
{
    public static void start()
    {
        // --------------------------------------
        // Dataset
        // --------------------------------------
        var students = new List<Student>
        {
            new Student { Id = 1, Name = "Alice", Age = 20, Marks = 85, Subjects = new List<string>{"Math", "Physics"} },
            new Student { Id = 2, Name = "Bob", Age = 22, Marks = 70, Subjects = new List<string>{"Biology", "Chemistry"} },
            new Student { Id = 3, Name = "Charlie", Age = 23, Marks = 95, Subjects = new List<string>{"Math", "Biology"} },
            new Student { Id = 4, Name = "David", Age = 21, Marks = 60, Subjects = new List<string>{"History"} },
            new Student { Id = 5, Name = "Eva", Age = 20, Marks = 55, Subjects = new List<string>{"Math", "Chemistry"} }
        };

        var departments = new List<(int StudentId, string Dept)>
        {
            (1, "Science"), (2, "Biology"), (3, "Math"), (4, "Arts"), (5, "Chemistry")
        };

        // ==============================
        // STEP 1: Projection (Select)
        // ==============================
        var projection = students.Select(s => s.Name).ToList();

        Console.WriteLine("--- Projection ---");
        projection.ForEach(Console.WriteLine);

        // Overload : Select with index
        var projectionWithIndex = students.Select((s, index) => $"{index + 1}. {s.Name}").ToList();
        
        Console.WriteLine("--- Projection with Index ---");
        projectionWithIndex.ForEach(Console.WriteLine);

        // ==============================
        // STEP 2: Filtering (Where)
        // ==============================
        var filter = students.Where(s => s.Marks > 70).Select(s => s.Name).ToList();

        Console.WriteLine("--- Filtering ---");
        filter.ForEach(Console.WriteLine);

        // Overload example: Where with index
        var filterWithIndex = students.Where((s, index) => index % 2 == 0).Select(s => s.Name).ToList();

        Console.WriteLine("--- Filtering with Index ---");
        filterWithIndex.ForEach(Console.WriteLine);

        // ==============================
        // STEP 3: Sorting (OrderBy / ThenBy)
        // ==============================
        var sort = students.OrderBy(s => s.Age).ThenByDescending(s => s.Marks).Select(s => s.Name).ToList();
        Console.WriteLine("--- Sorting ---");
        sort.ForEach(Console.WriteLine);

        // ==============================
        // STEP 4: Join
        // ==============================
        var join = students.Join(departments,
                                 s => s.Id,
                                 d => d.StudentId,
                                 (s, d) => new { s.Name, d.Dept }).ToList();
        Console.WriteLine("--- Join ---");

        join.ForEach(item => Console.WriteLine($"{item.Name} - {item.Dept}"));

        // ==============================
        // STEP 5: Grouping (GroupBy)
        // ==============================
        var group = students.GroupBy(s => s.Age).ToList();
        Console.WriteLine("--- Grouping ---");
        
        foreach (var g in group)
            Console.WriteLine($"Age {g.Key}: {string.Join(", ", g.Select(s => s.Name))}");

        // ==============================
        // STEP 6: Aggregation (Sum, Avg, Max, Min, Count, Aggregate)
        // ==============================
        Console.WriteLine("--- Aggregation ---");
        Console.WriteLine("Sum of Marks: " + students.Sum(s => s.Marks));
        Console.WriteLine("Average Marks: " + students.Average(s => s.Marks));
        Console.WriteLine("Max Marks: " + students.Max(s => s.Marks));
        Console.WriteLine("Min Marks: " + students.Min(s => s.Marks));
        Console.WriteLine("Count of Students: " + students.Count());
        // Aggregate example
        var totalMarks = students.Aggregate(0, (sum, s) => sum + s.Marks);
        Console.WriteLine("Total Marks using Aggregate: " + totalMarks);

        // ==============================
        // STEP 7: Element Operators (First, Last, ElementAt)
        // ==============================
        Console.WriteLine("--- Element Operators ---");
        Console.WriteLine("First Student: " + students.First().Name);
        Console.WriteLine("Last Student: " + students.Last().Name);
        Console.WriteLine("ElementAt(2): " + students.ElementAt(2).Name);

        // Overload example: FirstOrDefault with predicate
        Console.WriteLine("First with Marks>90: " + students.FirstOrDefault(s => s.Marks > 90)?.Name);

        // ==============================
        // STEP 8: Set Operators (Distinct, Union, Intersect, Except)
        // ==============================
        var set1 = new List<int> { 1, 2, 3, 4 };
        var set2 = new List<int> { 3, 4, 5, 6 };
        Console.WriteLine("--- Set Operators ---");
        Console.WriteLine("Distinct: " + string.Join(", ", set1.Concat(new[]{2,1,3}).Distinct()));
        Console.WriteLine("Union: " + string.Join(", ", set1.Union(set2)));
        Console.WriteLine("Intersect: " + string.Join(", ", set1.Intersect(set2)));
        Console.WriteLine("Except: " + string.Join(", ", set1.Except(set2)));

        // ==============================
        // STEP 9: Partitioning (Skip, Take, SkipWhile, TakeWhile)
        // ==============================
        var partitionTake = students.OrderBy(s => s.Marks).Take(3).Select(s => s.Name).ToList();
        Console.WriteLine("--- Partitioning (Take 3) ---");
        partitionTake.ForEach(Console.WriteLine);

        var partitionSkip = students.OrderBy(s => s.Marks).Skip(2).Select(s => s.Name).ToList();
        Console.WriteLine("--- Partitioning (Skip 2) ---");
        partitionSkip.ForEach(Console.WriteLine);

        var partitionTakeWhile = students.TakeWhile(s => s.Marks > 60).Select(s => s.Name).ToList();
        Console.WriteLine("--- Partitioning TakeWhile (Marks>60) ---");
        partitionTakeWhile.ForEach(Console.WriteLine);

        var partitionSkipWhile = students.SkipWhile(s => s.Marks > 60).Select(s => s.Name).ToList();
        Console.WriteLine("--- Partitioning SkipWhile (Marks>60) ---");
        partitionSkipWhile.ForEach(Console.WriteLine);
    }
}

class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public int Marks { get; set; }
    public List<string> Subjects { get; set; }
}
