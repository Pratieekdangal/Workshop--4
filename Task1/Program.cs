using OOPTasks;

var st1 = new Student { FullName = "Arjun Thapa", StudentId = 201, Faculty = "Computer Science" };
var st2 = new Student { FullName = "Sita Bhandari", StudentId = 202, Faculty = "IT" };

Console.WriteLine($"Student1: {st1.FullName}, ID: {st1.StudentId}, Faculty: {st1.Faculty}");
Console.WriteLine($"Student2: {st2.FullName}, ID: {st2.StudentId}, Faculty: {st2.Faculty}");
Console.WriteLine($"Institute: {Student.Institute}");
