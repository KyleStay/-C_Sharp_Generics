using System;
using System.Collections.Generic;

namespace CollectIt
{
    class Program
    {
        static void Main(string[] args)
        {
            #region Array
                var employees = new Employee[]
                {
                    new Employee { Name = "Scott"},
                    new Employee { Name = "Alex"}
                };

                foreach (var employee in employees)
                {
                    System.Console.WriteLine(employee.Name);
                }
            #endregion

            #region List
                var employeesList = new List<Employee>
                {
                    new Employee { Name = "Scott"},
                    new Employee { Name = "Alex"}
                };

                foreach (var employee in employeesList)
                {
                    System.Console.WriteLine(employee.Name);
                }

                var numbers = new List<int>();
                var capacity = -1;
                while (true)
                {
                    if (numbers.Capacity != capacity)
                    {
                        capacity = numbers.Capacity;
                        System.Console.WriteLine(capacity);
                    }

                    numbers.Add(1);
                }
            #endregion
        }
    }
}
