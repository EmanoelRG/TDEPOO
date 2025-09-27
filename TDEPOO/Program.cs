  
namespace TDEPOO;    
// Classe principal
    internal class Program
    {
        static void Main(string[] args)
        {
            Biblioteca biblioteca = new Biblioteca();
            
            Console.WriteLine("*******************************");
            Console.WriteLine("* Bem-vindo à sua Biblioteca! *");
            Console.WriteLine("*******************************");
                     
            

        // Criando livros
            Livro l1 = new Livro("Dom Casmurro", "Machado de Assis", 1899, "12345");
            Livro l2 = new Livro("O Pequeno Príncipe", "Antoine de Saint-Exupéry", 1943, "67890");

            // Adicionando na biblioteca
            biblioteca.AdicionarLivro(l1);
            biblioteca.AdicionarLivro(l2);

            // Listando livros cadastrados
            biblioteca.ListarLivros();
        }
    }
