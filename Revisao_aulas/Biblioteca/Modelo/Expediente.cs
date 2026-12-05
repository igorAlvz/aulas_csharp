namespace Biblioteca.Modelo
{
    public class Expediente : IDisposable
    {

        public Expediente()
        {
            Console.WriteLine("[abriu] Balcão aberto");
        }
        public void Dispose()
        {
            Console.WriteLine("[fechou] Balcão fechado");
        }
    }
}
