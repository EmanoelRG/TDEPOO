using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDEPOO
{
    // Classe Biblioteca
    internal class Biblioteca
    {
        // Lista privada de livros
        private List<Livro> livros;

        // Construtor
        public Biblioteca()
        {
            livros = new List<Livro>();
        }

        // Método para adicionar um livro
        public void AdicionarLivro(Livro livro)
        {
            livros.Add(livro);
            Console.WriteLine("Livro adicionado com sucesso!");
        }

        // Método para listar livros
        public void ListarLivros()
        {
            Console.WriteLine("\n Lista de livros cadastrados:");
            foreach (var livro in livros)
            {
                livro.MostrarInfo();
            }
        }
    }

}
