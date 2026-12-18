using System;
using Model.Employees;

namespace Model.Decorators
{
    /// <summary>
    /// Дополняет информацию о сотруднике сведениями об учёной степени.
    /// </summary>
    public sealed class AcademicDegree : EmployeeDecorator
    {
        /// <summary>
        /// Получает область наук, в которой защищена диссертация.
        /// </summary>
        public string ScienceArea { get; }

        /// <summary>
        /// Получает тему диссертации.
        /// </summary>
        public string DissertationTitle { get; }

        /// <summary>
        /// Получает год защиты диссертации.
        /// </summary>
        public int Year { get; }

        /// <summary>
        /// Добавляет сотруднику учёную степень с обязательными сведениями о защите.
        /// </summary>
        /// <param name="employee">Сотрудник с имеющимися характеристиками.</param>
        /// <param name="scienceArea">Область наук.</param>
        /// <param name="dissertationTitle">Тема диссертации.</param>
        /// <param name="year">Год защиты.</param>
        public AcademicDegree(Employee employee, string scienceArea, string dissertationTitle, int year) : base(employee)
        {
            ScienceArea = RequireText(scienceArea, nameof(scienceArea));
            DissertationTitle = RequireText(dissertationTitle, nameof(dissertationTitle));
            Year = CheckYear(year);
        }

        /// <summary>
        /// Добавляет сведения об учёной степени к описанию сотрудника.
        /// </summary>
        /// <returns>Сведения о сотруднике, включая область наук, тему и год защиты.</returns>
        public override string GetInfo()
        {
            return $"{base.GetInfo()}\n = Учёная степень =\n Область наук: {ScienceArea}\n Тема диссертации: {DissertationTitle}\n Год защиты: {Year}";
        }
    }
}
