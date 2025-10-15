using System.Data.Common;
using System.Security.Cryptography.X509Certificates;

class Produto
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public double Valor { get; set; }
    public string Categoria { get; set; }
}

class Program
{
    static void Main()
    {
        List<Produto> produtos = new List<Produto>
        {
            new Produto{Id = 1, Nome = "Teclado", Valor = 150.00, Categoria = "Perifericos"},
            new Produto{Id = 2, Nome = "Mouse", Valor = 75.00, Categoria = "Perifericos"},
            new Produto{Id = 3, Nome = "Monitor", Valor = 800.00, Categoria = "Perifericos"},
            new Produto{Id = 4, Nome = "TV", Valor = 4000.00, Categoria = "Eletrodomestico"},
            new Produto{Id = 5, Nome = "Geladeira", Valor = 2500.00, Categoria = "Eletrodomestico"},
            new Produto{Id = 6, Nome = "Tenis", Valor = 400.00, Categoria = "Roupa"},
            new Produto{Id = 7, Nome = "Bone", Valor = 75.00, Categoria = "Roupa"},
            new Produto{Id = 8, Nome = "Chocolate", Valor = 10.00, Categoria = "Comida"}
        };

        ConsoleKey tecla = ConsoleKey.None;

        while(tecla != ConsoleKey.Escape)
        {
            Console.Clear();
            Console.WriteLine("------Escolha uma opcao abaixo--------");
            Console.WriteLine("1 - produtos por categoria");
            Console.WriteLine("2 - produtos mais caros");
            Console.WriteLine("3 - produtos por nome");
            Console.WriteLine("ESC para sair");

            tecla = Console.ReadKey(true).Key;

            switch (tecla)
            {
                case ConsoleKey.D1:
                    var resultados1 = produtosPorCategoria(produtos, "Perifericos");
                    imprimirResultado(resultados1); break;
                case ConsoleKey.D2:
                    var resultados2 = maisCaros(produtos, 500.00);
                    imprimirResultado(resultados2); break;
                case ConsoleKey.D3:
                    var resultados3 = ordemAlfabetica(produtos);
                    foreach (var p in resultados3)
                    {
                        Console.WriteLine($"{p.Nome}");
                    }
                    break;
                default: Console.WriteLine("Menu finalizado"); break;
            }
            
            if (tecla != ConsoleKey.Escape)
            {
                Console.WriteLine("aperte qualquer tecla para voltar ao menu");
                Console.ReadKey(true);
            }
        }
    }

    public static List<Produto> produtosPorCategoria(List<Produto> lista, string categoria)
    {
        return lista
            .Where(p => p.Categoria.Equals(categoria, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public static List<Produto> maisCaros(List<Produto> lista, double precoMinimo)
    {
        return lista
            .Where(p => p.Valor >= precoMinimo)
            .OrderByDescending(p => p.Valor)
            .ToList();
    }

    public static List<Produto> ordemAlfabetica(List<Produto> lista)
    {
        return lista
            .OrderBy(p => p.Nome)
            .ToList();
    }

    static void imprimirResultado(List<Produto> lista)
    {
        foreach (var p in lista)
        {
            Console.WriteLine($"Produto: {p.Nome}, Preço: {p.Valor}, Categoria: {p.Categoria}");
        }
    }
}   