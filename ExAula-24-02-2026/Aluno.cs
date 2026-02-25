using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class Aluno
    {
        public string prontuário { get; set; }
        public string nome { get; set; }

        private DateTime dataNasc;
 
        public DateTime DataNasc
        {
            get
            {
                return dataNasc;
            }
            set
            {
                if (value > new DateTime(1930, 12, 31))
                    dataNasc = value;
            }
        }


    }
}
