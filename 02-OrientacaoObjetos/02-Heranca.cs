using System;

namespace AprendizadoCSharp.OrientacaoObjetos
{
    // Classe base (pai)
    public class Animal
    {
        public string Nome { get; set; }
        public int Idade { get; set; }
        public string Especie { get; set; }
        
        public Animal(string nome, int idade, string especie)
        {
            Nome = nome;
            Idade = idade;
            Especie = especie;
        }
        
        // Método virtual pode ser sobrescrito nas classes filhas
        public virtual void EmitirSom()
        {
            Console.WriteLine($"{Nome} faz algum som...");
        }
        
        public virtual void Dormir()
        {
            Console.WriteLine($"{Nome} está dormindo...");
        }
        
        public void ApresentarSe()
        {
            Console.WriteLine($"Eu sou {Nome}, um(a) {Especie} de {Idade} anos.");
        }
    }
    
    // Classe filha (herda de Animal)
    public class Cachorro : Animal
    {
        public string Raca { get; set; }
        
        public Cachorro(string nome, int idade, string raca) 
            : base(nome, idade, "Cachorro") // Chama o construtor da classe pai
        {
            Raca = raca;
        }
        
        // Sobrescreve o método da classe pai
        public override void EmitirSom()
        {
            Console.WriteLine($"{Nome} faz: Au au au!");
        }
        
        // Método específico da classe Cachorro
        public void Brincar()
        {
            Console.WriteLine($"{Nome} está brincando e balançando o rabo!");
        }
        
        public void BuscarObjeto(string objeto)
        {
            Console.WriteLine($"{Nome} foi buscar o(a) {objeto}!");
        }
    }
    
    // Outra classe filha
    public class Gato : Animal
    {
        public bool TemPedigree { get; set; }
        
        public Gato(string nome, int idade, bool temPedigree) 
            : base(nome, idade, "Gato")
        {
            TemPedigree = temPedigree;
        }
        
        public override void EmitirSom()
        {
            Console.WriteLine($"{Nome} faz: Miau miau!");
        }
        
        public void Ronronar()
        {
            Console.WriteLine($"{Nome} está ronronando de prazer...");
        }
        
        public void SubirEmArvore()
        {
            Console.WriteLine($"{Nome} subiu na árvore com agilidade!");
        }
    }
    
    // Mais uma classe filha
    public class Passaro : Animal
    {
        public bool PodeVoar { get; set; }
        
        public Passaro(string nome, int idade, bool podeVoar) 
            : base(nome, idade, "Pássaro")
        {
            PodeVoar = podeVoar;
        }
        
        public override void EmitirSom()
        {
            Console.WriteLine($"{Nome} faz: Piu piu piu!");
        }
        
        public void Voar()
        {
            if (PodeVoar)
            {
                Console.WriteLine($"{Nome} está voando livremente!");
            }
            else
            {
                Console.WriteLine($"{Nome} não consegue voar...");
            }
        }
    }
    
    class ExemploHeranca
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== HERANÇA ===");
            
            // Criando diferentes animais
            Console.WriteLine("\n1. CRIANDO ANIMAIS:");
            
            Cachorro dog = new Cachorro("Rex", 3, "Golden Retriever");
            Gato cat = new Gato("Mimi", 2, true);
            Passaro bird = new Passaro("Canário", 1, true);
            
            // Todos podem usar métodos da classe base
            Console.WriteLine("\n2. MÉTODOS DA CLASSE BASE:");
            dog.ApresentarSe();
            cat.ApresentarSe();
            bird.ApresentarSe();
            
            // Cada um tem seu próprio som (polimorfismo)
            Console.WriteLine("\n3. POLIMORFISMO - SONS DIFERENTES:");
            dog.EmitirSom();
            cat.EmitirSom();
            bird.EmitirSom();
            
            // Métodos específicos de cada classe
            Console.WriteLine("\n4. MÉTODOS ESPECÍFICOS:");
            
            Console.WriteLine("\nCachorro:");
            dog.Brincar();
            dog.BuscarObjeto("bolinha");
            
            Console.WriteLine("\nGato:");
            cat.Ronronar();
            cat.SubirEmArvore();
            
            Console.WriteLine("\nPássaro:");
            bird.Voar();
            
            // Demonstrando polimorfismo com array
            Console.WriteLine("\n5. POLIMORFISMO COM ARRAY:");
            Animal[] animais = { dog, cat, bird };
            
            Console.WriteLine("Todos os animais fazendo som:");
            foreach (Animal animal in animais)
            {
                animal.EmitirSom(); // Chama o método específico de cada classe
            }
            
            Console.WriteLine("\nTodos dormindo:");
            foreach (Animal animal in animais)
            {
                animal.Dormir();
            }
            
            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }
    }
}