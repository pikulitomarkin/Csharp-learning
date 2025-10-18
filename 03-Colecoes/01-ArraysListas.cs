using System;
using System.Collections.Generic;

namespace AprendizadoCSharp.Colecoes
{
    class ExemploArraysListas
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== ARRAYS E LISTAS ===");
            
            // ARRAYS
            Console.WriteLine("\n1. ARRAYS:");
            
            // Declaração e inicialização de arrays
            int[] numeros = { 10, 20, 30, 40, 50 };
            string[] frutas = new string[4] { "Maçã", "Banana", "Laranja", "Uva" };
            
            Console.WriteLine("Array de números:");
            for (int i = 0; i < numeros.Length; i++)
            {
                Console.WriteLine($"  Índice {i}: {numeros[i]}");
            }
            
            Console.WriteLine("\nArray de frutas:");
            foreach (string fruta in frutas)
            {
                Console.WriteLine($"  - {fruta}");
            }
            
            // Modificando valores do array
            Console.WriteLine("\n2. MODIFICANDO ARRAYS:");
            numeros[0] = 100;
            frutas[3] = "Manga";
            
            Console.WriteLine($"Primeiro número modificado: {numeros[0]}");
            Console.WriteLine($"Última fruta modificada: {frutas[3]}");
            
            // LISTAS
            Console.WriteLine("\n3. LISTAS (List<T>):");
            
            // Criando listas
            List<string> nomes = new List<string>();
            List<int> idades = new List<int> { 25, 30, 22, 28 };
            
            // Adicionando elementos
            nomes.Add("Ana");
            nomes.Add("Carlos");
            nomes.Add("Beatriz");
            nomes.Add("Daniel");
            
            Console.WriteLine("Lista de nomes:");
            for (int i = 0; i < nomes.Count; i++)
            {
                Console.WriteLine($"  {i + 1}. {nomes[i]}");
            }
            
            Console.WriteLine("\nLista de idades:");
            foreach (int idade in idades)
            {
                Console.WriteLine($"  - {idade} anos");
            }
            
            // Operações com listas
            Console.WriteLine("\n4. OPERAÇÕES COM LISTAS:");
            
            // Inserindo em posição específica
            nomes.Insert(1, "Eduardo");
            Console.WriteLine($"Inseriu Eduardo na posição 1: {string.Join(", ", nomes)}");
            
            // Removendo elementos
            nomes.Remove("Carlos");
            Console.WriteLine($"Removeu Carlos: {string.Join(", ", nomes)}");
            
            nomes.RemoveAt(0);
            Console.WriteLine($"Removeu o primeiro: {string.Join(", ", nomes)}");
            
            // Verificando se contém
            bool contemBeatriz = nomes.Contains("Beatriz");
            Console.WriteLine($"Contém 'Beatriz': {contemBeatriz}");
            
            // Encontrando índice
            int indiceDaniel = nomes.IndexOf("Daniel");
            Console.WriteLine($"Índice de 'Daniel': {indiceDaniel}");
            
            // Contando elementos
            Console.WriteLine($"Total de nomes: {nomes.Count}");
            
            // ARRAYS MULTIDIMENSIONAIS
            Console.WriteLine("\n5. ARRAYS MULTIDIMENSIONAIS:");
            
            // Array bidimensional (matriz)
            int[,] matriz = {
                { 1, 2, 3 },
                { 4, 5, 6 },
                { 7, 8, 9 }
            };
            
            Console.WriteLine("Matriz 3x3:");
            for (int linha = 0; linha < 3; linha++)
            {
                for (int coluna = 0; coluna < 3; coluna++)
                {
                    Console.Write($"{matriz[linha, coluna]} ");
                }
                Console.WriteLine();
            }
            
            // Array de arrays (jagged array)
            int[][] triangulo = new int[3][];
            triangulo[0] = new int[1] { 1 };
            triangulo[1] = new int[2] { 1, 1 };
            triangulo[2] = new int[3] { 1, 2, 1 };
            
            Console.WriteLine("\nTriângulo de números:");
            for (int i = 0; i < triangulo.Length; i++)
            {
                for (int j = 0; j < triangulo[i].Length; j++)
                {
                    Console.Write($"{triangulo[i][j]} ");
                }
                Console.WriteLine();
            }
            
            // MÉTODOS ÚTEIS
            Console.WriteLine("\n6. MÉTODOS ÚTEIS:");
            
            int[] numerosDesordenados = { 5, 2, 8, 1, 9, 3 };
            Console.WriteLine($"Original: [{string.Join(", ", numerosDesordenados)}]");
            
            // Ordenando
            Array.Sort(numerosDesordenados);
            Console.WriteLine($"Ordenado: [{string.Join(", ", numerosDesordenados)}]");
            
            // Invertendo
            Array.Reverse(numerosDesordenados);
            Console.WriteLine($"Invertido: [{string.Join(", ", numerosDesordenados)}]");
            
            // Encontrando elementos
            int valorProcurado = 8;
            int indiceEncontrado = Array.IndexOf(numerosDesordenados, valorProcurado);
            Console.WriteLine($"Índice do valor {valorProcurado}: {indiceEncontrado}");
            
            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }
    }
}