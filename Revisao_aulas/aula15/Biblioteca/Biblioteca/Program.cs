using Biblioteca.Excecoes;
using Biblioteca.Modelos;
using System.ComponentModel;

Livro l1 = new Livro("Dom Casmurro", "Machado");
l1.Ano = 1922;
l1.Autor = "José de Alencar";

Revista r1 = new Revista("IstoÉ", 32);

List<IRelatavel> relatorio = new List<IRelatavel>();
//relatorio.Add(r1);
//relatorio.Add(new SalaDeEstudo(3,35));
//relatorio.Add(l1);

//foreach(IRelatavel r in relatorio)
//{
//    Console.WriteLine(r.GerarResumo());
//}

//MostrarResumo(new Livro("Dom Casmurro", "Machado"));
//MostrarResumo(new SalaDeEstudo(2,33));
//MostrarResumo("uma string");
//MostrarResumoComAs(1999);
//MostrarResumoComAs(new Revista("Isto É", 32));
//void MostrarResumo(object obj)
//{
//    if(obj is IRelatavel relatavel)
//    {
//        Console.WriteLine(relatavel.GerarResumo());
//    }
//    else
//    {
//        Console.WriteLine("Esse Objeto nao gera resumo");
//    }
//}

//void MostrarResumoComAs(object obj)
//{
//    IRelatavel? relatavel = obj as IRelatavel;

//    if(relatavel != null)
//    {
//        Console.WriteLine(relatavel.GerarResumo());
//    }
//    else
//    {
//        Console.WriteLine("O as devolvei null, não gera relatório");
//    }
//} 


List<ItemAcervo> tres = new List<ItemAcervo>();

tres.Add(new Livro("Iracema", "autor" ));
tres.Add(new Revista("Isto É", 32 ));
tres.Add(new Livro("Dom Casmurro", "autor2" ));


////tres.Sort(CompararPorMulta);
//tres.Sort((a,b)=> a.CalcularMulta(3).CompareTo(b.CalcularMulta));
//foreach(ItemAcervo item in tres)
//{
//    Console.WriteLine($"{item.Titulo}: R$ {item.CalcularMulta(3):F2}");
//}
//int CompararPorMulta(ItemAcervo a, ItemAcervo b)
//{
//    return a.CalcularMulta(3).CompareTo(b.CalcularMulta(3));
//}

//Console.WriteLine(1.50.CompareTo(3.00));
//Console.WriteLine(1.50.CompareTo(1.50));
//Console.WriteLine(6.00.CompareTo(3.00));

ItemAcervo? caro = tres.Find(i => i.CalcularMulta(3) > 2.00);
//Console.WriteLine(caro.Titulo);

bool EhRevista(ItemAcervo item)
{
    return item is Revista;

}


Livro livroTeste = new Livro("Dom Casmurro", "Machado");
Revista resvistaTeste = new Revista("Ciência Hoje", 32);


//Console.WriteLine(ehRevista(resvistaTeste));
//Console.WriteLine(EhRevista(resvistaTeste));
//Console.WriteLine(ehRevista(livroTeste));

Action<String> avisar = mensagem => Console.WriteLine($"[AVISO]: {mensagem}");
Func<ItemAcervo, bool> ehRevista = item => item is Revista;
Func<ItemAcervo, bool> multaAlta = item => item.CalcularMulta(3) > 2.00;

Func<ItemAcervo, bool> ehLivro = item => item is Livro;
Func<int, bool> ehMaior4 = item => item > 4;

List<int> inteiros = new List<int>();
inteiros.Add(4);
inteiros.Add(90);
inteiros.Add(12);
inteiros.Add(1);



int Contar(List<ItemAcervo> itens, Func<ItemAcervo, bool> criterio)
{
    int total = 0;

    foreach(ItemAcervo item in itens)
    {
        if (criterio(item))
        {
            total++;
        }

    }

    return total;
}

//Console.WriteLine(Contar(tres, ehRevista));
//Console.WriteLine(Contar(tres, multaAlta));
//Console.WriteLine(Contar(tres, ehLivro));

//avisar("Contagem concluída.");
//avisar($"Ha {tres.Count} itens");

