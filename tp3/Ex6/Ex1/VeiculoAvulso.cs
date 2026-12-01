namespace Ex1
{
    public class VeiculoAvulso : Veiculo
    {
        public decimal VlrPHora { get; } 

        public VeiculoAvulso(string placa, string tipo, decimal vlrPHora, DateTime hrEntrada): base(placa, tipo, hrEntrada)
        {
            this.VlrPHora = vlrPHora;
           
        }

        public override decimal CalcularValorPago()
        {
            TimeSpan permanencia = DateTime.Now - HoraEntrada;
            int totPermanencia = Convert.ToInt32(permanencia.TotalMinutes);
            int totHoras = totPermanencia / 60;
            int totMin = totPermanencia % 60;
            int horasCobrada = 0;

            if(totMin != 0)
            {
                horasCobrada++;
            }

            horasCobrada += totHoras;

            return (decimal)horasCobrada * VlrPHora;
        }
    }
}
