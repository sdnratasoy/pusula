using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

public static string FilterEmployees(IEnumerable<(string Name, int Age, string Department, decimal Salary, DateTime HireDate)> employees)
{
    if (employees == null)
        return JsonSerializer.Serialize(new { Names = new string[0], TotalSalary = 0, AverageSalary = 0, MinSalary = 0, MaxSalary = 0, Count = 0 });

    var filteredEmployees = employees
        .Where(e => e.Age >= 25 && e.Age <= 40 &&
                   (e.Department == "IT" || e.Department == "Finance") &&
                   e.Salary >= 5000 && e.Salary <= 9000 &&
                   e.HireDate > new DateTime(2017, 12, 31))
        .ToList();

    if (filteredEmployees.Count == 0)
    {
        return JsonSerializer.Serialize(new { Names = new string[0], TotalSalary = 0, AverageSalary = 0, MinSalary = 0, MaxSalary = 0, Count = 0 });
    }

    var sortedNames = filteredEmployees
        .OrderByDescending(e => e.Name.Length)
        .ThenBy(e => e.Name)
        .Select(e => e.Name)
        .ToArray();

    var totalSalary = filteredEmployees.Sum(e => e.Salary);
    var averageSalary = Math.Round(filteredEmployees.Average(e => e.Salary), 2);
    var minSalary = filteredEmployees.Min(e => e.Salary);
    var maxSalary = filteredEmployees.Max(e => e.Salary);
    var count = filteredEmployees.Count;

    var result = new
    {
        Names = sortedNames,
        TotalSalary = totalSalary,
        AverageSalary = averageSalary,
        MinSalary = minSalary,
        MaxSalary = maxSalary,
        Count = count
    };

    return JsonSerializer.Serialize(result);
}