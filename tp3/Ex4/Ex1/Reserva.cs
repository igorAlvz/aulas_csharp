namespace Ex1
{
    public class Reserva : IMonitoravel
    {
        public string Placa { get; }
        public string Tipo { get; }

        public string Vaga { get; }

        public DateTime HrReserva { get; }

        public Reserva(string placa, string tipo, DateTime hrReserva, string vaga)
        {
            this.Placa = placa;
            this.Tipo = tipo;
            this.HrReserva = hrReserva;
            this.Vaga = vaga;
        }
        public string ObterStatus()
        {
            string mensagem = $"Reserva Confirmada - Veículo {Placa} - Tipo {Tipo} - Vaga reservada: {Vaga} - Horário {HrReserva}";
            return mensagem;
        }
    }
}
