using System.Text.Json;

namespace ConsoleApp22
{

    class Student
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public DateTime Birthday { get; set; }
        public List<int> Marks { get; set; }
        public Student() { }

        public Student(string name, string surname, DateTime birthday)
        {
            Name = name;
            Surname = surname;
            Birthday = birthday;
            Marks = new List<int>();
        }

        public void Show_students()
        {
            Console.WriteLine($"\nName: {Name}");
            Console.WriteLine($"Surname: {Surname}");
            Console.WriteLine($"Birthday: {Birthday.ToShortDateString()}");
            Console.Write("Marks: ");
            foreach (var item in Marks)
                Console.Write(item + " ");
            Console.WriteLine();
        }

        public int CompareTo(Student? other)
        {
            return this.Birthday.CompareTo(other.Birthday);
        }
    }

    class University
    {
        private List<Student> students;
        public string Name { get; set; }

        public University(string name)
        {
            Name = name;
            students = new List<Student>();
        }

        public void AddStudent(Student s)
        {
            students.Add(s);
        }

        public void PrintAllStudents()
        {
            if (students.Count == 0)
            {
                Console.WriteLine("No students!");
                return;
            }

            foreach (var s in students)
                s.Show_students();
        }

        public Student GetBestStudent()
        {
            Student best = null;
            double bestAvg = 0;

            foreach (var s in students)
            {
                if (s.Marks.Count == 0) continue;

                int sum = 0;
                foreach (int m in s.Marks)
                    sum += m;

                double avg = (double)sum / s.Marks.Count;

                if (best == null || avg > bestAvg)
                {
                    best = s;
                    bestAvg = avg;
                }
            }
            return best;
        }

        public List<Student> FindByName(string name)
        {
            List<Student> result = new List<Student>();
            foreach (var s in students)
                if (string.Equals(s.Name, name, StringComparison.OrdinalIgnoreCase))
                    result.Add(s);
            return result;
        }

        public void SaveToJson(string path)
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string json = JsonSerializer.Serialize(students, options);
            File.WriteAllText(path, json);
        }

        public void LoadFromJson(string path)
        {
            if (!File.Exists(path))
            {
                Console.WriteLine("File not found!");
                return;
            }

            string json = File.ReadAllText(path);
            students = JsonSerializer.Deserialize<List<Student>>(json);
        }
    }


    internal class Program
    {
        static void Main(string[] args)
        {
            University uni = new University("University");
            const string FILE = "students.json";

            while (true)
            {
                Console.WriteLine("\n--- MENU ---");
                Console.WriteLine("1 - Add student");
                Console.WriteLine("2 - Show all students");
                Console.WriteLine("3 - Best student");
                Console.WriteLine("4 - Find by name");
                Console.WriteLine("5 - Save to JSON");
                Console.WriteLine("6 - Load from JSON");
                Console.WriteLine("0 - Exit");

                Console.Write("Choose: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddStudentMenu(uni);
                        break;

                    case "2":
                        uni.PrintAllStudents();
                        break;

                    case "3":
                        Student best = uni.GetBestStudent();
                        if (best != null)
                            best.Show_students();
                        else
                            Console.WriteLine("No students with marks");
                        break;

                    case "4":
                        Console.Write("Enter name: ");
                        string name = Console.ReadLine();
                        var list = uni.FindByName(name);
                        if (list.Count == 0)
                            Console.WriteLine("No students found");
                        else
                            foreach (var s in list)
                                s.Show_students();
                        break;

                    case "5":
                        uni.SaveToJson(FILE);
                        Console.WriteLine("Saved to JSON!");
                        break;

                    case "6":
                        uni.LoadFromJson(FILE);
                        Console.WriteLine("Loaded from JSON!");
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Wrong choice!");
                        break;
                }
            }
        }

        static void AddStudentMenu(University uni)
        {
            Console.Write("Name: ");
            string name = Console.ReadLine();

            Console.Write("Surname: ");
            string surname = Console.ReadLine();

            Console.Write("Birthday (yyyy-mm-dd): ");
            DateTime birthday = DateTime.Parse(Console.ReadLine());

            Student s = new Student(name, surname, birthday);

            Console.Write("Enter marks (space separated): ");
            string[] marks = Console.ReadLine().Split(' ');

            foreach (string m in marks)
                s.Marks.Add(int.Parse(m));

            uni.AddStudent(s);
            Console.WriteLine("Student added!");
        }


    }
}
