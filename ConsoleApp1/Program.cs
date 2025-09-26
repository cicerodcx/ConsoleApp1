using System;

// Classe Autor (relacionada ao Livro por composição)
public class Autor
{
    // Atributos privados
    private string nome;
    private string nacionalidade;
    private int anoNascimento;

    // Construtor público para inicializar o autor
    public Autor(string nome, string nacionalidade, int anoNascimento)
    {
        this.nome = nome;
        this.nacionalidade = nacionalidade;
        this.anoNascimento = anoNascimento;
    }

    // Método público para exibir informações do autor
    public void ExibirInformacoes()
    {
        Console.WriteLine($"Autor: {nome} ({nacionalidade}, nascido em {anoNascimento})");
    }

    // Método público para obter o nome do autor (getter simples)
    public string ObterNome()
    {
        return nome;
    }

    // Método público para calcular idade aproximada (exemplo de ação)
    public int CalcularIdadeAproximada(int anoAtual)
    {
        return anoAtual - anoNascimento;
    }
}

// Classe Livro (usa Autor como atributo)
public class Livro
{
    // Atributos privados
    private string titulo;
    private int anoPublicacao;
    private double preco;
    private Autor autor; // Relação com a classe Autor

    // Construtor público para inicializar o livro e seu autor
    public Livro(string titulo, int anoPublicacao, double preco, Autor autor)
    {
        this.titulo = titulo;
        this.anoPublicacao = anoPublicacao;
        this.preco = preco;
        this.autor = autor; // Associa o autor ao livro
    }

    // Método público para exibir informações do livro
    public void ExibirInformacoes()
    {
        Console.WriteLine($"Livro: '{titulo}' ({anoPublicacao}) - Preço: R$ {preco:F2}");
        Console.WriteLine("Autor:");
        autor.ExibirInformacoes(); // Chama o método da classe relacionada
    }

    // Método público para aplicar desconto no preço
    public void AplicarDesconto(double percentual)
    {
        if (percentual > 0 && percentual <= 100)
        {
            preco -= (preco * percentual / 100);
            Console.WriteLine($"Desconto de {percentual}% aplicado. Novo preço: R$ {preco:F2}");
        }
        else
        {
            Console.WriteLine("Percentual de desconto inválido!");
        }
    }

    // Método público para obter título (exemplo de getter)
    public string ObterTitulo()
    {
        return titulo;
    }

    // Método público para obter idade do livro (em anos)
    public int ObterIdadeDoLivro(int anoAtual)
    {
        return anoAtual - anoPublicacao;
    }
}

// Classe Program para demonstrar o uso
class Program
{
    static void Main(string[] args)
    {
        // Cria um objeto Autor
        Autor autor = new Autor("J.K. Rowling", "Britânica", 1965);

        // Cria um objeto Livro, associando o autor
        Livro livro = new Livro("Harry Potter e a Pedra Filosofal", 1997, 59.90, autor);

        // Exibe informações iniciais
        Console.WriteLine("=== Informações do Livro ===");
        livro.ExibirInformacoes();

        // Calcula e exibe idade do autor (usando ano atual como 2023)
        int anoAtual = 2023;
        Console.WriteLine($"\nIdade aproximada do autor em {anoAtual}: {autor.CalcularIdadeAproximada(anoAtual)} anos");

        // Calcula e exibe idade do livro
        Console.WriteLine($"Idade do livro em {anoAtual}: {livro.ObterIdadeDoLivro(anoAtual)} anos");

        // Aplica desconto
        Console.WriteLine("\n--- Aplicando desconto ---");
        livro.AplicarDesconto(20.0);

        // Exibe informações atualizadas
        Console.WriteLine("\n=== Informações Atualizadas ===");
        livro.ExibirInformacoes();

        // Exemplo adicional: acessa método da classe relacionada
        Console.WriteLine($"\nTítulo do livro: {livro.ObterTitulo()}");
        Console.WriteLine($"Escrito por: {autor.ObterNome()}");
    }
}
