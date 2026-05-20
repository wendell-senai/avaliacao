using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace avaliaçao_2005.Models
{
    public class Gerentes : Funcionarios
    {

         public Gerentes(string nome, double salario): base(nome, salario)
    {
    }

    public override double CalcularBonus()
    {
        return Salario * 0.20; 
    }
}
}