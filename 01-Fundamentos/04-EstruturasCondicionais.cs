using System;

namespace AprendizadoCSharp.Fundamentos
{
    class EstruturaCondicional
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== ESTRUTURAS CONDICIONAIS ===");
            
            // Exemplo 1: if simples
            Console.WriteLine("\n1. IF SIMPLES:");
            int idade = 18;
            
            if (idade >= 18)
            {
                Console.WriteLine($"Idade {idade}: Maior de idade");
            }
            
            // Exemplo 2: if-else
            Console.WriteLine("\n2. IF-ELSE:");
            int numero = 7;
            
            if (numero % 2 == 0)
            {
                Console.WriteLine($"{numero} é par");
            }
            else
            {
                Console.WriteLine($"{numero} é ímpar");
            }
            
            // Exemplo 3: if-else if-else
            Console.WriteLine("\n3. IF-ELSE IF-ELSE:");
            double nota = 8.5;
            
            if (nota >= 9.0)
            {
                Console.WriteLine($"Nota {nota}: Excelente!");
            }
            else if (nota >= 7.0)
            {
                Console.WriteLine($"Nota {nota}: Bom!");
            }
            else if (nota >= 5.0)
            {
                Console.WriteLine($"Nota {nota}: Regular");
            }
            else
            {
                Console.WriteLine($"Nota {nota}: Insuficiente");
            }
            
            // Exemplo 4: Switch
            Console.WriteLine("\n4. SWITCH:");
            int diaSemana = 3;
            string nomeDia;
            
            switch (diaSemana)
            {
                case 1:
                    nomeDia = "Segunda-feira";
                    break;
                case 2:
                    nomeDia = "Terça-feira";
                    break;
                case 3:
                    nomeDia = "Quarta-feira";
                    break;
                case 4:
                    nomeDia = "Quinta-feira";
                    break;
                case 5:
                    nomeDia = "Sexta-feira";
                    break;
                case 6:
                    nomeDia = "Sábado";
                    break;
                case 7:
                    nomeDia = "Domingo";
                    break;
                default:
                    nomeDia = "Dia inválido";
                    break;
            }
            
            Console.WriteLine($"Dia {diaSemana}: {nomeDia}");
            
            // Exemplo 5: Operador ternário
            Console.WriteLine("\n5. OPERADOR TERNÁRIO:");
            int valor = 15;
            string resultado = valor > 10 ? "Maior que 10" : "Menor ou igual a 10";
            Console.WriteLine($"Valor {valor}: {resultado}");
            
            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }
    }
}