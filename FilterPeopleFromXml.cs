using System;
using System.Linq;
using System.Xml.Linq;
using System.Text.Json;

public static string FilterPeopleFromXml(string xmlData)
{
    if (string.IsNullOrEmpty(xmlData))
        return JsonSerializer.Serialize(new { Names = new string[0], TotalSalary = 0, AverageSalary = 0, MaxSalary = 0, Count = 0 });

    var doc = XDocument.Parse(xmlData);
    
    var filteredPeople = doc.Descendants("Person")
        .Where(p => 
        {
            var age = int.Parse(p.Element("Age").Value);
            var department = p.Element("Department").Value;
            var salary = decimal.Parse(p.Element("Salary").Value);
            var hireDate = DateTime.Parse(p.Element("HireDate").Value);
            
            return age > 30 && 
                   department == "IT" && 
                   salary > 5000 && 
                   hireDate < new DateTime(2019, 1, 1);
        })
        .Select(p => new
        {
            Name = p.Element("Name").Value,
            Salary = decimal.Parse(p.Element("Salary").Value)
        })
        .ToList();

    if (filteredPeople.Count == 0)
    {
        return JsonSerializer.Serialize(new { Names = new string[0], TotalSalary = 0, AverageSalary = 0, MaxSalary = 0, Count = 0 });
    }

    var names = filteredPeople.Select(p => p.Name).OrderBy(n => n).ToArray();
    var totalSalary = filteredPeople.Sum(p => p.Salary);
    var averageSalary = filteredPeople.Average(p => p.Salary);
    var maxSalary = filteredPeople.Max(p => p.Salary);
    var count = filteredPeople.Count;

    var result = new
    {
        Names = names,
        TotalSalary = totalSalary,
        AverageSalary = averageSalary,
        MaxSalary = maxSalary,
        Count = count
    };

    return JsonSerializer.Serialize(result);
}