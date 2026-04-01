using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace прияткин
{
    namespace EmployeeApp
    {
        public class Employee
        {
            public string FullName;
            public double Salary;

            // Переименовали метод в ShowInfo()
            public void ShowInfo()
            {
                Console.WriteLine($"ФИО: {FullName}");
                Console.WriteLine($"Зарплата (месячная): {Salary:C}");
            }

            public double GetAnnualSalary()
            {
                return Salary * 12;
            }
        }

        class Program
        {
            static void Main(string[] args)
            {
                Employee employee = new Employee();
                employee.FullName = "Иванов";
                employee.Salary = 63500;

                Console.WriteLine("=== Информация о сотруднике ===");
                employee.ShowInfo(); // Изменили вызов метода

                double annualSalary = employee.GetAnnualSalary();
                Console.WriteLine($"Годовая зарплата: {annualSalary:C}");

                Console.ReadKey();
            }
        }
    }
}