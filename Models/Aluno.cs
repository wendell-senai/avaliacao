using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace avaliaçao_2005.models
{
    public class Aluno : Pessoa
    {
        public double Nota { get; set; }

            public override void Apresentar()
        {
            Console.WriteLine("meu nome é " + Nome + " e minha idade é " + Idade + " e minha nota é " + Nota);
        }

    }
}