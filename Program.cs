using System;
using System.Collections.Generic;
using System.IO;

namespace FileApp
{
    //интерфейсы

    public interface IStudentOperations
    {
        void DisplayInfo();
        double CalculateAverage();
    }

    public interface IFileOperations
    {
        void SaveToFile(string path);
    }

    public interface IExcellentStudent
    {
        bool IsExcellent { get; }
    }

    //классы

    public class Student : IStudentOperations, IExcellentStudent, IFileOperations
    {
        public string LastName { get; set; }
        public List<int> Grades { get; private set; }

        public Student(string lastName)
        {
            LastName = lastName;
            Grades = new List<int>();
        }

        public Student(string lastName, List<int> grades)
        {
            LastName = lastName;
            Grades = grades;
        }

        // Реализация IStudentOperations
        public void DisplayInfo()
        {
            Console.Write($"{LastName}: ");
            foreach (var grade in Grades)
            {
                Console.Write($"{grade} ");
            }
            Console.WriteLine($"(Средний: {CalculateAverage():F2})");
        }

        public double CalculateAverage()
        {
            if (Grades.Count == 0) return 0;
            double sum = 0;
            foreach (int grade in Grades)
            {
                sum += grade;
            }
            return sum / Grades.Count;
        }

        // Реализация IExcellentStudent
        public bool IsExcellent
        {
            get
            {
                foreach (int grade in Grades)
                {
                    if (grade != 5)
                        return false;
                }
                return Grades.Count > 0;
            }
        }

        // Реализация IFileOperations
        public void SaveToFile(string path)
        {
            using (StreamWriter writer = new StreamWriter(path, true))
            {
                writer.Write($"{LastName};");
                foreach (var grade in Grades)
                {
                    writer.Write($"{grade},");
                }
                writer.WriteLine();
            }
        }
    }

    public class Group : IStudentOperations, IFileOperations
    {
        public string Name { get; set; }
        public List<Student> Students { get; private set; }

        public Group(string name)
        {
            Name = name;
            Students = new List<Student>();
        }

        // Реализация IStudentOperations
        public void DisplayInfo()
        {
            Console.WriteLine($"Группа: {Name}");
            Console.WriteLine($"Количество студентов: {Students.Count}");

            double groupAverage = 0;
            foreach (var student in Students)
            {
                groupAverage += student.CalculateAverage();
            }
            if (Students.Count > 0)
            {
                groupAverage /= Students.Count;
            }
            Console.WriteLine($"Средний балл группы: {groupAverage:F2}");
        }

        public double CalculateAverage()
        {
            if (Students.Count == 0) return 0;
            double sum = 0;
            foreach (var student in Students)
            {
                sum += student.CalculateAverage();
            }
            return sum / Students.Count;
        }

        // Реализация IFileOperations
        public void SaveToFile(string path)
        {
            using (StreamWriter writer = new StreamWriter(path, true))
            {
                writer.WriteLine($"Группа: {Name}");
                foreach (var student in Students)
                {
                    writer.Write($"  {student.LastName}: ");
                    foreach (var grade in student.Grades)
                    {
                        writer.Write($"{grade} ");
                    }
                    writer.WriteLine($"(Средний: {student.CalculateAverage():F2})");
                }
                writer.WriteLine();
            }
        }
    }

    public class Course
    {
        public int Number { get; set; }
        public List<Group> Groups { get; private set; }

        public Course(int number)
        {
            Number = number;
            Groups = new List<Group>();
        }
    }

    public class Institute : IStudentOperations, IFileOperations
    {
        public string Name { get; set; }
        public List<Course> Courses { get; private set; }

        public Institute(string name)
        {
            Name = name;
            Courses = new List<Course>();
        }

        // Реализация IStudentOperations
        public void DisplayInfo()
        {
            Console.WriteLine($"Институт: {Name}");
            Console.WriteLine($"Количество курсов: {Courses.Count}");

            int totalStudents = 0;
            foreach (var course in Courses)
            {
                foreach (var group in course.Groups)
                {
                    totalStudents += group.Students.Count;
                }
            }
            Console.WriteLine($"Всего студентов: {totalStudents}");
        }

        public double CalculateAverage()
        {
            int totalStudents = 0;
            double totalSum = 0;

            foreach (var course in Courses)
            {
                foreach (var group in course.Groups)
                {
                    foreach (var student in group.Students)
                    {
                        totalSum += student.CalculateAverage();
                        totalStudents++;
                    }
                }
            }

            return totalStudents > 0 ? totalSum / totalStudents : 0;
        }

