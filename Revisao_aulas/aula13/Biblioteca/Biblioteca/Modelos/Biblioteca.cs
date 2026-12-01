namespace Biblioteca.Modelos
{
    public class Biblioteca
    {
        private Dictionary<string, ItemAcervo> acervo = new Dictionary<string, ItemAcervo>();
        
        public int Total
        {
            get { return acervo.Count; }
        }

        public void Cadastrar(string codigo, ItemAcervo itens )
        {
            acervo.Add(codigo, itens);
        }
    }
}
