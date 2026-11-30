namespace Ex1
{
    public class Revista : Item
    {
        public double MultaFixa {get;}
        public int Edicao {get;}

        public Revista(string titulo, int ano, int edicao, double multaFixa) :base(titulo,ano)
        {
            this.Edicao = edicao;
            this.MultaFixa = multaFixa;


            
        }

        public override double CalcularMulta()
        {
            if(DiasAtraso  <= 0)
            {
                return 0;
            }

            return MultaFixa;
        }
    }
}
