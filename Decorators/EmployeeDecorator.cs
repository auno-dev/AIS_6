using System;
using Model.Banks;
using Model.Employees;

namespace Model.Decorators
{
    /// <summary>
    /// Добавляет сотруднику характеристику и передаёт обращения к общим данным
    /// вложенному сотруднику.
    /// </summary>
    public abstract class EmployeeDecorator : Employee
    {
        /// <summary>
        /// Получает непосредственно вложенный объект. Им может быть другой декоратор.
        /// </summary>
        public Employee Employee { get; }

        /// <summary>
        /// Получает или изменяет ФИО вложенного сотрудника.
        /// </summary>
        public override string Name
        {
            get 
            { 
                return Employee.Name; 
            }
            set 
            {
                Employee.Name = value;
            }
        }

        /// <summary>
        /// Получает или изменяет оклад вложенного сотрудника.
        /// </summary>
        public override double BaseSalary
        {
            get 
            { 
                return Employee.BaseSalary;
            }
            set 
            { 
                Employee.BaseSalary = value;
            }
        }

        /// <summary>
        /// Получает или заменяет банковский сервис вложенного сотрудника.
        /// </summary>
        public override IBankService BankService
        {
            get
            {
                return Employee.BankService; 
            }
            set 
            {
                Employee.BankService = value; 
            }
        }

        /// <summary>
        /// Сохраняет ссылку на сотрудника и проверяет всю цепочку на повтор характеристики.
        /// </summary>
        /// <param name="employee">Сотрудник, которому добавляют характеристику.</param>
        /// <exception cref="ArgumentNullException">Сотрудник не указан.</exception>
        /// <exception cref="InvalidOperationException">Такая характеристика уже есть.</exception>
        protected EmployeeDecorator(Employee employee)
        {
            if (employee == null)
            {
                throw new ArgumentNullException(nameof(employee), "Укажите сотрудника.");
            }

            Employee current = employee;

            while (current is EmployeeDecorator decorator)
            {
                if (decorator.GetType() == this.GetType())
                {
                    throw new InvalidOperationException("У сотрудника уже есть такая характеристика.");
                }
                current = decorator.Employee;
            }
            Employee = employee;
        }

        /// <summary>
        /// Получает сведения, которые дополняет конкретный декоратор.
        /// </summary>
        /// <returns>Должность и характеристики вложенного сотрудника.</returns>
        public override string GetInfo()
        {
            return Employee.GetInfo();
        }

        /// <summary>
        /// Проходит через все вложенные декораторы до исходного сотрудника.
        /// </summary>
        /// <returns>Ссылка на первоначальный экземпляр класса должности.</returns>
        public override Employee GetOriginalEmployee()
        {
            return Employee.GetOriginalEmployee();
        }

        /// <summary>
        /// Проверяет год получения характеристики.
        /// </summary>
        /// <param name="year">Год получения сертификата, защиты диссертации и тд.</param>
        /// <returns>Проверенный год.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Год неположительный или будущий.</exception>
        protected static int CheckYear(int year)
        {
            if (year < 1 || year > DateTime.Now.Year)
            {
                throw new ArgumentOutOfRangeException(nameof(year),
                    "Введите год от 1 до текущего года включительно.");
            }

            return year;
        }
    }
}
