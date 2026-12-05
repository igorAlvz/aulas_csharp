using Biblioteca.Excecoes;
using System.Text.Json.Serialization;

namespace Biblioteca.Modelo
{
    [JsonDerivedType(typeof(Livro), "livro")]
    [JsonDerivedType(typeof(Revista), "revista")]
    public abstract class ItemAcervo : IRelatavel
    {
        
        private int ano;

        public int Ano
        {
            get { return ano; }

            set
            {
                if (value > 0)
                {
                    this.ano = value;
                }
            }
        }

        public string Titulo { get; }

        public bool Disponivel { get; private set; } = true;
        
        public event Action<ItemAcervo>? Devolvido;

        public string Descrever()
        {
            return $"{Titulo} ({Ano})";
        }

        public ItemAcervo(string titulo)
        {
            this.Titulo = titulo;
        }

        public virtual double CalcularMulta(int diasAtraso)
        {
            return diasAtraso * 1.00;
        }

        public abstract int PrazoEmprestimoDias();

        public string GerarResumo()
        {
            return $"{Titulo}: Prazo de {PrazoEmprestimoDias()} dias";
        }

        public void Emprestar()
        {
            if (!Disponivel)
            {
                throw new ItemIndisponivelException($"{Titulo} já emprestado");
            }

            Disponivel = false;
        }

        public void RegistrarDevolucao()
        {
            Disponivel = true;
            Devolvido?.Invoke(this);
        }
    }
}

