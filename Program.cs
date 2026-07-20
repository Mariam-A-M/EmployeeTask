using System;
namespace Task1
{
    internal class Program
    {
        static void Main(string[] args)
        {
          Employee  emp1 = new Employee();
            emp1.DisplayInfo();

            Employee emp2 = new Employee(" Ali",19, 5000);
            emp2.DisplayInfo();

            Employee emp3 = new Employee(" Emad", 15, 20000);
            emp3.DisplayInfo();

            Employee emp4 = new Employee( "Mohammed", 22, 11000);
            emp4.DisplayInfo();

            Console.WriteLine($"Salary befor raise: {emp4.Salary}");
            emp4.GiveRaise(1000);
            Console.WriteLine($"Salary After raise: {emp4.Salary}");
            
        }
        internal class Employee
        {
            private string name;
            private int age;
            private double salary;

            public string Name
            {
                get
                {
                    return name;
                }
                set
                {
                    if (!string.IsNullOrEmpty(value))
                    {
                        name = value;
                    }
                    else
                        Console.WriteLine(" Error : the Name is null");
                }
            }
            public int Age
            {
                get
                {
                    return age;
                }
                set
                {
                    if (value >= 18 && value <= 60)
                    {
                        age = value;
                    }
                    else
                        Console.WriteLine("Error: the Age invalid  ");
                }
            }
            public double Salary
            {
                get
                {
                    return salary;
                }
                set
                {
                    if (value > 0)
                    {
                        salary = value;
                    }
                    else
                        Console.WriteLine(" Error: the Salary must be greater than 0!");
                }
            }
            // default constructor
            public Employee()
            {
                Name = " Unknown";
                Age = 18;
                Salary = 0.1;
            }

            public Employee(string name, int age, double salary)
            {
                Name = name;
                Age = age;
                Salary = salary;
            }
            public void DisplayInfo()
            {
                Console.WriteLine($" Employee Info -- Name: {Name} , Age: {Age}, Salary: {Salary:C2} ");

            }
            public void GiveRaise(double amount)
            {
                if (amount > 0)
                {
                    salary += amount;
                    Console.WriteLine($" the Salary increased successfully by {amount} . New salary now = {salary}");
                }
                else
                    Console.WriteLine(" Error: Raised amount must be positive!");
            }
        }
    }
}
