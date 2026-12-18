using Model.Banks;

namespace Model.Employees
{
    /// <summary>
    /// Манагер.
    /// </summary>
    public class Manager : Employee
    {
        private string _name;
        private double _baseSalary;
        private IBankService _bankService;

        /// <summary>
        /// Получает или изменяет ФИО менеджера.
        /// </summary>
        public override string Name
        {
            get
            {
                return _name;
            }
            set
            {
                _name = RequireText(value, nameof(Name));
            }
        }

        /// <summary>
        /// Получает или изменяет месячный оклад менеджера.
        /// </summary>
        public override double BaseSalary
        {
            get 
            {
                return _baseSalary; 
            }
            set 
            { 
                _baseSalary = CheckSalary(value);
            }
        }

        /// <summary>
        /// Получает или меняет банк для выплаты зарплаты.
        /// </summary>
        public override IBankService BankService
        {
            get 
            {
                return _bankService;
            }
            set 
            {
                _bankService = CheckBank(value); 
            }
        }

        /// <summary>
        /// Создаёт менеджера с указанным окладом и банковским сервисом.
        /// </summary>
        /// <param name="name">ФИО сотрудника.</param>
        /// <param name="baseSalary">Месячный оклад до удержания комиссии.</param>
        /// <param name="bankService">Банк для расчёта выплаты.</param>
        public Manager(string name, double baseSalary, IBankService bankService)
        {
            _name = RequireText(name, nameof(name));
            _baseSalary = CheckSalary(baseSalary);
            _bankService = CheckBank(bankService);
        }

        /// <summary>
        /// Возвращает название должности.
        /// </summary>
        /// <returns>Строка «Менеджер».</returns>
        public override string GetInfo()
        {
            return "Менеджер";
        }
    }
}
