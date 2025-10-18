using System;

namespace AprendizadoCSharp.Fundamentos
{
    class Operadores
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== OPERADORES ARITMÉTICOS ===");
            int a = 10, b = 3;
            
            Console.WriteLine($"a = {a}, b = {b}");
            Console.WriteLine($"Soma: {a} + {b} = {a + b}");
            Console.WriteLine($"Subtração: {a} - {b} = {a - b}");
            Console.WriteLine($"Multiplicação: {a} * {b} = {a * b}");
            Console.WriteLine($"Divisão: {a} / {b} = {a / b}");
            Console.WriteLine($"Divisão decimal: {a} / {b} = {(double)a / b:F2}");
            Console.WriteLine($"Resto (módulo): {a} % {b} = {a % b}");
            
            Console.WriteLine("\n=== OPERADORES DE COMPARAÇÃO ===");
            Console.WriteLine($"{a} == {b}: {a == b}");
            Console.WriteLine($"{a} != {b}: {a != b}");
            Console.WriteLine($"{a} > {b}: {a > b}");
            Console.WriteLine($"{a} < {b}: {a < b}");
            Console.WriteLine($"{a} >= {b}: {a >= b}");
            Console.WriteLine($"{a} <= {b}: {a <= b}");
            
            Console.WriteLine("\n=== OPERADORES LÓGICOS ===");
            bool x = true, y = false;
            Console.WriteLine($"x = {x}, y = {y}");
            Console.WriteLine($"x && y (E): {x && y}");
            Console.WriteLine($"x || y (OU): {x || y}");
            Console.WriteLine($"!x (NÃO): {!x}");
            
            Console.WriteLine("\n=== OPERADORES DE INCREMENTO ===");
            int contador = 5;
            Console.WriteLine($"Valor inicial: {contador}");
            Console.WriteLine($"Pré-incremento: {++contador}");
            Console.WriteLine($"Pós-incremento: {contador++}");
            Console.WriteLine($"Valor final: {contador}");
            
            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }
    }
}