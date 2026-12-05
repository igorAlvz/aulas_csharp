namespace Biblioteca.Excecoes
{
    public class ItemIndisponivelException : Exception
    {
        public ItemIndisponivelException(string mensagem) : base(mensagem) { }
    }
}
