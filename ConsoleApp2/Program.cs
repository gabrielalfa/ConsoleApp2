
using ConsoleApp2.BD;

namespace ConsoleApp2
{
    internal class Program
    {

        static async Task Main(string[] args)
        {
            var banco = new BancoDadosLivro();             
            Console.WriteLine("Livros disponíveis:");
            foreach (var livro in banco.Livros)
            {
                Console.WriteLine($"ID: {livro.id} - {livro.name} por {livro.autor}");
            }
            Console.WriteLine("\nDigite o ID do livro para ver os detalhes:");
            if (int.TryParse(Console.ReadLine(), out int livroId))
            {
                var livroSelecionado = banco.Livros.FirstOrDefault(l => l.id == livroId);
                if (livroSelecionado != null)
                {
                    Console.WriteLine($"\nDetalhes do Livro: {livroSelecionado.name}");
                    Console.WriteLine($"Autor: {livroSelecionado.autor}");
                    Console.WriteLine($"Páginas: {livroSelecionado.paginas}");
                    Console.WriteLine($"Descrição: {livroSelecionado.desc}");
                    Console.WriteLine("Capítulos:");
                    foreach (var capitulo in livroSelecionado.capitulos)
                    {
                        Console.WriteLine($"  - {capitulo.titulo}: {capitulo.descricao}");
                    }
                }
                else
                {
                    Console.WriteLine("Livro não encontrado.");
                }
            }
            else
            {
                Console.WriteLine("ID inválido.");
            }
        }
            
    }
}
