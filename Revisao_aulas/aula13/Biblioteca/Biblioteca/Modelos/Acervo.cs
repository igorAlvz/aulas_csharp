namespace Biblioteca.Modelos
{
    public class Acervo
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

        public void Emprestar(string codigo, string leitor, DateTime dataEmprestimo)
        {
            if(!acervo.TryGetValue(codigo, out ItemAcervo? item))
            {
                Console.WriteLine("O código não existe");
                return;
            }
            item.Emprestar();
            DateTime dataDevolucao = dataEmprestimo.AddDays(item.PrazoEmprestimoDias());
            Console.WriteLine($"O {leitor} levou o {item.Titulo} Devolução: {dataDevolucao:dd/MM/yyyy}");
        }

        public List<ItemAcervo> Disponiveis()
        {
            List<ItemAcervo> resultado = new List<ItemAcervo>();
            foreach(ItemAcervo item in acervo.Values)
            {
                if (item.Disponivel)
                {
                    resultado.Add(item);
                }
            }

            return resultado;
        }


    }
}
