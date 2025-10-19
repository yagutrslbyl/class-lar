using ConsoleApp9;
using System;
using System.Collections.Generic;
using System.Transactions;

class Program
{
    static void Main()
    {
        Student student1 = new Student("Yaqut", "Rasulbayli", 19, 100);
        Student [] students = [student1];

    restart:
        {
            Console.WriteLine("1. Create new Student");
            Console.WriteLine("2. Delete Student");
            Console.WriteLine("3. Print All Students");
            Console.WriteLine("4. Print fav Students (Grade > 91)");
            Console.WriteLine("0. Exit");
            Console.Write("Seçim edin: ");

            string choice = Console.ReadLine();
            Console.Clear();

            switch (choice)
            {
                case "1":
                    students = creatNewStudent(students);
                    break;

                case "2":
                    Console.Write("Delete student\n");
                    PrintAllStudents(students);
                    students = deletestudent(students);
                    break;

                case "3":
                    Console.WriteLine("Bütün telebeler:");
                    PrintAllStudents(students);
                    break;

                case "4":
                    Console.WriteLine("Grade > 91 olan telebeler:");
                    foreach (var s in students)
                        if (s.Grade > 91)
                            Console.WriteLine($"{s.Name} {s.Surname} - Grade: {s.Grade}");
                    break;
                case "0":
                    return;

                default:
                    Console.WriteLine("Yanlış seçim!");
                    break;
            }
            goto restart;
        }
    }



    static Student[] deletestudent(Student[] students)
    {
        Console.WriteLine("Enter index");
        int index = Convert.ToInt32(Console.ReadLine());
        if (index > students.Length)
        {
            Console.WriteLine("Student not found");
            return students;
        }

        for (int i = index - 1; i < students.Length - 1; i++)
        {
            students[i] = students[i + 1];
        }
        Array.Resize(ref students, students.Length - 1);
        Console.WriteLine("Successfully deleted!");
        return students;
    }

    private static void PrintAllStudents(Student[] students)
    {
        for (int i = 0; i < students.Length; i++)
            Console.WriteLine($"{i+1} - {students[i].Name} {students[i].Surname} - Age: {students[i].Age}, Grade: {students[i].Grade}");
    }

    private static Student[] creatNewStudent(Student[] students)
    {
    enterName:
        Console.Write("Name: ");
        string name = Console.ReadLine();
        if (name.Length < 3)
        {
            Console.WriteLine("Length of name has to be more than 3 character");
            goto enterName;
        }

        Console.Write("Surname: ");
        string surname = Console.ReadLine();



    enterAge:
        Console.Write("Age: ");
        int age;
        bool isparsedAge = int.TryParse(Console.ReadLine(), out age);
        if (!isparsedAge)
        {
            Console.WriteLine("Enter correct age");
            goto enterAge;
        }
    enterGrade:
        Console.Write("Grade: ");
        int grade;
        bool isparsedGrade = int.TryParse(Console.ReadLine(), out grade);
        if (!isparsedGrade)
        {
            Console.WriteLine("Enter correct grade");
            goto enterGrade;
        }

        Student allStudents = new(name, surname, age, grade);
        Array.Resize (ref students, students.Length+1);
        students[^1] = allStudents;
        Console.WriteLine("Student created!");
        return students;
    }
}
