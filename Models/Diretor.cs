using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace avaliaçao_2005.models
{
    public class Diretor : Professor
    {

            public override void Apresentar()
        {
            Console.WriteLine("meu nome é " + Nome + " sou diretor " + "e meu salario é " + Salario);
        }
    }
}