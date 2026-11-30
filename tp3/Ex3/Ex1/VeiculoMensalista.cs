namespace Ex1
{
    public class VeiculoMensalista : Veiculo
    {
        public decimal VlrFixo { get; }

        public VeiculoMensalista(string placa, string tipo,decimal vlrFixo, DateTime hrEntrada) : base(placa,tipo,hrEntrada)
        {
            this.VlrFixo = vlrFixo;
        }

        public override decimal CalcularValorPago()
        {
            return VlrFixo;
        }
    }
}
