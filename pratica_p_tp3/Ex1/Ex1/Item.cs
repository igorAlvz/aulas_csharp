namespace Ex1
{
    public abstract class Item
    {
       public string Titulo {get;}
       public int Ano {get;}
       
       public int DiasAtraso {get;set;}

        public Item(string titulo, int ano)
        {
            this.Titulo = titulo;
            this.Ano = ano;
        }

        public abstract double CalcularMulta();
    }
}
