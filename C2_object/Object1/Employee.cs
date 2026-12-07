using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Object1
{
    public class Employee : IComparable
    {
        private int idNumber;
        string? title;
        private double salary;
        private readonly double pay;
        public const string MOTTO = "Customer is never wrong.";

        public int IdNumber
        {
            get{return idNumber;}
            set{idNumber = value;}
        }

        public string? Name { get; set; } = "Jane Doe";
        public int Age { get; private set; }
        public int Birth { get; init; } = 1900;

        public Employee()
        {
            title = "Employee";
            IdNumber = 100;
            pay = 200;
        }
        public Employee(int id, string name)
        {
            IdNumber = id;
            Name = name;
        }
        public Employee(int id, string name, int age, int bd)
        {
            IdNumber = id;
            Name = name;
            Age = age;
            Birth = bd;
        }
        public Employee(int id): this(id, "Unknown", 0, 1900)
        {
            IdNumber = id;
        }

        public void WelcomeMessage()
        {
            Age = 20;
            System.Console.WriteLine($"Welcome Employee {idNumber} !!");
            System.Console.WriteLine($"Age {Age}");
            System.Console.WriteLine($"Name {Name}");
            System.Console.WriteLine($"Born {Birth}");
            System.Console.WriteLine("How can i help you?");
        }
        private void CalculateSalary()
        {
            salary = 1000;
        }
        public void AssignTitle(string title)
        {
            this.title = title;
        }

        int IComparable.CompareTo(object? obj)
        {
            throw new NotImplementedException();
        }

    }
}


namespace Object2
{
    public class Employee : IComparable
    {
        private int idNumber;
        string? title;
        private double salary;
        private readonly double pay;
        public const string MOTTO = "Customer is never wrong.";

        public int IdNumber
        {
            get{return idNumber;}
            set{idNumber = value;}
        }

        public string? Name { get; set; } = "Jane Doe";
        public int Age { get; private set; }
        public int Birth { get; init; } = 1900;

        public Employee()
        {
            title = "Employee";
            IdNumber = 100;
            pay = 200;
        }
        public Employee(int id, string name)
        {
            IdNumber = id;
            Name = name;
        }
        public Employee(int id, string name, int age, int bd)
        {
            IdNumber = id;
            Name = name;
            Age = age;
            Birth = bd;
        }
        public Employee(int id): this(id, "Unknown", 0, 1900)
        {
            IdNumber = id;
        }

        public void WelcomeMessage()
        {
            Age = 20;
            System.Console.WriteLine($"Welcome Employee {idNumber} !!");
            System.Console.WriteLine($"Age {Age}");
            System.Console.WriteLine($"Name {Name}");
            System.Console.WriteLine($"Born {Birth}");
            System.Console.WriteLine("How can i help you?");
        }
        private void CalculateSalary()
        {
            salary = 1000;
        }
        public void AssignTitle(string title)
        {
            this.title = title;
        }

        int IComparable.CompareTo(object? o)
        {
            int returnVal;
            if (o is null) return 1;
            Employee temp = (Employee)o;

            if (this.IdNumber > temp.IdNumber)
                returnVal = 1;
            else
                if (this.IdNumber < temp.IdNumber)
                    returnVal = -1;
                else
                    returnVal = 0;
            return returnVal;

        }

    }
    public class Employer
    {
        public int IdNumber { get; set; }
        public Employer(int empID)
        {
            IdNumber = empID;
            Console.WriteLine("Employee object {0} created", IdNumber);
        }
        ~Employer()
        {
            Console.WriteLine("Employee object {0} destroyed!", IdNumber);
        }
    }
}