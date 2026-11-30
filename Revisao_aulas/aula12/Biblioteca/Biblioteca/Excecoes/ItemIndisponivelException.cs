using System;
using System.Collections.Generic;
using System.Text;

namespace Biblioteca.Excecoes
{
    public class ItemIndisponivelException : Exception
    {
        public ItemIndisponivelException(string mensagem) : base(mensagem)
        {
            
        }
    }
}
