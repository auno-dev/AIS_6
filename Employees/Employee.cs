using System;
using Model.Banks;

namespace Model.Employees
{
    /// <summary>
    /// Определяет общие свойства и действия сотрудника любой должности.
    /// </summary>
    public abstract class Employee
    {
        /// <summary>
        /// Получает или изменяет ФИО сотрудника.
        /// </summary>
        public abstract string Name { get; set; }

        /// <summary>
        /// Получает или изменяет месячный оклад до удержания комиссии банка.
        /// </summary>
        public abstract double BaseSalary { get; set; }

        /// <summary>
        /// Получает или заменяет банковский сервис для расчёта выплаты.
        /// </summary>
        public abstract IBankService BankService { get; set; }

        /// <summary>
        /// Вычисляет выплату через текущий банковский сервис.
        /// </summary>
        /// <returns>Сумма после удержания комиссии. Исходный оклад сохраняется.</returns>
        public double CalculateSalary()
        {
            return BankService.CalculateSalary(BaseSalary);
        }

        /// <summary>
        /// Собирает сведения о должности и добавленных характеристиках.
        /// </summary>
        /// <returns>Название должности со всеми дополнительными сведениями.</returns>
        public abstract string GetInfo();

        /// <summary>
        /// Возвращает исходный объект сотрудника для доступа к возможностям его должности.
        /// </summary>
        /// <returns>Сам сотрудник, если у него нет декораторов.</returns>
        public virtual Employee GetOriginalEmployee()
        {
            return this;
        }

        /// <summary>
        /// Проверяет допустимость месячного оклада.
        /// </summary>
        /// <param name="baseSalary">Оклад до удержания комиссии.</param>
        /// <returns>Проверенный оклад.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Оклад отрицательный или не является конечным числом.</exception>
        protected static double CheckSalary(double baseSalary)
        {
            if (double.IsNaN(baseSalary) || double.IsInfinity(baseSalary) || baseSalary < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(baseSalary),
                    "Must be a non-negative finite number.");
            }

            return baseSalary;
        }

        /// <summary>
        /// Проверяет, что для сотрудника выбран банковский сервис.
        /// </summary>
        /// <param name="bankService">Выбранный сервис.</param>
        /// <returns>Банковский сервис сотрудника.</returns>
        /// <exception cref="ArgumentNullException">Банк не указан.</exception>
        protected static IBankService CheckBank(IBankService bankService)
        {
            if (bankService == null)
            {
                throw new ArgumentNullException(nameof(bankService), "Выберите банк.");
            }

            return bankService;
        }

        /// <summary>
        /// Проверяет обязательное текстовое поле и убирает пробелы по краям.
        /// </summary>
        /// <param name="value">Значение поля.</param>
        /// <param name="parameterName">Имя проверяемого параметра.</param>
        /// <returns>Текст без начальных и конечных пробелов.</returns>
        /// <exception cref="ArgumentException">Поле пустое или содержит только пробелы.</exception>
        protected static string RequireText(string value, string parameterName)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Заполните обязательное поле.", parameterName);
            }

            return value.Trim();
        }
    }
}
