using System.IO;
using System.Text.Json;

Console.WriteLine($"1) ________RELATIVE VA ABSOLUTE PATH_________");

string path = Path.Combine("data, tasks.json");
bool oldinBormidi = File.Exists(path);
string fullPath = Path.GetFullPath(path);

Console.WriteLine($"Relative path: {path}");
Console.WriteLine($"Current directory: {Environment.CurrentDirectory}");
Console.WriteLine($"Absolute path: {fullPath}");
Console.WriteLine($"File name: {Path.GetFileName(path)}");
Console.WriteLine($"Extention: {Path.GetExtension(path)}");
Console.WriteLine($"Fayl bormi (GetFullPath'dan oldin): {oldinBormidi}");
Console.WriteLine($"Fayl bormi (GetFullPath'dan keyin): {File.Exists(path)}");

Console.WriteLine($"2) ________File with text_________");

Directory.CreateDirectory("data");
string notesPath = Path.Combine("data", "notes.txt");

File.WriteAllText(notesPath, "First Line");
File.AppendAllText(notesPath, Environment.NewLine + "Second line");

Console.WriteLine();
Console.WriteLine(File.ReadAllText(notesPath));

Console.WriteLine($"3) ________Files in the File _________");

Console.WriteLine();
foreach (string file in Directory.GetFiles("data"))
{
    Console.WriteLine(Path.GetFileName(file));
}

Console.WriteLine($"4) _______One object and Json__________");

var options = new JsonSerializerOptions { WriteIndented = true };
string studentPath = Path.Combine("data", "student.json");

var student = new Student { Id = 1, Name = "Dilshod", Age = 17 };
string json = JsonSerializer.Serialize(student, options);
File.WriteAllText(studentPath, json);

string studentJson = File.ReadAllText(studentPath);
Student? loadedStudent = JsonSerializer.Deserialize<Student>(studentJson);

Console.WriteLine();
if (loadedStudent != null)
{
    Console.WriteLine($"Id: {loadedStudent.Id}, Name: {loadedStudent.Name}, Age: {loadedStudent.Age}");
}
else
{
    Console.WriteLine("Student ma'lumoti null!");
}

Console.WriteLine($"5) _______ Json list __________");

var students = new List<Student>
{
    new Student { Id = 1, Name = "Dilshod", Age = 17 },
    new Student { Id = 2, Name = "Abdullajon", Age = 18 },
    new Student { Id = 3, Name = "Sanjar", Age = 19 }
};

string studentsPath = Path.Combine("data", "students.json");
File.WriteAllText(studentsPath, JsonSerializer.Serialize(students, options));

string studentsJson = File.ReadAllText(studentsPath);
List<Student>? loadedStudents = JsonSerializer.Deserialize<List<Student>>(studentsJson);

Console.WriteLine();
if (loadedStudents != null)
{
    foreach (Student s in loadedStudents)
    {
        Console.WriteLine($"Id: {s.Id}, Name: {s.Name}, Age: {s.Age}");
    }
}
else
{
    Console.WriteLine("Ro'yxat null!");
}