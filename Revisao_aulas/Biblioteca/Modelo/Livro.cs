namespace Biblioteca.Modelo
{
    public class Livro : ItemAcervo
    {
        public string Autor { get; set; } = string.Empty;

        public void MostrarAutor()
        {
            Console.WriteLine($"{Titulo} foi escrito por {Autor}");
        }

        public Livro(string titulo, string autor) : base(titulo)
        {
            this.Autor = autor;
        }

        public override double CalcularMulta(int diasAtraso)
        {
            return diasAtraso * 3.00;
        }

        public override int PrazoEmprestimoDias()
        {
            return 3;
        }
    }
}
