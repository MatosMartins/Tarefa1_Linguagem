using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarefa1
{
    class Empregado
    {
        public string PrimeiroNome { get; set; }
        public string SobreNome { get; set; }
        public double SalarioMensal { get; set; }

        public Empregado(string primeiroNome, string sobreNome, double salarioMensal)
        {
            PrimeiroNome = primeiroNome;
            SobreNome = sobreNome;

            salarioMensal = salarioMensal > 0 ? salarioMensal : 0;
        }

        public double CalcularSalarioAnual()
        {
            return SalarioMensal * 12;
        }
    }
}