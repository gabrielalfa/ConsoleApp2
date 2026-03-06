using ConsoleApp2.Model;
using System;
using System.Collections.Generic;

namespace ConsoleApp2.BD
{
    public class BancoDadosLivro
    {
        public List<Livro> Livros { get; set; }

        public BancoDadosLivro()
        {
            Livros = new List<Livro>
            {
                new Livro
                {
                    id = 1,
                    name = "Arquitetura de Software Moderna",
                    autor = "Gabriel Seben",
                    paginas = 320,
                    capa = "arquitetura.jpg",
                    desc = "Guia prático sobre arquitetura de software moderna utilizando .NET.",
                    capitulos = new List<Capitulo>
                    {
                        new Capitulo
                        {
                            id = 1,
                            titulo = "Introdução à Arquitetura",
                            descricao = "Conceitos fundamentais de arquitetura de software."
                        },
                        new Capitulo
                        {
                            id = 2,
                            titulo = "Padrões Arquiteturais",
                            descricao = "MVC, Clean Architecture e outros padrões."
                        },
                        new Capitulo
                        {
                            id = 3,
                            titulo = "Boas práticas",
                            descricao = "Princípios SOLID e organização de projetos."
                        }
                    }
                },

                new Livro
                {
                    id = 2,
                    name = "Dominando C#",
                    autor = "Anderson Silva",
                    paginas = 450,
                    capa = "csharp.jpg",
                    desc = "Aprenda C# do básico ao avançado.",
                    capitulos = new List<Capitulo>
                    {
                        new Capitulo
                        {
                            id = 1,
                            titulo = "Fundamentos do C#",
                            descricao = "Tipos, variáveis e estruturas básicas."
                        },
                        new Capitulo
                        {
                            id = 2,
                            titulo = "Programação Orientada a Objetos",
                            descricao = "Classes, herança, encapsulamento e polimorfismo."
                        },
                        new Capitulo
                        {
                            id = 3,
                            titulo = "LINQ e Coleções",
                            descricao = "Manipulação avançada de dados."
                        }
                    }
                }
            };
        }
    }
}