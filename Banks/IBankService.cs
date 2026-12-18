using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Banks
{
    /// <summary>
    /// Задаёт стратегию расчёта зарплаты с учётом комиссии банка.
    /// </summary>
    public interface IBankService
    {
        /// <summary>
        /// Получает название банка для отображения в списке сервисов.
        /// </summary>
        string Name { get; }

        /// <summary>
        /// Вычисляет сумму, которую получит сотрудник после удержания комиссии.
        /// </summary>
        /// <param name="baseSalary">Месячный оклад до удержания комиссии.</param>
        /// <returns>Сумма к перечислению на карту.</returns>
        double CalculateSalary(double baseSalary);
    }
}
