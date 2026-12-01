
using Ex1;
using System.Runtime.CompilerServices;

VeiculoAvulso vA1 = new VeiculoAvulso ("ABC2D20", "Carro", 3.50m, new DateTime(2026, 11,30,08,30,00));
VeiculoAvulso vA2 = new VeiculoAvulso("BCD2F22", "Moto", 2.20m, new DateTime(2026, 11, 30, 07, 30, 00));
VeiculoMensalista vM1 = new VeiculoMensalista("JDK9D11", "Carro", 150.50m, new DateTime(2026, 11, 30, 07, 30, 00));

//Console.WriteLine($"Valor cobrado para o veículo {vA1.Placa} R$ {vA1.CalcularValorPago():F2}");
//Console.WriteLine($"Valor cobrado para o veículo {vA2.Placa} R$ {vA2.CalcularValorPago():F2}");
//Console.WriteLine($"Valor cobrado para o veículo Mensalista {vM1.Placa} R$ {vM1.CalcularValorPago():F2}");

List<Veiculo> veiculos = new List<Veiculo> {};
veiculos.Add(vA1);
veiculos.Add(vA2);
veiculos.Add(vM1);
veiculos.Add(new VeiculoMensalista("TDK9G21", "Moto", 55.50m, new DateTime(2026, 11, 30, 07, 30, 00)));
veiculos.Add(new VeiculoAvulso("MOG8C44", "Carro", 3.50m, new DateTime(2026, 11, 30, 07, 30, 00)));

decimal receita = 0;

//foreach(Veiculo veiculo in veiculos)
//{
//    receita += veiculo.CalcularValorPago();
//}

//Console.WriteLine($"Receita: R$ {receita:F2}");


//static void ehMonitoravel(object obj)
//{
//    if(obj is IMonitoravel)
//    {
//        IMonitoravel monitoravel = obj as IMonitoravel;
//        Console.WriteLine($"O Objeto é do tipo IMonitoravel");
//        Console.WriteLine(monitoravel.ObterStatus());
//    }
//    else
//    {
//        Console.WriteLine($"O Objeto não é do tipo IMonitoravel");
//    }
//}

//Reserva reserva1 = new Reserva("ALB2F33", "Carro", new DateTime(2026, 11, 30, 15, 00, 00), "Vaga A1");

//ehMonitoravel(vA1);
//ehMonitoravel(vM1);
//ehMonitoravel(reserva1);
//ehMonitoravel("KKKKKKKK");

//veiculos.Sort((a,b) => b.CalcularValorPago().CompareTo(a.CalcularValorPago()));

//foreach(Veiculo v in veiculos)
//{
//    Console.WriteLine(v.ObterStatus());
//    Console.WriteLine(v.CalcularValorPago());
//}

//Veiculo? vlrAcima = veiculos.Find((valor) => valor.CalcularValorPago() > 15);

//if(vlrAcima == null)
//{
//    Console.WriteLine("Nenhum valor acima de R$ 15,00 foi encontrado");
//}
//else
//{
//    Console.WriteLine(vlrAcima.ObterStatus());
//    Console.WriteLine(vlrAcima.CalcularValorPago());
//}


//Portaria portaria = new Portaria();
//portaria.Monitorar(vA1);
//portaria.Monitorar(vM1);



//vA1.RegistrarSaida();
//vM1.RegistrarSaida();

Func<Veiculo,bool> vAvulsoAcima = v =>v is VeiculoAvulso &&  v.CalcularValorPago() > 20  ;


//List<Veiculo> FiltrarVeiculos(List<Veiculo> veiculos, Func<Veiculo, bool> criterio)
//{
//    List<Veiculo> vFiltrados = new List<Veiculo>{};

//    foreach(Veiculo veiculo in veiculos)
//    {
//        if (criterio(veiculo))
//        {
//            vFiltrados.Add(veiculo);
//        }

//    }
//    return vFiltrados;
//}

//List<Veiculo> veiculosFiltrados = FiltrarVeiculos(veiculos,vAvulsoAcima);

//foreach(Veiculo v in veiculosFiltrados)
//{
//    Console.WriteLine(v.ObterStatus());
//}


//Action<string> log = mensagem => Console.WriteLine($"[LOG] {mensagem}");
//log($"Contagem de Veículos Filtrados: {veiculosFiltrados.Count}");
//veiculos.Sort((a,b) => b.CalcularValorPago().CompareTo(a.CalcularValorPago()));
//log($"Lista ordenada do maior para o menor");
//Portaria portaria1 = new Portaria(log);
//portaria1.Monitorar(vA1);
//portaria1.Monitorar(vM1);

//vA1.RegistrarSaida();
//vM1.RegistrarSaida();

//Estacionamento est = new Estacionamento();

//try
//{
//    est.RegistrarEntrada(vA1, "Vaga A1");
//    est.RegistrarEntrada(vA2, "Vaga A2");
//    est.RegistrarEntrada(vM1, "Vaga A1");
//}
//catch (VagaIndisponivelException ex)
//{
//    Console.WriteLine($"Erro: {ex.Message}");
//}
//finally
//{
//    Console.WriteLine("Registro de vagas concluído");
//}

//static bool TentarConverterMinutos(string texto, out int minutos)
//{
//    return int.TryParse(texto, out minutos);
//}

//string[] testesConversao = {"12", "onze",""};

//foreach(string teste in testesConversao)
//{
//    if (TentarConverterMinutos(teste,out int minutos))
//    {
//        Console.WriteLine($"Para {teste}: Conversão realizada com sucesso! {minutos} minutos ");
//    }
//    else
//    {
//       Console.WriteLine($"Para {teste}: Falha na conversão! (valor inválido)");

//    } 
//    }

//bool[,] vagasPorAndar =
//{
//    {true,false,true }, // primeiro andar
//    {false,true, false}, // segundo andar
//    {false, false, false } // terceiro andar
//};

//static void ContarVagasOcupadas(bool[,] vagasPorAndar)
//{
//    int totalVagasGeral = 0;

//    for (int andar = 0; andar < vagasPorAndar.GetLength(0); andar++)
//    {
//        int ocupadasAndar = 0;

//        for (int vaga = 0; vaga < vagasPorAndar.GetLength(1); vaga++)
//        {
//            if (vagasPorAndar[andar, vaga])
//            {
//                ocupadasAndar++;
//                totalVagasGeral++;
//            }
//        }

//        Console.WriteLine($"Vagas ocupadas no {andar + 1} andar: {ocupadasAndar}");
//    }

//    Console.WriteLine($"Total de vagas ocupadas: {totalVagasGeral}");
//}

//ContarVagasOcupadas(vagasPorAndar);

PosicaoVaga vaga = new PosicaoVaga();

vaga.Andar = 2;
vaga.NumeroDeVaga = 15;

Console.WriteLine($"Andar: {vaga.Andar}");
Console.WriteLine($"Número da vaga: {vaga.NumeroDeVaga}");