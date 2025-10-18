using System;

namespace AprendizadoCSharp.Fundamentos
{
    class EstruturaRepeticao
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== ESTRUTURAS DE REPETIÇÃO ===");
            
            // Exemplo 1: for
            Console.WriteLine("\n1. LOOP FOR:");
            Console.WriteLine("Contando de 1 a 5:");
            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine($"Contador: {i}");
            }
            
            // Exemplo 2: while
            Console.WriteLine("\n2. LOOP WHILE:");
            Console.WriteLine("Contagem regressiva:");
            int contador = 5;
            while (contador > 0)
            {
                Console.WriteLine($"Restam: {contador}");
                contador--;
            }
            Console.WriteLine("Fim!");
            
            // Exemplo 3: do-while
            Console.WriteLine("\n3. LOOP DO-WHILE:");
            Console.WriteLine("Executando pelo menos uma vez:");
            int numero = 0;
            do
            {
                Console.WriteLine($"Número: {numero}");
                numero++;
            } while (numero < 3);
            
            // Exemplo 4: foreach (com array)
            Console.WriteLine("\n4. LOOP FOREACH:");
            string[] frutas = { "Maçã", "Banana", "Laranja", "Uva" };
            Console.WriteLine("Lista de frutas:");
            foreach (string fruta in frutas)
            {
                Console.WriteLine($"- {fruta}");
            }
            
            // Exemplo 5: break e continue
            Console.WriteLine("\n5. BREAK E CONTINUE:");
            Console.WriteLine("Números de 1 a 10, pulando o 5 e parando no 8:");
            for (int i = 1; i <= 10; i++)
            {
                if (i == 5)
                {
                    Console.WriteLine("  (pulando o 5)");
                    continue; // Pula para a próxima iteração
                }
                
                if (i == 8)
                {
                    Console.WriteLine("  (parando no 8)");
                    break; // Sai do loop
                }
                
                Console.WriteLine($"Número: {i}");
            }
            
            // Exemplo 6: Loops aninhados
            Console.WriteLine("\n6. LOOPS ANINHADOS:");
            Console.WriteLine("Tabuada do 2 e 3:");
            for (int tabuada = 2; tabuada <= 3; tabuada++)
            {
                Console.WriteLine($"\nTabuada do {tabuada}:");
                for (int multiplicador = 1; multiplicador <= 5; multiplicador++)
                {
                    Console.WriteLine($"{tabuada} x {multiplicador} = {tabuada * multiplicador}");
                }
            }
            
            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }
    }
}