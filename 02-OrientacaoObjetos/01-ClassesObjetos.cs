using System;

namespace AprendizadoCSharp.OrientacaoObjetos
{
    // Classe simples representando uma Pessoa
    public class Pessoa
    {
        // Propriedades (campos privados com acesso público)
        public string Nome { get; set; }
        public int Idade { get; set; }
        public string Email { get; set; }
        
        // Construtores
        public Pessoa()
        {
            Nome = "Não informado";
            Idade = 0;
            Email = "Não informado";
        }
        
        public Pessoa(string nome, int idade)
        {
            Nome = nome;
            Idade = idade;
            Email = "Não informado";
        }
        
        public Pessoa(string nome, int idade, string email)
        {
            Nome = nome;
            Idade = idade;
            Email = email;
        }
        
        // Métodos
        public void ApresentarSe()
        {
            Console.WriteLine($"Olá! Meu nome é {Nome}, tenho {Idade} anos.");
            if (Email != "Não informado")
            {
                Console.WriteLine($"Meu email é: {Email}");
            }
        }
        
        public bool EhMaiorDeIdade()
        {
            return Idade >= 18;
        }
        
        public void FazerAniversario()
        {
            Idade++;
            Console.WriteLine($"{Nome} fez aniversário! Agora tem {Idade} anos.");
        }
        
        public string ObterResumo()
        {
            string status = EhMaiorDeIdade() ? "maior de idade" : "menor de idade";
            return $"{Nome} ({Idade} anos) - {status}";
        }
    }
    
    class ExemploClassesObjetos
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== CLASSES E OBJETOS ===");
            
            // Criando objetos usando diferentes construtores
            Console.WriteLine("\n1. CRIANDO OBJETOS:");
            
            Pessoa pessoa1 = new Pessoa();
            Console.WriteLine($"Pessoa 1: {pessoa1.ObterResumo()}");
            
            Pessoa pessoa2 = new Pessoa("Ana Silva", 25);
            Console.WriteLine($"Pessoa 2: {pessoa2.ObterResumo()}");
            
            Pessoa pessoa3 = new Pessoa("Carlos Santos", 17, "carlos@email.com");
            Console.WriteLine($"Pessoa 3: {pessoa3.ObterResumo()}");
            
            // Usando métodos
            Console.WriteLine("\n2. USANDO MÉTODOS:");
            pessoa2.ApresentarSe();
            
            Console.WriteLine();
            pessoa3.ApresentarSe();
            
            // Modificando propriedades
            Console.WriteLine("\n3. MODIFICANDO PROPRIEDADES:");
            pessoa1.Nome = "João Oliveira";
            pessoa1.Idade = 30;
            pessoa1.Email = "joao@email.com";
            
            Console.WriteLine("Após modificação:");
            pessoa1.ApresentarSe();
            
            // Fazendo aniversário
            Console.WriteLine("\n4. FAZENDO ANIVERSÁRIO:");
            pessoa3.FazerAniversario();
            Console.WriteLine($"Status atualizado: {pessoa3.ObterResumo()}");
            
            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }
    }
}