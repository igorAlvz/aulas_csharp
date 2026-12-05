namespace Biblioteca.Modelo
{
    public class SalaDeEstudo : IRelatavel
    {

        public int Numero { get; }
        public int Capacidade { get; }

        public SalaDeEstudo(int numero, int capacidade)
        {
            this.Numero = numero;
            this.Capacidade = capacidade;
        }

        public string GerarResumo()
        {
            return $"Sala {Numero}: até {Capacidade} pessoas";
        }
    }
}