        // Реализация IFileOperations
        public void SaveToFile(string path)
        {
            using (StreamWriter writer = new StreamWriter(path, true))
            {
                writer.WriteLine($"================ {Name} ================");
                foreach (var course in Courses)
                {
                    writer.WriteLine($"Курс {course.Number}:");
                    foreach (var group in course.Groups)
                    {
                        writer.WriteLine($"  Группа {group.Name}:");
                        foreach (var student in group.Students)
                        {
                            writer.Write($"    {student.LastName}: ");
                            foreach (var grade in student.Grades)
                            {
                                writer.Write($"{grade} ");
                            }
                            writer.WriteLine($"(Средний: {student.CalculateAverage():F2})");
                        }
                    }
                }
                writer.WriteLine();
            }
        }
    }

    // ==================== ДЕЛЕГАТЫ ====================

    public delegate void StudentActionDelegate(Student student);
    public delegate void DisplayInfoDelegate();

    class Program
    {
        static List<Institute> institutes = new List<Institute>();

        // Многоадресный делегат для работы со студентами
        static StudentActionDelegate studentActions;

        // Делегат для отображения информации
        static DisplayInfoDelegate displayInfo;

        static void Main()
        {
            // Добавляем методы в многоадресный делегат
            studentActions += DisplayStudentInfo;
            studentActions += CheckIfExcellent;
            studentActions += SaveStudentToFile;

            // Добавляем методы для отображения информации
            displayInfo += DisplayAllInstitutesInfo;
            displayInfo += DisplayAllGroupsInfo;
            displayInfo += DisplayAllStudentsInfo;

            while (true)
            {
                Console.WriteLine("\n=== МЕНЮ ===");
                Console.WriteLine("1. Добавить институт");
                Console.WriteLine("2. Добавить курс");
                Console.WriteLine("3. Добавить группу");
                Console.WriteLine("4. Добавить студента");
                Console.WriteLine("5. Показать все данные");
                Console.WriteLine("6. Отличники 3 курса");
                Console.WriteLine("7. Выполнить все действия над студентами (делегат)");
                Console.WriteLine("8. Отобразить всю информацию (делегат)");
                Console.WriteLine("9. Сохранить всех отличников в файл");
                Console.WriteLine("10. Выход");
                Console.Write("Выберите пункт: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": AddInstitute(); break;
                    case "2": AddCourse(); break;
                    case "3": AddGroup(); break;
                    case "4": AddStudent(); break;
                    case "5": ShowAllData(); break;
                    case "6": ShowThirdCourseExcellentStudents(); break;
                    case "7": ExecuteStudentActions(); break;
                    case "8": ExecuteDisplayInfo(); break;
                    case "9": SaveAllExcellentStudentsToFile(); break;
                    case "10": return;
                    default: Console.WriteLine("Нет такого пункта!"); break;
                }
            }
        }

        // ==================== МЕТОДЫ ДЛЯ ДЕЛЕГАТОВ ====================

        static void DisplayStudentInfo(Student student)
        {
            Console.WriteLine("\n--- Информация о студенте ---");
            student.DisplayInfo();
        }

        static void CheckIfExcellent(Student student)
        {
            if (student.IsExcellent)
            {
                Console.WriteLine($"{student.LastName} - ОТЛИЧНИК!");
            }
            else
            {
                Console.WriteLine($"{student.LastName} - не отличник");
            }
        }

        static void SaveStudentToFile(Student student)
        {
            string path = @"C:\Users\Мэри\OneDrive\Рабочий стол\Универ\2 курс\3 семестр\Конструирование алгоритмов и структур данных\Лабораторные\students_delegate.txt";
            student.SaveToFile(path);
            Console.WriteLine($"Студент {student.LastName} сохранен в файл");
        }

        static void DisplayAllInstitutesInfo()
        {
            Console.WriteLine("\n=== ИНФОРМАЦИЯ ОБ ИНСТИТУТАХ ===");
            foreach (var institute in institutes)
            {
                institute.DisplayInfo();
                Console.WriteLine();
            }
        }

        static void DisplayAllGroupsInfo()
        {
            Console.WriteLine("\n=== ИНФОРМАЦИЯ О ГРУППАХ ===");
            foreach (var institute in institutes)
            {
                foreach (var course in institute.Courses)
                {
                    foreach (var group in course.Groups)
                    {
                        group.DisplayInfo();
                    }
                }
            }
        }

