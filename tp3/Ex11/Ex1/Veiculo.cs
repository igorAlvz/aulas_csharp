namespace Ex1
{
    public abstract class Veiculo : IMonitoravel
    {
        public string Placa;
        public string Tipo;
        public DateTime HoraEntrada;
        public DateTime RegistroTickect;

        private decimal vlrPago;
        public decimal VlrPago
        {
            get { return vlrPago; }
            set
            {
                if(value >= 0)
                {
                    vlrPago = value;
                }
            }
        }

        public Veiculo(string placa, string tipo, DateTime hrEntrada)
        {
            this.Placa = placa;
            this.Tipo = tipo;
            this.HoraEntrada = hrEntrada;
            
        }

        public abstract decimal CalcularValorPago();

        public string ObterStatus()
        {
            string mensagem = $"Veículo: {Placa} - Tipo {Tipo} - Hora entrada: {HoraEntrada}";
            return mensagem;
        }

        public event Action<Veiculo>? SaidaRegistrada;

        public void RegistrarSaida()
        {
            VlrPago = CalcularValorPago();
            SaidaRegistrada?.Invoke(this);
        }
    }
}
