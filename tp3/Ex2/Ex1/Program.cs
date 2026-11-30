
using Ex1;

VeiculoAvulso vA1 = new VeiculoAvulso ("ABC2D20", "Carro", 3.50m, new DateTime(2026, 11,30,08,30,00));
VeiculoAvulso vA2 = new VeiculoAvulso("BCD2F22", "Moto", 2.20m, new DateTime(2026, 11, 30, 07, 30, 00));
VeiculoMensalista vM1 = new VeiculoMensalista("JDK9D11", "Carro", 150.50m, new DateTime(2026, 11, 30, 07, 30, 00));

Console.WriteLine($"Valor cobrado para o veículo {vA1.Placa} R$ {vA1.CalcularValorPago():F2}");
Console.WriteLine($"Valor cobrado para o veículo {vA2.Placa} R$ {vA2.CalcularValorPago():F2}");
Console.WriteLine($"Valor cobrado para o veículo Mensalista {vM1.Placa} R$ {vM1.CalcularValorPago():F2}");