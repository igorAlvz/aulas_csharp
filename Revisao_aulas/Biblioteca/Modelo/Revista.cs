namespace Biblioteca.Modelo
{
    public class Revista : ItemAcervo
    {
        public int Edicao { get; }

        public Revista(string titulo, int edicao) : base(titulo)
        {
            Edicao = edicao;
        }

        public override double CalcularMulta(int diasAtraso)
        {
            return diasAtraso * 2.00;
        }

        public override int PrazoEmprestimoDias()
        {
            return 4;
        }
    }
}
