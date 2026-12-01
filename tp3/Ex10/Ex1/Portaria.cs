namespace Ex1
{
    public class Portaria
    {
        private Action<string>  _log;

        public Portaria(Action<string> log )
        {
            this._log = log;
        }
        public void AoRegistrarSaida(Veiculo veiculo)
        {
            _log($"Veículo {veiculo.Placa} Valor Pago R$ {veiculo.VlrPago:F2}");
        }
        public void Monitorar(Veiculo veiculo)
        {
            veiculo.SaidaRegistrada += AoRegistrarSaida;
        }
    }
}
