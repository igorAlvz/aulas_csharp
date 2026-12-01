namespace Ex1
{
    public class Portaria
    {
        public void AoRegistrarSaida(Veiculo veiculo)
        {
            Console.WriteLine($"Veículo {veiculo.Placa} Valor Pago R$ {veiculo.VlrPago:F2}");
        }
        public void Monitorar(Veiculo veiculo)
        {
            veiculo.SaidaRegistrada += AoRegistrarSaida;
        }
    }
}
