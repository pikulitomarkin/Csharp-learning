using System;
using System.Collections.Generic;
using System.Linq;

namespace AprendizadoCSharp.ProjetosPraticos.Biblioteca
{
    // Modelo: Livro
    public class Livro
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public string ISBN { get; set; }
        public DateTime DataPublicacao { get; set; }
        public string Categoria { get; set; }
        public bool EstaEmprestado { get; set; }
        public DateTime? DataEmprestimo { get; set; }
        public DateTime? DataDevolucaoPrevista { get; set; }
        
        public override string ToString()
        {
            string status = EstaEmprestado ? "EMPRESTADO" : "DISPONÍVEL";
            return $"[{Id:D3}] {Titulo} - {Autor} ({DataPublicacao.Year}) - {status}";
        }
    }
    
    // Modelo: Usuário
    public class Usuario
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public string Telefone { get; set; }
        public DateTime DataCadastro { get; set; }
        public List<int> LivrosEmprestados { get; set; }
        
        public Usuario()
        {
            LivrosEmprestados = new List<int>();
            DataCadastro = DateTime.Now;
        }
        
        public override string ToString()
        {
            return $"[{Id:D3}] {Nome} - {Email} - {LivrosEmprestados.Count} livro(s) emprestado(s)";
        }
    }
    
    // Serviço: Gerenciador da Biblioteca
    public class GerenciadorBiblioteca
    {
        private List<Livro> livros;
        private List<Usuario> usuarios;
        private int proximoIdLivro;
        private int proximoIdUsuario;
        
        public GerenciadorBiblioteca()
        {
            livros = new List<Livro>();
            usuarios = new List<Usuario>();
            proximoIdLivro = 1;
            proximoIdUsuario = 1;
            
            // Carrega dados iniciais
            CarregarDadosIniciais();
        }
        
        private void CarregarDadosIniciais()
        {
            // Adiciona alguns livros de exemplo
            AdicionarLivro("1984", "George Orwell", "978-0-452-28423-4", new DateTime(1949, 6, 8), "Ficção");
            AdicionarLivro("Dom Casmurro", "Machado de Assis", "978-85-254-0062-7", new DateTime(1899, 1, 1), "Literatura");
            AdicionarLivro("O Pequeno Príncipe", "Antoine de Saint-Exupéry", "978-85-250-0324-9", new DateTime(1943, 4, 6), "Infantil");
            AdicionarLivro("Clean Code", "Robert C. Martin", "978-0-13-235088-4", new DateTime(2008, 8, 1), "Tecnologia");
            AdicionarLivro("O Alquimista", "Paulo Coelho", "978-85-325-1158-9", new DateTime(1988, 1, 1), "Ficção");
            
            // Adiciona alguns usuários de exemplo
            AdicionarUsuario("Ana Silva", "ana@email.com", "(11) 99999-1111");
            AdicionarUsuario("Bruno Santos", "bruno@email.com", "(11) 99999-2222");
            AdicionarUsuario("Carlos Oliveira", "carlos@email.com", "(11) 99999-3333");
        }
        
        // Métodos para Livros
        public void AdicionarLivro(string titulo, string autor, string isbn, DateTime dataPublicacao, string categoria)
        {
            var livro = new Livro
            {
                Id = proximoIdLivro++,
                Titulo = titulo,
                Autor = autor,
                ISBN = isbn,
                DataPublicacao = dataPublicacao,
                Categoria = categoria,
                EstaEmprestado = false
            };
            
            livros.Add(livro);
            Console.WriteLine($"✓ Livro adicionado: {livro.Titulo}");
        }
        
        public void ListarLivros()
        {
            Console.WriteLine("\n=== CATÁLOGO DE LIVROS ===");
            
            if (!livros.Any())
            {
                Console.WriteLine("Nenhum livro cadastrado.");
                return;
            }
            
            var livrosOrdenados = livros.OrderBy(l => l.Titulo);
            
            foreach (var livro in livrosOrdenados)
            {
                Console.WriteLine($"  {livro}");
                if (livro.EstaEmprestado)
                {
                    Console.WriteLine($"      Emprestado em: {livro.DataEmprestimo:dd/MM/yyyy}");
                    Console.WriteLine($"      Devolução prevista: {livro.DataDevolucaoPrevista:dd/MM/yyyy}");
                }
            }
        }
        
        public void BuscarLivros(string termo)
        {
            var livrosEncontrados = livros.Where(l => 
                l.Titulo.ToLower().Contains(termo.ToLower()) ||
                l.Autor.ToLower().Contains(termo.ToLower()) ||
                l.Categoria.ToLower().Contains(termo.ToLower())
            ).ToList();
            
            Console.WriteLine($"\n=== RESULTADO DA BUSCA: '{termo}' ===");
            
            if (!livrosEncontrados.Any())
            {
                Console.WriteLine("Nenhum livro encontrado.");
                return;
            }
            
            foreach (var livro in livrosEncontrados)
            {
                Console.WriteLine($"  {livro}");
            }
        }
        
        // Métodos para Usuários
        public void AdicionarUsuario(string nome, string email, string telefone)
        {
            var usuario = new Usuario
            {
                Id = proximoIdUsuario++,
                Nome = nome,
                Email = email,
                Telefone = telefone
            };
            
            usuarios.Add(usuario);
            Console.WriteLine($"✓ Usuário cadastrado: {usuario.Nome}");
        }
        
        public void ListarUsuarios()
        {
            Console.WriteLine("\n=== USUÁRIOS CADASTRADOS ===");
            
            if (!usuarios.Any())
            {
                Console.WriteLine("Nenhum usuário cadastrado.");
                return;
            }
            
            var usuariosOrdenados = usuarios.OrderBy(u => u.Nome);
            
            foreach (var usuario in usuariosOrdenados)
            {
                Console.WriteLine($"  {usuario}");
            }
        }
        
        // Métodos para Empréstimos
        public bool EmprestarLivro(int idLivro, int idUsuario)
        {
            var livro = livros.FirstOrDefault(l => l.Id == idLivro);
            var usuario = usuarios.FirstOrDefault(u => u.Id == idUsuario);
            
            if (livro == null)
            {
                Console.WriteLine("❌ Livro não encontrado.");
                return false;
            }
            
            if (usuario == null)
            {
                Console.WriteLine("❌ Usuário não encontrado.");
                return false;
            }
            
            if (livro.EstaEmprestado)
            {
                Console.WriteLine($"❌ O livro '{livro.Titulo}' já está emprestado.");
                return false;
            }
            
            // Realiza o empréstimo
            livro.EstaEmprestado = true;
            livro.DataEmprestimo = DateTime.Now;
            livro.DataDevolucaoPrevista = DateTime.Now.AddDays(14); // 14 dias para devolução
            
            usuario.LivrosEmprestados.Add(idLivro);
            
            Console.WriteLine($"✓ Livro '{livro.Titulo}' emprestado para {usuario.Nome}");
            Console.WriteLine($"  Data de devolução: {livro.DataDevolucaoPrevista:dd/MM/yyyy}");
            
            return true;
        }
        
        public bool DevolverLivro(int idLivro)
        {
            var livro = livros.FirstOrDefault(l => l.Id == idLivro);
            
            if (livro == null)
            {
                Console.WriteLine("❌ Livro não encontrado.");
                return false;
            }
            
            if (!livro.EstaEmprestado)
            {
                Console.WriteLine($"❌ O livro '{livro.Titulo}' não está emprestado.");
                return false;
            }
            
            // Encontra o usuário que tinha o livro
            var usuario = usuarios.FirstOrDefault(u => u.LivrosEmprestados.Contains(idLivro));
            
            // Realiza a devolução
            livro.EstaEmprestado = false;
            livro.DataEmprestimo = null;
            livro.DataDevolucaoPrevista = null;
            
            if (usuario != null)
            {
                usuario.LivrosEmprestados.Remove(idLivro);
                Console.WriteLine($"✓ Livro '{livro.Titulo}' devolvido por {usuario.Nome}");
            }
            else
            {
                Console.WriteLine($"✓ Livro '{livro.Titulo}' devolvido");
            }
            
            return true;
        }
        
        public void ListarEmprestimos()
        {
            Console.WriteLine("\n=== LIVROS EMPRESTADOS ===");
            
            var livrosEmprestados = livros.Where(l => l.EstaEmprestado).ToList();
            
            if (!livrosEmprestados.Any())
            {
                Console.WriteLine("Nenhum livro está emprestado no momento.");
                return;
            }
            
            foreach (var livro in livrosEmprestados)
            {
                var usuario = usuarios.FirstOrDefault(u => u.LivrosEmprestados.Contains(livro.Id));
                string nomeUsuario = usuario?.Nome ?? "Usuário não encontrado";
                
                Console.WriteLine($"  {livro}");
                Console.WriteLine($"      Para: {nomeUsuario}");
                Console.WriteLine($"      Emprestado em: {livro.DataEmprestimo:dd/MM/yyyy}");
                Console.WriteLine($"      Devolução prevista: {livro.DataDevolucaoPrevista:dd/MM/yyyy}");
                
                // Verifica se está atrasado
                if (livro.DataDevolucaoPrevista < DateTime.Now)
                {
                    int diasAtraso = (DateTime.Now - livro.DataDevolucaoPrevista.Value).Days;
                    Console.WriteLine($"      ⚠️  ATRASADO: {diasAtraso} dia(s)");
                }
            }
        }
        
        // Relatórios
        public void GerarRelatorio()
        {
            Console.WriteLine("\n=== RELATÓRIO DA BIBLIOTECA ===");
            
            int totalLivros = livros.Count;
            int livrosDisponiveis = livros.Count(l => !l.EstaEmprestado);
            int livrosEmprestados = livros.Count(l => l.EstaEmprestado);
            int totalUsuarios = usuarios.Count;
            
            Console.WriteLine($"📚 Total de livros: {totalLivros}");
            Console.WriteLine($"✅ Livros disponíveis: {livrosDisponiveis}");
            Console.WriteLine($"📖 Livros emprestados: {livrosEmprestados}");
            Console.WriteLine($"👥 Total de usuários: {totalUsuarios}");
            
            // Livros por categoria
            Console.WriteLine("\n📊 Livros por categoria:");
            var livrosPorCategoria = livros.GroupBy(l => l.Categoria)
                                           .OrderByDescending(g => g.Count());
            
            foreach (var grupo in livrosPorCategoria)
            {
                Console.WriteLine($"   {grupo.Key}: {grupo.Count()} livro(s)");
            }
            
            // Usuários mais ativos
            Console.WriteLine("\n🏆 Usuários com mais empréstimos:");
            var usuariosAtivos = usuarios.Where(u => u.LivrosEmprestados.Any())
                                        .OrderByDescending(u => u.LivrosEmprestados.Count)
                                        .Take(3);
            
            foreach (var usuario in usuariosAtivos)
            {
                Console.WriteLine($"   {usuario.Nome}: {usuario.LivrosEmprestados.Count} empréstimo(s)");
            }
        }
    }
}