//Livro senhora = new Livro("Senhora", "José de Alencar");
//senhora.Emprestar();
//Console.WriteLine("Livro emprestado");

//senhora.Devolvido += item => Console.WriteLine($"Ana oba, {item.Titulo} foi devolvido");
//Console.WriteLine("Antes da devolução");
//Console.WriteLine("--------------");
//senhora.RegistrarDevolucao();

//Console.WriteLine("Depois da devolução");


//string texto = "abc";

//try
//{
//    int dias = int.Parse(texto);
//    Console.WriteLine($"Dias de atraso {dias}");
//}
//catch (FormatException)
//{
//    Console.WriteLine("Caiu na exceção de formatação");
//} catch(Exception ex)
//{
//    Console.WriteLine("Caiu na exceção generica");
//}
//finally
//{
//    Console.WriteLine("Leitura Concluída");
//}

//Livro dom = new("Dom casmurro", "Machado");

//try
//{
//    dom.Emprestar();
//    Console.WriteLine("Primeiro emprestimo");
//    dom.Emprestar();
//    Console.WriteLine("Segundo emprestimo");
//} catch(ItemIndisponivelException ex)
//{
//    Console.WriteLine($"Não foi possível emprestar: {ex.Message}");
//}
//finally
//{
//    Console.WriteLine("Emprestimos concluídos");
//}

//Console.WriteLine(int.TryParse("12", out int n1));
//Console.WriteLine(n1);

//bool TentarAcharPorTitulo(List<ItemAcervo>itens, string titulo, out ItemAcervo? itemAcervoEncontrado)
//{
//    itemAcervoEncontrado = null;

//    if (string.IsNullOrWhiteSpace(titulo))
//    {
//        return false;
//    }

//    foreach (ItemAcervo item in itens)
//    {
//        if(item.Titulo == titulo)
//        {
//            itemAcervoEncontrado = item;
//            return true;
//        }
//    }

//    return false;
//}

//string[] buscas = {"Iracema", "Senhora", ""};
//foreach(string busca in buscas)
//{
//    if(TentarAcharPorTitulo(tres,busca, out ItemAcervo? achado))
//    {
//        Console.WriteLine($"Achei: {achado?.GerarResumo()}");
//    }
//    else
//    {
//        Console.WriteLine($"Não achei {busca}.");
//    }
//}

//string[] andares = {"Térreo", "1 andar", "2 andar"};
//int[,] livrosPorEstante =
//{
//    {120,95,80,60 },
//    {150,0,110,70 },
//    {40,55,0,90 }
//};

//int totalGeral = 0;

//for(int andar = 0; andar < livrosPorEstante.GetLength(1); andar++)
//{
//    int totalAndar = 0;
//    for(int estante = 0; estante < livrosPorEstante.GetLength(1); estante++)
//    {
//        totalAndar += livrosPorEstante[andar,estante];
//    }
//    Console.WriteLine($"{andares[andar]}: {totalAndar} livros");
//    totalGeral += totalAndar;
//    }
//Console.WriteLine($"Total da biblioteca: {totalGeral} livros");

//PosicaoEstante p1 = new PosicaoEstante(1,2);
//PosicaoEstante p2 = p1;
//p2.Estante = 4;
//Console.WriteLine($"{p2.Estante} -  {p2.Estante}"); 


List<string> leitores = new List<string>();
//leitores.Add("Lucas");
//leitores.Add("Cocielo");
//leitores.Add("Rodrigo");

//Console.WriteLine(leitores.Count);
//Console.WriteLine(leitores.Contains("Cocielo"));
//leitores.Remove("Rodrigo");

//Console.WriteLine(leitores);

//Dictionary<string, ItemAcervo> acervo = new Dictionary<string, ItemAcervo>();
//acervo.Add("L01", new Livro("Doma Casmurro", "Machado"));
//acervo.Add("L02", new Livro("Iracema", "José de Alencar"));
//acervo.Add("R01", new Revista("Isto É", 11));


//Console.WriteLine($"Total de livros no acervo: {acervo.Count}");
//Console.WriteLine(acervo["L02"].GerarResumo());
//Console.WriteLine(acervo.ContainsKey("R01"));

