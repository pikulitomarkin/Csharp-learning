using System;
using AprendizadoCSharp.ProjetosPraticos.Biblioteca;

namespace AprendizadoCSharp.ProjetosPraticos
{
    class ProgramaBiblioteca
    {
        private static GerenciadorBiblioteca biblioteca;
        
        static void Main(string[] args)
        {
            Console.WriteLine("🏛️  SISTEMA DE GERENCIAMENTO DE BIBLIOTECA");
            Console.WriteLine("=========================================");
            
            biblioteca = new GerenciadorBiblioteca();
            
            bool continuar = true;
            
            while (continuar)
            {
                ExibirMenu();
                
                Console.Write("\nEscolha uma opção: ");
                string opcao = Console.ReadLine();
                
                Console.Clear();
                
                switch (opcao)
                {
                    case "1":
                        biblioteca.ListarLivros();
                        break;
                    case "2":
                        BuscarLivros();
                        break;
                    case "3":
                        AdicionarNovoLivro();
                        break;
                    case "4":
                        biblioteca.ListarUsuarios();
                        break;
                    case "5":
                        AdicionarNovoUsuario();
                        break;
                    case "6":
                        RealizarEmprestimo();
                        break;
                    case "7":
                        RealizarDevolucao();
                        break;
                    case "8":
                        biblioteca.ListarEmprestimos();
                        break;
                    case "9":
                        biblioteca.GerarRelatorio();
                        break;
                    case "0":
                        continuar = false;
                        Console.WriteLine("👋 Obrigado por usar o Sistema de Biblioteca!");
                        break;
                    default:
                        Console.WriteLine("❌ Opção inválida! Tente novamente.");
                        break;
                }
                
                if (continuar)
                {
                    Console.WriteLine("\nPressione qualquer tecla para continuar...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
        }
        
        static void ExibirMenu()
        {
            Console.WriteLine("\n📋 MENU PRINCIPAL");
            Console.WriteLine("=================");
            Console.WriteLine("1️⃣  - Listar todos os livros");
            Console.WriteLine("2️⃣  - Buscar livros");
            Console.WriteLine("3️⃣  - Adicionar novo livro");
            Console.WriteLine("4️⃣  - Listar usuários");
            Console.WriteLine("5️⃣  - Adicionar novo usuário");
            Console.WriteLine("6️⃣  - Emprestar livro");
            Console.WriteLine("7️⃣  - Devolver livro");
            Console.WriteLine("8️⃣  - Listar empréstimos");
            Console.WriteLine("9️⃣  - Gerar relatório");
            Console.WriteLine("0️⃣  - Sair");
        }
        
        static void BuscarLivros()
        {
            Console.Write("🔍 Digite o termo de busca (título, autor ou categoria): ");
            string termo = Console.ReadLine();
            
            if (!string.IsNullOrWhiteSpace(termo))
            {
                biblioteca.BuscarLivros(termo);
            }
            else
            {
                Console.WriteLine("❌ Termo de busca não pode estar vazio.");
            }
        }
        
        static void AdicionarNovoLivro()
        {
            Console.WriteLine("📚 ADICIONAR NOVO LIVRO");
            Console.WriteLine("=======================");
            
            try
            {
                Console.Write("Título: ");
                string titulo = Console.ReadLine();
                
                Console.Write("Autor: ");
                string autor = Console.ReadLine();
                
                Console.Write("ISBN: ");
                string isbn = Console.ReadLine();
                
                Console.Write("Ano de publicação: ");
                int ano = int.Parse(Console.ReadLine());
                
                Console.Write("Categoria: ");
                string categoria = Console.ReadLine();
                
                DateTime dataPublicacao = new DateTime(ano, 1, 1);
                
                biblioteca.AdicionarLivro(titulo, autor, isbn, dataPublicacao, categoria);
            }
            catch (FormatException)
            {
                Console.WriteLine("❌ Ano inválido! Por favor, digite um número.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao adicionar livro: {ex.Message}");
            }
        }
        
        static void AdicionarNovoUsuario()
        {
            Console.WriteLine("👤 ADICIONAR NOVO USUÁRIO");
            Console.WriteLine("=========================");
            
            try
            {
                Console.Write("Nome: ");
                string nome = Console.ReadLine();
                
                Console.Write("Email: ");
                string email = Console.ReadLine();
                
                Console.Write("Telefone: ");
                string telefone = Console.ReadLine();
                
                biblioteca.AdicionarUsuario(nome, email, telefone);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao adicionar usuário: {ex.Message}");
            }
        }
        
        static void RealizarEmprestimo()
        {
            Console.WriteLine("📖 EMPRESTAR LIVRO");
            Console.WriteLine("==================");
            
            try
            {
                Console.Write("ID do livro: ");
                int idLivro = int.Parse(Console.ReadLine());
                
                Console.Write("ID do usuário: ");
                int idUsuario = int.Parse(Console.ReadLine());
                
                biblioteca.EmprestarLivro(idLivro, idUsuario);
            }
            catch (FormatException)
            {
                Console.WriteLine("❌ IDs devem ser números válidos!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao realizar empréstimo: {ex.Message}");
            }
        }
        
        static void RealizarDevolucao()
        {
            Console.WriteLine("📥 DEVOLVER LIVRO");
            Console.WriteLine("=================");
            
            try
            {
                Console.Write("ID do livro: ");
                int idLivro = int.Parse(Console.ReadLine());
                
                biblioteca.DevolverLivro(idLivro);
            }
            catch (FormatException)
            {
                Console.WriteLine("❌ ID deve ser um número válido!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao realizar devolução: {ex.Message}");
            }
        }
    }
}