using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDEPOO
{
        // Classe Livro
        internal class Livro
        {
            // Atributos privados
            private string titulo;
            private string autor;
            private int ano;
            private string isbn;

            // Propriedades (encapsulamento)
            public string Titulo { get => titulo; set => titulo = value; }
            public string Autor { get => autor; set => autor = value; }
            public int Ano { get => ano; set => ano = value; }
            public string ISBN { get => isbn; set => isbn = value; }

            // Construtor
            public Livro(string titulo, string autor, int ano, string isbn)
            {
                this.titulo = titulo;
                this.autor = autor;
                this.ano = ano;
                this.isbn = isbn;
            }

            // Método para exibir informações
            public void MostrarInfo()
            {
                Console.WriteLine($"Título: {titulo}, Autor: {autor}, Ano: {ano}, ISBN: {isbn}");
            }
        }
    }