        static void DisplayAllStudentsInfo()
        {
            Console.WriteLine("\n=== ИНФОРМАЦИЯ О СТУДЕНТАХ ===");
            foreach (var institute in institutes)
            {
                foreach (var course in institute.Courses)
                {
                    foreach (var group in course.Groups)
                    {
                        foreach (var student in group.Students)
                        {
                            student.DisplayInfo();
                        }
                    }
                }
            }
        }

        static void ExecuteStudentActions()
        {
            Console.WriteLine("\n=== ВЫПОЛНЕНИЕ ДЕЙСТВИЙ НАД ВСЕМИ СТУДЕНТАМИ ===");

            if (studentActions != null)
            {
                foreach (var institute in institutes)
                {
                    foreach (var course in institute.Courses)
                    {
                        foreach (var group in course.Groups)
                        {
                            foreach (var student in group.Students)
                            {
                                // Вызываем все методы, прикрепленные к делегату
                                studentActions(student);
                                Console.WriteLine();
                            }
                        }
                    }
                }
            }
            else
            {
                Console.WriteLine("Делегат не содержит методов!");
            }
        }

        static void ExecuteDisplayInfo()
        {
            Console.WriteLine("\n=== ОТОБРАЖЕНИЕ ВСЕЙ ИНФОРМАЦИИ ===");

            if (displayInfo != null)
            {
                displayInfo();
            }
            else
            {
                Console.WriteLine("Делегат не содержит методов!");
            }
        }

        // ==================== СТАРЫЕ МЕТОДЫ (адаптированные) ====================

        static void AddInstitute()
        {
            Console.Write("Введите название института: ");
            string name = Console.ReadLine();
            institutes.Add(new Institute(name));
            Console.WriteLine("Институт добавлен!");
        }

        static void AddCourse()
        {
            if (institutes.Count == 0)
            {
                Console.WriteLine("Сначала добавьте институт!");
                return;
            }

            Console.WriteLine("Выберите институт:");
            for (int i = 0; i < institutes.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {institutes[i].Name}");
            }

            if (int.TryParse(Console.ReadLine(), out int index) && index >= 1 && index <= institutes.Count)
            {
                Console.Write("Введите номер курса: ");
                if (int.TryParse(Console.ReadLine(), out int number))
                {
                    institutes[index - 1].Courses.Add(new Course(number));
                    Console.WriteLine("Курс добавлен!");
                }
            }
        }

        static void AddGroup()
        {
            if (institutes.Count == 0)
            {
                Console.WriteLine("Сначала добавьте институт!");
                return;
            }

            Console.WriteLine("Выберите институт:");
            for (int i = 0; i < institutes.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {institutes[i].Name}");
            }

            if (int.TryParse(Console.ReadLine(), out int instituteIndex) && instituteIndex >= 1 && instituteIndex <= institutes.Count)
            {
                Institute institute = institutes[instituteIndex - 1];
                if (institute.Courses.Count == 0)
                {
                    Console.WriteLine("Сначала добавьте курс!");
                    return;
                }

                Console.WriteLine("Выберите курс:");
                for (int i = 0; i < institute.Courses.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {institute.Courses[i].Number} курс");
                }

                if (int.TryParse(Console.ReadLine(), out int courseIndex) && courseIndex >= 1 && courseIndex <= institute.Courses.Count)
                {
                    Console.Write("Введите название группы: ");
                    string name = Console.ReadLine();
                    institute.Courses[courseIndex - 1].Groups.Add(new Group(name));
                    Console.WriteLine("Группа добавлена!");
                }
            }
        }

