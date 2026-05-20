using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace avaliaçao_2005.Models
{
    public class Funcionarios
    {
        public string Nome { get; set; }
        
        public double Salario { get; set; }

        public Funcionarios(string nome, double salario)
        {
            Nome = nome;
            Salario = salario;
        }

        public virtual double CalcularBonus()
        {
            return 0;
        }

        public virtual void MostrarDados()
        {
            Console.WriteLine($"Nome: {Nome}");
            Console.WriteLine($"Salário: {Salario}");
            Console.WriteLine($"Bônus: {CalcularBonus()}");
        }
    }
}