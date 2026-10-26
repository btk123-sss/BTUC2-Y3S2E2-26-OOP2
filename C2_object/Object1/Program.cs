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