        static void AddStudent()
        {
            if (institutes.Count == 0)
            {
                Console.WriteLine("Сначала добавьте институт!");
                return;
            }

            Console.WriteLine("Выберите институт:");
            for (int i = 0; i < institutes.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {institutes[i].Name}");
            }

            if (int.TryParse(Console.ReadLine(), out int instituteIndex) && instituteIndex >= 1 && instituteIndex <= institutes.Count)
            {
                Institute institute = institutes[instituteIndex - 1];
                if (institute.Courses.Count == 0)
                {
                    Console.WriteLine("Сначала добавьте курс!");
                    return;
                }

                Console.WriteLine("Выберите курс:");
                for (int i = 0; i < institute.Courses.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {institute.Courses[i].Number} курс");
                }

                if (int.TryParse(Console.ReadLine(), out int courseIndex) && courseIndex >= 1 && courseIndex <= institute.Courses.Count)
                {
                    Course course = institute.Courses[courseIndex - 1];
                    if (course.Groups.Count == 0)
                    {
                        Console.WriteLine("Сначала добавьте группу!");
                        return;
                    }

                    Console.WriteLine("Выберите группу:");
                    for (int i = 0; i < course.Groups.Count; i++)
                    {
                        Console.WriteLine($"{i + 1}. {course.Groups[i].Name}");
                    }

                    if (int.TryParse(Console.ReadLine(), out int groupIndex) && groupIndex >= 1 && groupIndex <= course.Groups.Count)
                    {
                        Console.Write("Введите фамилию студента: ");
                        string lastName = Console.ReadLine();

                        Console.Write("Введите оценки через пробел (2-5): ");
                        string[] gradesInput = Console.ReadLine().Split(' ');

                        List<int> grades = new List<int>();
                        foreach (string grade in gradesInput)
                        {
                            if (int.TryParse(grade, out int g) && g >= 2 && g <= 5)
                            {
                                grades.Add(g);
                            }
                        }

                        Student student = new Student(lastName, grades);
                        course.Groups[groupIndex - 1].Students.Add(student);
                        Console.WriteLine("Студент добавлен!");
                    }
                }
            }
        }

        static void ShowAllData()
        {
            if (institutes.Count == 0)
            {
                Console.WriteLine("Данных нет!");
                return;
            }

            foreach (var institute in institutes)
            {
                Console.WriteLine($"\nИнститут: {institute.Name}");
                foreach (var course in institute.Courses)
                {
                    Console.WriteLine($"  Курс {course.Number}:");
                    foreach (var group in course.Groups)
                    {
                        Console.WriteLine($"    Группа {group.Name}:");
                        foreach (var student in group.Students)
                        {
                            Console.Write($"      {student.LastName} - оценки: ");
                            foreach (var grade in student.Grades)
                            {
                                Console.Write($"{grade} ");
                            }
                            Console.WriteLine($"| Средний балл: {student.CalculateAverage():F2}");
                        }
                    }
                }
            }
        }

        static void ShowThirdCourseExcellentStudents()
        {
            Console.WriteLine("\nОтличники 3 курса:");
            bool found = false;

            foreach (var institute in institutes)
            {
                foreach (var course in institute.Courses)
                {
                    if (course.Number == 3)
                    {
                        foreach (var group in course.Groups)
                        {
                            foreach (var student in group.Students)
                            {
                                if (student.IsExcellent)
                                {
                                    Console.WriteLine($"Фамилия: {student.LastName}, " +
                                                    $"Институт: {institute.Name}, " +
                                                    $"Группа: {group.Name}, " +
                                                    $"Средний балл: {student.CalculateAverage():F2}");
                                    found = true;
                                }
                            }
                        }
                    }
                }
            }

            if (!found)
            {
                Console.WriteLine("Отличников на 3 курсе не найдено.");
            }
        }

        static void SaveAllExcellentStudentsToFile()
        {
            string path = @"C:\Users\Мэри\OneDrive\Рабочий стол\Универ\2 курс\3 семестр\Конструирование алгоритмов и структур данных\Лабораторные\excellent_students_all.txt";

            string directory = Path.GetDirectoryName(path);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            try
            {
                using (StreamWriter writer = new StreamWriter(path, false, System.Text.Encoding.Default))
                {
                    writer.WriteLine("ВСЕ СТУДЕНТЫ-ОТЛИЧНИКИ:");
                    writer.WriteLine("========================");

                    bool found = false;

                    foreach (var institute in institutes)
                    {
                        foreach (var course in institute.Courses)
                        {
                            foreach (var group in course.Groups)
                            {
                                foreach (var student in group.Students)
                                {
                                    if (student.IsExcellent)
                                    {
                                        writer.WriteLine($"Фамилия: {student.LastName}, " +
                                                        $"Институт: {institute.Name}, " +
                                                        $"Курс: {course.Number}, " +
                                                        $"Группа: {group.Name}, " +
                                                        $"Средний балл: {student.CalculateAverage():F2}");
                                        found = true;
                                    }
                                }
                            }
                        }
                    }

                    if (!found)
                    {
                        writer.WriteLine("Отличников не найдено.");
                    }
                }
                Console.WriteLine($"Результат сохранен в файл: {path}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при сохранении: {ex.Message}");
            }
        }
    }
}