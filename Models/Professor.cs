using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace avaliaçao_2005.models
{
    public class Professor : Pessoa
    {
        public decimal Salario { get; set; }

            public override void Apresentar()
        {
            Console.WriteLine("meu nome é " + Nome + " sou professor " + "e meu salario é " + Salario);
        }
    }
}