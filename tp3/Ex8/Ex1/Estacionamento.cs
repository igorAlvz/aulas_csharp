namespace Ex1
{
    public class Estacionamento
    {
        private List<string> vagasOcupadas = new List<string>{};

        public void RegistrarEntrada(Veiculo veiculo, string vaga)
        {
            if (vagasOcupadas.Contains(vaga))
            {
                throw new VagaIndisponivelException($"A vaga {vaga} já está ocupada!");
            }

            vagasOcupadas.Add(vaga);
            Console.WriteLine($"Entrada Registrada: veículo {veiculo.Placa} na vaga {vaga}");
        }

    }
}
