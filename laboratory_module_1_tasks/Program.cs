using System;
using System.Collections.Generic;

namespace EmployeeApp
{
    abstract class Employee
    {
        public string Name { get; set; }
        public string Id { get; set; }
        public string Position { get; set; }
        protected Employee(string name, string id, string position)
        {
            Name = name;
            Id = id;
            Position = position;
        }
        public abstract decimal CalculateSalary();
        public virtual void ShowInfo()
        {
            Console.WriteLine($"{Id} | {Name} | {Position} | Зарплата: {CalculateSalary()}");
        }
    }
    class Worker : Employee
    {
        public decimal HourRate { get; set; }
        public int Hours { get; set; }
        public Worker(string name, string id, string position, decimal hourRate, int hours)
            : base(name, id, position)
        {
            HourRate = hourRate;
            Hours = hours;
        }
        public override decimal CalculateSalary()
        {
            return HourRate * Hours;
        }
    }

    class Manager : Employee
    {
        public decimal BaseSalary { get; set; }
        public decimal Bonus { get; set; }

        public Manager(string name, string id, string position, decimal baseSalary, decimal bonus)
            : base(name, id, position)
        {
            BaseSalary = baseSalary;
            Bonus = bonus;
        }

        public override decimal CalculateSalary()
        {
            return BaseSalary + Bonus;
        }
    }

    class Program
    {
        static void Main()
        {
            List<Employee> employees = new List<Employee>
            {
                new Worker("Шынгыс Дархан", "E001", "Слесарь", 1500m, 100),
                new Worker("Пётр Кудрявцев", "E002", "Оператор", 1800m, 80),
                new Manager("Адил Заманбек", "M001", "Менеджер проекта", 600000m, 120000m)
            };
            Console.WriteLine("Список сотрудников:");
            foreach (var emp in employees)
            {
                emp.ShowInfo();
            }
            Console.ReadLine();
        }
    }
}