using Model.Banks;

namespace Model.Employees
{
    /// <summary>
    /// Инженер.
    /// </summary>
    public class Engineer : Employee
    {
        private string _name;
        private double _baseSalary;
        private IBankService _bankService;

        /// <summary>
        /// Получает или изменяет ФИО инженера.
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
        /// Получает или изменяет месячный оклад инженера.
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
        /// Создаёт инженера с указанным окладом и банковским сервисом.
        /// </summary>
        /// <param name="name">ФИО сотрудника.</param>
        /// <param name="baseSalary">Месячный оклад до удержания комиссии.</param>
        /// <param name="bankService">Банк для расчёта выплаты.</param>
        public Engineer(string name, double baseSalary, IBankService bankService)
        {
            _name = RequireText(name, nameof(name));
            _baseSalary = CheckSalary(baseSalary);
            _bankService = CheckBank(bankService);
        }

        /// <summary>
        /// Возвращает название должности.
        /// </summary>
        /// <returns>Строка «Инженер».</returns>
        public override string GetInfo()
        {
            return "ENGINEEER!!";
        }
    }
}
