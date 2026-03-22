using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarefa1
{
    class Program
    {
        static void Main(string[] args)
        {
            Empregado emp1 = new Empregado("Carlos", "Mendes", 30000);
            Empregado emp2 = new Empregado("Matos", "M", 30000);

            Console.WriteLine("Salario Anual Inicial:");

            Console.WriteLine($"{emp1.PrimeiroNome} {emp1.SobreNome} {emp1.CalcularSalarioAnual()}");

            Console.WriteLine($"{emp2.PrimeiroNome} {emp2.SobreNome} {emp2.CalcularSalarioAnual()}");

            Console.WriteLine("\nApos aumento de 10%:");
            Console.WriteLine($"{emp1.PrimeiroNome} {emp1.SobreNome} {emp1.CalcularSalarioAnual()}");

            Console.WriteLine($"{emp2.PrimeiroNome} {emp2.SobreNome} {emp2.CalcularSalarioAnual()}");
        }
    }
}