//foreach(KeyValuePair<string,ItemAcervo> par in acervo)
//{
//    Console.WriteLine($"{par.Key} : {par.Value.Titulo} ");
//}

//if(acervo.TryGetValue("L01", out ItemAcervo? achado)){
//    Console.WriteLine($"Achei: {achado.Titulo}");
//}
//if(!acervo.TryGetValue("L03", out ItemAcervo? naoAchado))
//{
//    Console.WriteLine($"Não Achei");
//}

//acervo.Remove("R01");
//acervo["L01"] = new Livro("Dom Casmurro 2", "Machado de Assis");


//Acervo acervo = new Acervo();

//acervo.Cadastrar("L001", new Livro("Dom Casmurro", "Machado"));
//acervo.Cadastrar("L002", new Livro("Dom Casmurro 2 - a Revolta", "Machado"));
//acervo.Cadastrar("L003", new Livro("Dom Casmurro 3 - Trilogia", "Machado"));
//acervo.Cadastrar("R001", new Revista("IstoÉ", 32));

//Painel painel = new Painel();
//painel.Acompanhar(acervo);
//acervo.ItemEmprestado += (sender,e) => 
//Console.WriteLine($"[LOG] empréstimo registrado: {e.Titulo}");


//DateTime hoje = new DateTime(2026,11,19);

//acervo.Emprestar("L001", "Rodrigo", hoje);
//acervo.Emprestar("R001", "Ximenes", hoje);
//acervo.Emprestar("Z001", "Rodrigo", hoje);



//Console.WriteLine("Fim");
//Dictionary<string,string> telefones = new Dictionary<string, string>();
//telefones.Add("Ana", "63 9 9992-3423");
//telefones.Add("Marcos", "62 9 9202-2123");
//List<string> nomesLivros = new List<string> {"Dom Casmurro", "Iracema", "Menino Maluquinho"};


//foreach (KeyValuePair<string,string> telefone in telefones)
//{
//    Console.WriteLine($"{telefone.Key} - {telefone.Value}");
//}

//foreach (string telefone in telefones.Values)
//{
//    Console.WriteLine($"{telefone}");
//}

//List<string> nomes = new List<string>{"Ana", "Bruno", "Carlos"};
//List<string> nomesParaRemover = new List<string>();

//foreach (string nome in nomes)
//{
//    if(nome == "Burno")
//    {
//        nomesParaRemover.Add(nome);
//    }
//}

//foreach (string nomeParaRemover  in nomesParaRemover)
//{
//    nomes.Remove(nomeParaRemover);
//}



//Painel painel = new Painel();
//painel.Acompanhar(acervo);
//acervo.ItemEmprestado += (sender, e) =>
//Console.WriteLine($"[LOG] empréstimo registrado: {e.Titulo}");


//DateTime hoje = new DateTime(2026, 11, 19);

//acervo.Emprestar("L001", "Rodrigo", hoje);
//acervo.Emprestar("R001", "Ximenes", hoje);
//acervo.Emprestar("Z001", "Rodrigo", hoje);

//Acervo acervo = new Acervo();

//acervo.Cadastrar("L001", new Livro("Dom Casmurro", "Machado"));
//acervo.Cadastrar("L002", new Livro("Dom Casmurro 2 - a Revolta", "Machado"));
//acervo.Cadastrar("L003", new Livro("Dom Casmurro 3 - Trilogia", "Machado"));
//acervo.Cadastrar("R001", new Revista("IstoÉ", 32));

//Dictionary<string,List<ItemAcervo>> grupos = acervo.AgruparPorTipo();


//foreach (KeyValuePair<string, List<ItemAcervo>> grupo in grupos)
//{
//   Console.WriteLine($"{grupo.Key}: {grupo.Value.Count} item(ns)");
//    foreach (ItemAcervo item in grupo.Value)
//    {
//        Console.WriteLine($" - {item.Titulo}");
//    }
//}

File.WriteAllText("leitores.txt", "Ana\nBruno\n");
Console.WriteLine("Arquivo criado");

string conteudo = File.ReadAllText("leitores.txt");
Console.WriteLine(conteudo);

File.AppendAllText("leitores.txt", "Carla\n");
string[] linhas = File.ReadAllLines("leitores.txt");
Console.WriteLine(linhas.);