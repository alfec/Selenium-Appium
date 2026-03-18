using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POCMBAppium.metodos
{
    class Metodos
    {
        public int GeradorCpf()
        {
            var numeroAleatorio = new Random();
            int soma = 0, resto = 0;
            int[] multiplicador = new int[10] { 11, 10, 9, 8, 7, 6, 5, 4, 3, 2 };
            int cpf;

            cpf = numeroAleatorio.Next(0, 999999999);

            Console.WriteLine(cpf);


            return cpf;
        }

    }
}
