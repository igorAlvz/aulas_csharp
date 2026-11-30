

using Ex1;

Livro l1 = new Livro("Dom Casmurro", 1920, "Machado de Assis", 2.00);
Livro l2 = new Livro("Memórias Póstumas de Bras Cubas", 1933,"Machado de Assis" ,2.00);
l1.DiasAtraso = 4;

Revista r1 = new Revista("IstoÉ", 2025, 32, 5.00);
r1.DiasAtraso = 2;

Console.WriteLine($"Multa para {l1.Titulo} R$ {l1.CalcularMulta():F2}");
Console.WriteLine($"Multa para {r1.Titulo} R$ {r1.CalcularMulta():F2}");