using Aula2;
using System.ComponentModel;

namespace Aula
{
    internal class Program
    {
        static void Main(string[] args)
        {   
            Aluno x = new Aluno();

            x.Nome = "Victor";
            x.Nota = 10;

            Console.WriteLine(x.Apresentar());
        }
    }  
}