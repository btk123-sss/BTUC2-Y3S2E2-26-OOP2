
namespace Object2;

public class Program1
{
static void Main()
{

    // int[] ScoreList = new int[100];
    // Employee[] EmpArray = new  Employee[10];

    // int[] ScoreList2 = {10, 20 , 30 , 40, 50};

// // ============================== Icomparable Interface ===========

    Employee[] empArray2 = {new Employee(123),  new Employee(234), new Employee(345)};
    Array.Sort(empArray2);

    Employee[] empArray = new Employee[5];
    int x;
    for (x = 0; x < empArray.Length; ++x) empArray[x] = new Employee();
    empArray[0].IdNumber = 333;
    empArray[1].IdNumber = 444;
    empArray[2].IdNumber = 555;
    empArray[3].IdNumber = 111;
    empArray[4].IdNumber = 222;
    Array.Sort(empArray);
    System.Console.WriteLine("Sorted employees:");
    for (x = 0; x < empArray.Length; ++x)
        System.Console.WriteLine("Employee #{0}: {1}", x,
        empArray[x].IdNumber);

    Employee unknown = new Employee();
    unknown.IdNumber = 222;

    x = Array.BinarySearch(empArray, unknown);
    Console.WriteLine("Employee #{0} was found at position {1}",
    unknown.IdNumber, x);

// // ============================== Destructor ===========

    dosomething();
    dosomething();
    // GC.Collect();
    // GC.WaitForPendingFinalizers();
    // GC.Collect();
}

static void dosomething()
{
        Employer Boss1 = new Employer(101);
        Employer Boss2 = new Employer(202);
        System.Console.WriteLine($"Employer 1 : {Boss1.IdNumber}");
        System.Console.WriteLine($"Employer 2 : {Boss2.IdNumber}");  
}

}