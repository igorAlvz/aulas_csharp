using System.Text.Json;

namespace Biblioteca.Modelo
{
    public class Acervo
    {

        private Dictionary<string, ItemAcervo> acervo = new Dictionary<string, ItemAcervo>();

        public event EventHandler<EmprestimoEventArgs>? ItemEmprestado;

        public int Total
        {
            get { return acervo.Count; }
        }

        public void Cadastrar(string codigo, ItemAcervo item)
        {
            acervo.Add(codigo, item);
        }

        public void Emprestar(string codigo, string leitor, DateTime dataEmprestimo)
        {
            if (!acervo.TryGetValue(codigo, out ItemAcervo? item))
            {
                Console.WriteLine("O código não existe");
                return;
            }

            item.Emprestar();
            DateTime dataDevolucao = dataEmprestimo.AddDays(item.PrazoEmprestimoDias());
            ItemEmprestado?.Invoke(this, new EmprestimoEventArgs(item.Titulo, leitor, dataDevolucao));
        }

        public List<ItemAcervo> Disponiveis()
        {
            List<ItemAcervo> resultado = new List<ItemAcervo>();
            foreach (ItemAcervo item in acervo.Values)
            {
                if (item.Disponivel)
                {
                    resultado.Add(item);
                }
            }
            return resultado;
        }

        public Dictionary<string, List<ItemAcervo>> AgruparPorTipo()
        {
            Dictionary<string, List<ItemAcervo>> grupos = new Dictionary<string, List<ItemAcervo>>();

            foreach (ItemAcervo item in acervo.Values)
            {
                string tipo = item.GetType().Name;

                if (!grupos.ContainsKey(tipo))
                {
                    grupos[tipo]  = new List<ItemAcervo>();
                }

                grupos[tipo].Add(item);
            }
            return grupos;
        }

        public void Salvar(string caminho)
        {
            using (FileStream arquivo = File.Create(caminho))
            {
                JsonSerializer.Serialize
                    (arquivo, acervo, new JsonSerializerOptions { WriteIndented = true });
            }
        }

        public void Carregar(string caminho)
        {
            using(FileStream arquivo = File.OpenRead(caminho))
            {
               Dictionary<string, ItemAcervo>? lido =
                    JsonSerializer.Deserialize<Dictionary<string,ItemAcervo>>(arquivo);

                if(lido != null)
                {
                    acervo = lido;
                }
            }
        }

        public void Listar()
        {
            foreach (KeyValuePair<string, ItemAcervo> par in acervo)
            {
                Console.WriteLine($"{par.Key}: {par.Value.Titulo} ({par.Value.GetType().Name})");
            }
        }

        
    }
}
