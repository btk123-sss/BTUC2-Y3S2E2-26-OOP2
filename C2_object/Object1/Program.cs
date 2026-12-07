using System.Runtime.InteropServices;
using Object1;


Employee myAssitant = new Employee();

myAssitant.WelcomeMessage();
myAssitant.IdNumber = 10;
myAssitant.WelcomeMessage();
System.Console.WriteLine($" {myAssitant.IdNumber} ");
myAssitant.Name = "Sylla";
// myAssitant.Age = 30;
System.Console.WriteLine($"Name: {myAssitant.Name}");

Employee manager = new Employee() {Birth = 2000};
manager.WelcomeMessage();
//manager.Birth = 2005;

// manager.MOTTO
System.Console.WriteLine($"Company motto: {Employee.MOTTO}");

Employee engineer = new Employee(20, "David");

Employee Technician = new Employee() {Name = "Theo", Birth = 1989};

System.Console.WriteLine(""); System.Console.WriteLine(""); System.Console.WriteLine("");
// -----------------------------------------------------------
Book book1 = new Book("Silas Marner", 350, 15.95);
Book book2 = new Book("Moby Dick", 250, 16.00);
System.Console.WriteLine($"Book 1: \"{book1.Title}\"");
System.Console.WriteLine($"Book 2: \"{book2.Title}\"");
Book book3;
book3 = book1 + book2;
System.Console.WriteLine("The new book is \"{0}\"", book3.Title);
System.Console.WriteLine("It has {0} pages and costs {1}",
book3.NumPages, book3.Price.ToString("C"));

System.Console.WriteLine($"Price of Book 2: \"{book2.Price}\"");
Book book4 = -book2;
System.Console.WriteLine($"Price of Book 2: \"{book2.Price}\"");
System.Console.WriteLine("The new book 4 price is \"{0}\"", book4.Price);

// -----------------------------------------------------------
System.Console.WriteLine("");System.Console.WriteLine("");System.Console.WriteLine("");

int[] ScoreList = new int[100];
Employee[] EmpArray = new  Employee[10];

int[] ScoreList2 = {10, 20 , 30 , 40, 50};

Employee[] empArray2 = {new Employee(123),
    new Employee(234), new Employee(345)};




