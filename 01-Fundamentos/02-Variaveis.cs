using System;

namespace AprendizadoCSharp.Fundamentos
{
    class Variaveis
    {
        static void Main(string[] args)
        {
            // Tipos de dados básicos
            
            // Números inteiros
            int idade = 25;
            long populacao = 7800000000L;
            
            // Números decimais
            float altura = 1.75f;
            double peso = 70.5;
            decimal salario = 5000.00m;
            
            // Texto
            string nome = "João Silva";
            char inicial = 'J';
            
            // Lógico
            bool ativo = true;
            
            // Exibindo os valores
            Console.WriteLine("=== EXEMPLOS DE VARIÁVEIS ===");
            Console.WriteLine($"Nome: {nome}");
            Console.WriteLine($"Inicial: {inicial}");
            Console.WriteLine($"Idade: {idade} anos");
            Console.WriteLine($"Altura: {altura} metros");
            Console.WriteLine($"Peso: {peso} kg");
            Console.WriteLine($"Salário: R$ {salario:C}");
            Console.WriteLine($"População mundial: {populacao:N0}");
            Console.WriteLine($"Status ativo: {ativo}");
            
            // Demonstrando conversões
            Console.WriteLine("\n=== CONVERSÕES ===");
            string idadeTexto = idade.ToString();
            int idadeConvertida = int.Parse(idadeTexto);
            Console.WriteLine($"Idade como texto: '{idadeTexto}'");
            Console.WriteLine($"Convertido de volta: {idadeConvertida}");
            
            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }
    }
}