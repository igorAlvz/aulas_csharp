using System;
using System.Collections.Generic;
using System.Text;

namespace Biblioteca.Modelos
{
    public struct PosicaoEstante
    {
        public int Andar {get;set;}
        public int Estante {get;set;}

        public PosicaoEstante(int andar, int estante)
        {
            this.Andar = andar;
            this.Estante = estante;

        }
    }
}
