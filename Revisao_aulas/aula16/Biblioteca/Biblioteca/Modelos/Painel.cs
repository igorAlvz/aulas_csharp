namespace Biblioteca.Modelos
{
    public class Painel
    {

        public void Acompanhar(Acervo acervo)
        {
            acervo.ItemEmprestado += AoEmprestar;
        }

        private void AoEmprestar(object? sender, EmprestimoEventArgs e)
        {
            Console.WriteLine($"[Painel] {e.Leitor} levou {e.Titulo} Devolução {e.DataDevolucao} ");
        }
    }
}
