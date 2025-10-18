using System;
using System.Collections.Generic;
using System.Linq;

namespace AprendizadoCSharp.LINQ
{
    // Classe para demonstrar LINQ com objetos
    public class Produto
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public decimal Preco { get; set; }
        public string Categoria { get; set; }
        public int EstoqueAtual { get; set; }
        public bool Ativo { get; set; }
        
        public override string ToString()
        {
            return $"{Nome} - R$ {Preco:F2} ({Categoria}) - Estoque: {EstoqueAtual}";
        }
    }
    
    class ExemploLINQ
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== LINQ (Language Integrated Query) ===");
            
            // DADOS PARA EXEMPLOS
            List<int> numeros = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            
            List<string> nomes = new List<string> 
            { 
                "Ana", "Bruno", "Carlos", "Diana", "Eduardo", 
                "Fernanda", "Gabriel", "Helena", "Igor", "Juliana" 
            };
            
            List<Produto> produtos = new List<Produto>
            {
                new Produto { Id = 1, Nome = "Notebook", Preco = 2500.00m, Categoria = "Eletrônicos", EstoqueAtual = 5, Ativo = true },
                new Produto { Id = 2, Nome = "Mouse", Preco = 50.00m, Categoria = "Eletrônicos", EstoqueAtual = 20, Ativo = true },
                new Produto { Id = 3, Nome = "Livro C#", Preco = 80.00m, Categoria = "Livros", EstoqueAtual = 10, Ativo = true },
                new Produto { Id = 4, Nome = "Cadeira", Preco = 300.00m, Categoria = "Móveis", EstoqueAtual = 0, Ativo = false },
                new Produto { Id = 5, Nome = "Teclado", Preco = 120.00m, Categoria = "Eletrônicos", EstoqueAtual = 15, Ativo = true },
                new Produto { Id = 6, Nome = "Mesa", Preco = 500.00m, Categoria = "Móveis", EstoqueAtual = 3, Ativo = true },
                new Produto { Id = 7, Nome = "Livro Java", Preco = 75.00m, Categoria = "Livros", EstoqueAtual = 8, Ativo = true }
            };
            
            // 1. WHERE - FILTROS
            Console.WriteLine("\n1. WHERE - FILTROS:");
            
            var numerosPares = numeros.Where(n => n % 2 == 0);
            Console.WriteLine($"Números pares: [{string.Join(", ", numerosPares)}]");
            
            var nomesComA = nomes.Where(nome => nome.StartsWith("A"));
            Console.WriteLine($"Nomes que começam com 'A': [{string.Join(", ", nomesComA)}]");
            
            var produtosAtivos = produtos.Where(p => p.Ativo && p.EstoqueAtual > 0);
            Console.WriteLine("\nProdutos ativos em estoque:");
            foreach (var produto in produtosAtivos)
            {
                Console.WriteLine($"  - {produto}");
            }
            
            // 2. SELECT - PROJEÇÕES
            Console.WriteLine("\n2. SELECT - PROJEÇÕES:");
            
            var quadrados = numeros.Select(n => n * n);
            Console.WriteLine($"Quadrados: [{string.Join(", ", quadrados)}]");
            
            var nomesMaiusculos = nomes.Select(nome => nome.ToUpper());
            Console.WriteLine($"Nomes em maiúsculo: [{string.Join(", ", nomesMaiusculos)}]");
            
            var nomesProdutos = produtos.Select(p => p.Nome);
            Console.WriteLine($"Apenas nomes dos produtos: [{string.Join(", ", nomesProdutos)}]");
            
            // Projeção em objeto anônimo
            var resumoProdutos = produtos.Select(p => new { 
                p.Nome, 
                p.Preco, 
                Disponivel = p.EstoqueAtual > 0 
            });
            
            Console.WriteLine("\nResumo dos produtos:");
            foreach (var resumo in resumoProdutos)
            {
                Console.WriteLine($"  - {resumo.Nome}: R$ {resumo.Preco:F2} - Disponível: {resumo.Disponivel}");
            }
            
            // 3. ORDERBY - ORDENAÇÃO
            Console.WriteLine("\n3. ORDERBY - ORDENAÇÃO:");
            
            var nomesOrdenados = nomes.OrderBy(nome => nome);
            Console.WriteLine($"Nomes em ordem alfabética: [{string.Join(", ", nomesOrdenados)}]");
            
            var produtosPorPreco = produtos.OrderBy(p => p.Preco);
            Console.WriteLine("\nProdutos por preço (crescente):");
            foreach (var produto in produtosPorPreco)
            {
                Console.WriteLine($"  - {produto}");
            }
            
            var produtosPorPrecoDesc = produtos.OrderByDescending(p => p.Preco);
            Console.WriteLine("\nProdutos por preço (decrescente):");
            foreach (var produto in produtosPorPrecoDesc.Take(3))
            {
                Console.WriteLine($"  - {produto}");
            }
            
            // 4. GROUPBY - AGRUPAMENTO
            Console.WriteLine("\n4. GROUPBY - AGRUPAMENTO:");
            
            var produtosPorCategoria = produtos.GroupBy(p => p.Categoria);
            
            Console.WriteLine("Produtos agrupados por categoria:");
            foreach (var grupo in produtosPorCategoria)
            {
                Console.WriteLine($"\n  {grupo.Key}:");
                foreach (var produto in grupo)
                {
                    Console.WriteLine($"    - {produto.Nome} (R$ {produto.Preco:F2})");
                }
            }
            
            // 5. AGREGAÇÕES
            Console.WriteLine("\n5. AGREGAÇÕES:");
            
            int totalNumeros = numeros.Count();
            int somaNumeros = numeros.Sum();
            double mediaNumeros = numeros.Average();
            int menorNumero = numeros.Min();
            int maiorNumero = numeros.Max();
            
            Console.WriteLine($"Total de números: {totalNumeros}");
            Console.WriteLine($"Soma: {somaNumeros}");
            Console.WriteLine($"Média: {mediaNumeros:F2}");
            Console.WriteLine($"Menor: {menorNumero}");
            Console.WriteLine($"Maior: {maiorNumero}");
            
            decimal precoMedio = produtos.Average(p => p.Preco);
            decimal precoMinimo = produtos.Min(p => p.Preco);
            decimal precoMaximo = produtos.Max(p => p.Preco);
            int totalEstoque = produtos.Sum(p => p.EstoqueAtual);
            
            Console.WriteLine($"\nPreço médio dos produtos: R$ {precoMedio:F2}");
            Console.WriteLine($"Preço mínimo: R$ {precoMinimo:F2}");
            Console.WriteLine($"Preço máximo: R$ {precoMaximo:F2}");
            Console.WriteLine($"Total em estoque: {totalEstoque} itens");
            
            // 6. MÉTODOS DE TESTE
            Console.WriteLine("\n6. MÉTODOS DE TESTE:");
            
            bool existeNumeroMaiorQue5 = numeros.Any(n => n > 5);
            Console.WriteLine($"Existe número maior que 5: {existeNumeroMaiorQue5}");
            
            bool todosMenoresQue20 = numeros.All(n => n < 20);
            Console.WriteLine($"Todos são menores que 20: {todosMenoresQue20}");
            
            bool existeProdutoCaroActive = produtos.Any(p => p.Preco > 1000 && p.Ativo);
            Console.WriteLine($"Existe produto caro ativo: {existeProdutoCaroActive}");
            
            // 7. FIRST, LAST, SINGLE
            Console.WriteLine("\n7. FIRST, LAST, SINGLE:");
            
            string primeiroNome = nomes.First();
            string ultimoNome = nomes.Last();
            string nomeComC = nomes.First(nome => nome.StartsWith("C"));
            
            Console.WriteLine($"Primeiro nome: {primeiroNome}");
            Console.WriteLine($"Último nome: {ultimoNome}");
            Console.WriteLine($"Primeiro nome com C: {nomeComC}");
            
            // FirstOrDefault para evitar exceções
            string nomeComZ = nomes.FirstOrDefault(nome => nome.StartsWith("Z"));
            Console.WriteLine($"Primeiro nome com Z: {nomeComZ ?? "Não encontrado"}");
            
            // 8. TAKE, SKIP
            Console.WriteLine("\n8. TAKE, SKIP:");
            
            var primeiros3 = nomes.Take(3);
            var ultimos3 = nomes.Skip(nomes.Count - 3);
            var meio = nomes.Skip(3).Take(4);
            
            Console.WriteLine($"Primeiros 3: [{string.Join(", ", primeiros3)}]");
            Console.WriteLine($"Últimos 3: [{string.Join(", ", ultimos3)}]");
            Console.WriteLine($"Do meio: [{string.Join(", ", meio)}]");
            
            // 9. CONSULTA COMPLEXA (MÉTODO CHAIN)
            Console.WriteLine("\n9. CONSULTA COMPLEXA:");
            
            var consulta = produtos
                .Where(p => p.Ativo && p.EstoqueAtual > 0)
                .OrderByDescending(p => p.Preco)
                .Select(p => new { 
                    p.Nome, 
                    PrecoFormatado = $"R$ {p.Preco:F2}",
                    p.Categoria 
                })
                .Take(3);
            
            Console.WriteLine("Top 3 produtos mais caros em estoque:");
            foreach (var item in consulta)
            {
                Console.WriteLine($"  - {item.Nome} ({item.PrecoFormatado}) - {item.Categoria}");
            }
            
            // 10. SINTAXE DE CONSULTA (Query Syntax)
            Console.WriteLine("\n10. SINTAXE DE CONSULTA:");
            
            var consultaQuery = from p in produtos
                               where p.Categoria == "Eletrônicos" && p.Ativo
                               orderby p.Preco descending
                               select new { p.Nome, p.Preco };
            
            Console.WriteLine("Eletrônicos ordenados por preço (sintaxe de consulta):");
            foreach (var item in consultaQuery)
            {
                Console.WriteLine($"  - {item.Nome}: R$ {item.Preco:F2}");
            }
            
            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }
    }
}