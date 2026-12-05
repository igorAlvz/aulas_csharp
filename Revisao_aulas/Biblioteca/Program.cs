using Biblioteca.Modelo;
using System.Text.Json;



//Painel painel = new Painel();
//painel.Acompanhar(acervo);

//acervo.ItemEmprestado += (sender, e) =>
//    Console.WriteLine($"[Log] empréstimo registrado: {e.Titulo}");

//DateTime hoje = new DateTime(2026, 11, 25);
//acervo.Emprestar("L001", "Rodrigo", hoje);
//acervo.Emprestar("R001", "Ximenes", hoje);
//acervo.Emprestar("Z001", "Rodrigo", hoje);


//Console.WriteLine("Fim");




//Acervo acervo = new Acervo();
//acervo.Cadastrar("L001", new Livro("Dom Casmurro", "Machado"));
//acervo.Cadastrar("L002", new Livro("Dom Casmurro 2 - A revolta", "Machado"));
//acervo.Cadastrar("L003", new Livro("Dom Casmurro 3 - Trilogia", "Machado"));
//acervo.Cadastrar("R001", new Revista("IstoÉ", 1234));

//Dictionary<string, List<ItemAcervo>> grupos = acervo.AgruparPorTipo();

//foreach (KeyValuePair<string, List<ItemAcervo>> grupo in grupos)     // cada gaveta
//{
//    Console.WriteLine($"{grupo.Key}: {grupo.Value.Count} item(ns)");

//    foreach (ItemAcervo item in grupo.Value)                          // cada item da gaveta
//    {
//        Console.WriteLine($"   - {item.Titulo}");
//    }
//}


//File.WriteAllText("leitores.txt", "Ana\nBruno\n");
//Console.WriteLine("Arquivo criado");

//string conteudo = File.ReadAllText("leitores.txt");
//Console.WriteLine(conteudo);

//File.AppendAllText("leitores.txt", "Carla\n");

//string[] linhas = File.ReadAllLines("leitores.txt");
//Console.WriteLine($"O arquivo tem {linhas.Length} linhas: ");

//foreach (string linha in linhas)
//{
//    Console.WriteLine($"- {linha}");
//}

//Console.WriteLine(File.Exists("leitores.txt"));



//Acervo acervo = new Acervo();
//acervo.Cadastrar("L001", new Livro("Dom Casmurro", "Machado"));
//acervo.Cadastrar("L002", new Livro("Dom Casmurro 2 - A revolta", "Machado"));
//acervo.Cadastrar("L003", new Livro("Dom Casmurro 3 - Trilogia", "Machado"));
//acervo.Cadastrar("R001", new Revista("IstoÉ", 1234));


//Painel painel = new Painel();
//painel.Acompanhar(acervo);

//LogEmArquivo log = new LogEmArquivo("emprestimos.log");
//log.Acompanhar(acervo);

//DateTime hoje = new DateTime(2026, 11, 25);
////acervo.Emprestar("L001", "Rodrigo", hoje);
////acervo.Emprestar("R001", "Ximenes", hoje);


//Livro livro = new Livro("Iracema", "José de Alencar");
//livro.Ano = 1899;


//string livroSerializado = JsonSerializer.Serialize(livro);
//Console.WriteLine(livroSerializado);

//Livro? copia = JsonSerializer.Deserialize<Livro>(livroSerializado);
//Console.WriteLine(livroSerializado);


//Acervo acervo = new Acervo();
//acervo.Cadastrar("L001", new Livro("Dom Casmurro", "Machado"));
//acervo.Cadastrar("L002", new Livro("Dom Casmurro 2 - A revolta", "Machado"));
//acervo.Cadastrar("L003", new Livro("Dom Casmurro 3 - Trilogia", "Machado"));
//acervo.Cadastrar("R001", new Revista("IstoÉ", 1234));

//acervo.Salvar("acervo.json");

//Console.WriteLine("Acervo salvo");

//Console.WriteLine(File.ReadAllText("acervo.json"));

//Acervo acervoFilial = new Acervo();
//acervoFilial.Carregar("acervo.json");


//Console.WriteLine($"Carreguei {acervoFilial.Total} itens");
//acervoFilial.Listar();

using(Expediente expediente = new Expediente())
{
    Console.WriteLine("Atendendo a Ana");
}

Console.WriteLine("Depois do using");
