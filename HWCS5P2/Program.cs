using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HWCS5P2 {
    class Program {
        static void Main(string[] args) {
            string fullNameD, fullNameC;
            double sum, paySum;
            double percentD, percentC;

            Console.Write("Введите ФИО\n>>: ");
            fullNameD = Console.ReadLine();
            Console.Write("Введите сумму депозита\n>>: ");
            sum = Convert.ToDouble(Console.ReadLine());
            Console.Write("Введите процентную ставку\n>>: ");
            percentD = Convert.ToDouble(Console.ReadLine());
            Deposit dep = new Deposit(fullNameD, sum, percentD);

            Console.Write("Введите ФИО\n>>: ");
            fullNameC = Console.ReadLine();
            Console.Write("Введите сумму платежа\n>>: ");
            paySum = Convert.ToDouble(Console.ReadLine());
            Console.Write("Введите процентную ставку\n>>: ");
            percentC = Convert.ToDouble(Console.ReadLine());
            Credit cre = new Credit(fullNameC, paySum, percentC);

            Console.Write($"\tВклад\nФИО: {dep.FullName}\nСумма депозита: {dep.Sum}\nПроцентная ставка: {dep.Percent}\n\tКредит\nФИО: {cre.FullName}\nСумма платежа: {cre.PaySum}\nПроцентная ставка: {Credit.Percent}\n\n");
            dep++;
            Console.Write($"Прибавление процентной ставки к депозиту: {dep.Sum}\n");
            Console.Write($"Вычитание из депозита суммы платежа: {dep - cre}\n");

            Console.ReadKey();
        }
    }
}
