namespace Biblioteca.Modelo
{
    public class LogEmArquivo
    {
        private string _caminho;

        public LogEmArquivo(string caminho)
        {
            this._caminho = caminho;
        }

        public void Acompanhar(Acervo acervo)
        {
            acervo.ItemEmprestado += AoEmprestar;
        }

        private void AoEmprestar(object? sender, EmprestimoEventArgs e)
        {
            using (StreamWriter escritor = new StreamWriter(_caminho, append: true))
            {
                escritor.WriteLine($"{e.Leitor};{e.Titulo};{e.DataDevolucao:dd/MM/yyyy}");
            }
        }
    }
}
