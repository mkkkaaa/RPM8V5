using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp11
{
    public struct Employee
    {
        public string FullName { get; set; } /*ФИО сотрудника*/
        public string Gender { get; set; }   /*Пол сотрудника */
        public string Position { get; set; } /*Должность сотрудника*/
        public int Experience { get; set; }  /*Стаж работы сотрудника*/
        public decimal Salary { get; set; }  /*Оклад сотрудника*/

        // Переопределяем ToString для вывода в ListBox
        public override string ToString()
        {
            return $"{FullName} ({Gender}) - {Position}, стаж: {Experience} г., оклад: {Salary} руб.";
        }
    }
}