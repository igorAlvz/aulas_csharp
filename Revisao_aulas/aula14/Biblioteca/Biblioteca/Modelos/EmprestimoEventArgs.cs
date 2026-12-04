namespace Biblioteca.Modelos
{
    public class EmprestimoEventArgs : EventArgs
    {
        public string Titulo { get; }
        public string Leitor { get; }
        public DateTime DataDevolucao { get; }

        public EmprestimoEventArgs(string titulo, string leitor, DateTime dataDevolucao)
        {
            this.Titulo = titulo;
            this.Leitor = leitor;
            this.DataDevolucao = dataDevolucao;
        }
    }
}
