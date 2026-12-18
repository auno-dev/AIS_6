using System;
using Model.Employees;

namespace Model.Decorators
{
    /// <summary>
    /// Дополняет сведения о сотруднике знанием английского языка на уровне Intermediate.
    /// </summary>
    public sealed class IntermediateEnglishCertificate : EmployeeDecorator
    {
        /// <summary>
        /// Получает название подтверждающего сертификата.
        /// </summary>
        public string CertTitle { get; }

        /// <summary>
        /// Получает год выдачи сертификата.
        /// </summary>
        public int YearOfCertificate { get; }

        /// <summary>
        /// Добавляет сотруднику знание английского языка с обязательным сертификатом.
        /// </summary>
        /// <param name="employee">Сотрудник с имеющимися характеристиками.</param>
        /// <param name="examinationTitle">Название сертификата.</param>
        /// <param name="yearOfCertificate">Год выдачи сертификата.</param>
        public IntermediateEnglishCertificate(Employee employee, string examinationTitle,
            int yearOfCertificate) : base(employee)
        {
            CertTitle = RequireText(examinationTitle, nameof(examinationTitle));
            YearOfCertificate = CheckYear(yearOfCertificate);
        }

        /// <summary>
        /// Добавляет уровень английского языка и данные сертификата к описанию сотрудника.
        /// </summary>
        /// <returns>Сведения о сотруднике, включая сертификат и год его выдачи.</returns>
        public override string GetInfo()
        {
            return $"{base.GetInfo()}\n = Навык владения английским =\n Уровень английского: Intermediate\n Сертификат: {CertTitle}\n Год получения: {YearOfCertificate} ";
        }
    }
}
