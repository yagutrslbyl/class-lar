using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp9;

public class Student
{
    public string Name;
    public string Surname;
    public int Age;
    public int Grade;

public Student(string name,string surname,int age,int grade)
    {
        Name = name;
        if (surname.Length > 3)
            Surname = surname;
        else Surname = "XXXXX";
        if(age>0)
            Age = age;
        if(grade>0 && grade<100)
        Grade = grade;
    }
}