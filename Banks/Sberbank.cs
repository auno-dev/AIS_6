using System;

namespace Model.Banks
{
    /// <summary>
    /// Рассчитывает выплаты через сервис Сбербанка с комиссией 1 %.
    /// </summary>
    public class Sberbank : IBankService
    {
        private const double CommissionRate = 0.01;

        /// <summary>
        /// Получает название банка.
        /// </summary>
        public string Name
        {
            get { return "Сбербанк"; }
        }

        /// <summary>
        /// Удерживает комиссию Сбербанка в размере 1 % от оклада.
        /// </summary>
        /// <param name="baseSalary">Месячный оклад до удержания комиссии.</param>
        /// <returns>Сумма к перечислению на карту.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Оклад отрицательный или не является конечным числом.</exception>
        public double CalculateSalary(double baseSalary)
        {
            if (double.IsNaN(baseSalary) || double.IsInfinity(baseSalary) || baseSalary < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(baseSalary),
                    "Оклад должен быть конечным неотрицательным числом.");
            }

            double commission = baseSalary * CommissionRate;
            return baseSalary - commission;
        }
    }
}
