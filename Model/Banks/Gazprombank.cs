using System;

namespace Model.Banks
{
    /// <summary>
    /// Рассчитывает выплаты через сервис Газпромбанка с комиссией 1,5 %.
    /// </summary>
    public class Gazprombank : IBankService
    {
        private const double CommissionRate = 0.015;

        /// <summary>
        /// Получает название банка.
        /// </summary>
        public string Name
        {
            get { return "Газпромбанк"; }
        }

        /// <summary>
        /// Удерживает комиссию Газпромбанка в размере 1,5 % от оклада.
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
