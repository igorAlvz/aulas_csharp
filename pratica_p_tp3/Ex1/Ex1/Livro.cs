using System;
using System.Collections.Generic;
using System.Text;

namespace Ex1
{
    public class Livro : Item
    {
        public string Autor {get;}
        public double MultaPorDia{get;}
        

        public Livro(string titulo, int ano, string autor, double multaPorDia) :base(titulo,ano)
        {
            this.Autor = autor;
            this.MultaPorDia = multaPorDia;
        }

        public override double CalcularMulta()
        {
            if(DiasAtraso <= 0)
            {
                return 0;
            }

          return DiasAtraso * MultaPorDia;
        }

    }
}
