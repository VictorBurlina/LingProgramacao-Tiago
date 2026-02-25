using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class livro
    {
        public int isbn { get; set; }
        public string titulo { get; set; }

        private int ano;
        private bool disponivel;
        
        public int Ano
        {
            get
            {
                return ano;
            }
            set
            {
                if(value <= DateTime.Now.Year)
                {
                    ano = value;
                }        
            }
        }
        public bool locado
        {
            get
            {
                return disponivel;
            }
            set
            {
                if(disponivel != true)
                    disponivel = true;
            }
        }

        public bool devolver
        {
            get
            {
                return disponivel;
            }
            set
            {
                if(disponivel != false)
                    disponivel = false;
            }
        }
    }
}
