using System;
using System.Collections.Generic;

using Model.Employees;
using Model.Decorators;
using Model.Banks;

namespace ConsoleApp
{
    internal class Program
    {
        private static List<Employee> employees = new List<Employee>();
        private static bool _isRunning = true;

        static void Main(string[] args)
        {
            while (_isRunning)
            {
                ClearScreen();

                Console.WriteLine("Выберите действие:\n" +
                    "1. Добавить сотрудника\n" +
                    "2. Заставить сотрудника поумнеть\n" +
                    "3. Заставить сотрудника выучить английский\n" +
                    "4. Показать всех сотрудников\n" +
                    "5. Изменить банковский сервис\n" +
                    "6. Выход");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ClearScreen();
                        AddEmployee();
                        break;
                    case "2":
                        ClearScreen();
                        AddAcademicDegree();
                        break;
                    case "3":
                        ClearScreen();
                        AddEnglishCertificate();
                        break;
                    case "4":
                        ClearScreen();
                        PrintEmployees();
                        break;
                    case "5":
                        ClearScreen();
                        ChangeBank();
                        break;
                    case "6":
                        _isRunning = false;
                        break;
                    default:
                        Console.WriteLine("Неизвестный пункт меню.");
                        break;
                }

                if (_isRunning)
                {
                    Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                    Console.ReadKey(true);
                }
            }
        }

        private static void ClearScreen()
        {
            Console.Clear();
            Console.SetCursorPosition(0, 0);
        }

        private static void AddEmployee()
        {
            Console.Write("Введите имя сотрудника: ");
            string name = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Имя не может быть пустым.");
                return;
            }

            ClearScreen();
            Console.Write("Введите месячную зарплату: ");

            if (!int.TryParse(Console.ReadLine(), out int salary) ||
                salary <= 0)
            {
                Console.WriteLine("Некорректная зарплата.");
                return;
            }

            ClearScreen();
            Console.WriteLine("Выберите должность:\n" +
                "1. Инженер\n" +
                "2. Научный сотрудник\n" +
                "3. Менеджер");

            string position = Console.ReadLine();

            ClearScreen();
            IBankService bank = SelectBank();

            if (bank == null)
                return;

            Employee employee;

            switch (position)
            {
                case "1":
                    employee = new Engineer(name, salary, bank);
                    break;
                case "2":
                    employee = new Scientist(name, salary, bank);
                    break;
                case "3":
                    employee = new Manager(name, salary, bank);
                    break;
                default:
                    Console.WriteLine("Неизвестная должность.");
                    return;
            }

            employees.Add(employee);

            ClearScreen();
            Console.WriteLine("Сотрудник успешно добавлен.");
        }

        private static int ShowEmployeeSelection()
        {
            if (employees.Count == 0)
            {
                Console.WriteLine("Список сотрудников пуст.");
                return -1;
            }

            Console.WriteLine("Выберите сотрудника:");

            for (int i = 0; i < employees.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {employees[i].Name}");
            }

            if (!int.TryParse(Console.ReadLine(), out int index) ||
                index < 1 || index > employees.Count)
            {
                ClearScreen();
                Console.WriteLine("Некорректный номер сотрудника.");
                return -1;
            }

            return index - 1;
        }

        private static void AddAcademicDegree()
        {
            int index = ShowEmployeeSelection();

            if (index == -1)
                return;

            ClearScreen();
            Console.Write("Введите область наук: ");
            string scienceArea = Console.ReadLine();

            ClearScreen();
            Console.Write("Введите тему диссертации: ");
            string dissertationTitle = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(scienceArea) ||
                string.IsNullOrWhiteSpace(dissertationTitle))
            {
                Console.WriteLine("Поля не могут быть пустыми.");
                return;
            }

            ClearScreen();
            Console.Write("Введите год защиты: ");

            if (!int.TryParse(Console.ReadLine(), out int year) ||
                year <= 0 || year > DateTime.Now.Year)
            {
                Console.WriteLine("Некорректный год защиты.");
                return;
            }

            employees[index] = new AcademicDegree(
                employees[index],
                scienceArea,
                dissertationTitle,
                year);

            ClearScreen();
            Console.WriteLine("Учёная степень успешно добавлена.");
        }

        private static void AddEnglishCertificate()
        {
            int index = ShowEmployeeSelection();

            if (index == -1)
                return;

            ClearScreen();
            Console.Write("Введите название сертификата: ");
            string examinationTitle = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(examinationTitle))
            {
                Console.WriteLine("Название не может быть пустым.");
                return;
            }

            ClearScreen();
            Console.Write("Введите год получения сертификата: ");

            if (!int.TryParse(Console.ReadLine(), out int yearOfCertificate) ||
                yearOfCertificate <= 0 ||
                yearOfCertificate > DateTime.Now.Year)
            {
                Console.WriteLine("Некорректный год получения.");
                return;
            }

            employees[index] = new IntermediateEnglishCertificate(
                employees[index],
                examinationTitle,
                yearOfCertificate);

            ClearScreen();
            Console.WriteLine("Сертификат успешно добавлен.");
        }

        private static IBankService SelectBank()
        {
            Console.WriteLine("Выберите банковский сервис:\n" +
                "1. Сбербанк (комиссия 1%)\n" +
                "2. Газпромбанк (комиссия 1,5%)");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    return new Sberbank();

                case "2":
                    return new Gazprombank();

                default:
                    Console.WriteLine("Неизвестный банковский сервис.");
                    return null;
            }
        }

        private static void ChangeBank()
        {
            int index = ShowEmployeeSelection();

            if (index == -1)
                return;

            ClearScreen();
            Console.WriteLine(
                $"Текущий банк: {employees[index].BankService.Name}");

            IBankService bank = SelectBank();

            if (bank == null)
                return;

            employees[index].BankService = bank;

            ClearScreen();
            Console.WriteLine(
                $"Банковский сервис изменён на {bank.Name}.");
        }

        public static void PrintEmployees()
        {
            ClearScreen();

            if (employees.Count == 0)
            {
                Console.WriteLine("Список сотрудников пуст.");
                return;
            }

            Console.WriteLine("Список сотрудников:\n");

            foreach (var emp in employees)
            {
                Console.WriteLine("------------------------------");
                Console.WriteLine($"Имя: {emp.Name}");
                Console.WriteLine(emp.GetInfo());
                Console.WriteLine($"Зарплата: {emp.BaseSalary} руб.");
                Console.WriteLine($"Банк: {emp.BankService.Name}");
                Console.WriteLine(
                    $"Зарплата за вычетом комиссии: {emp.BankService.CalculateSalary(emp.BaseSalary):F2} руб.");
            }
            Console.WriteLine("------------------------------");
        }
    }
}