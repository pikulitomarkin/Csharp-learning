using System;
using System.Collections.Generic;

namespace AprendizadoCSharp.Colecoes
{
    class ExemploDicionarios
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== DICIONÁRIOS (Dictionary<TKey, TValue>) ===");
            
            // CRIANDO DICIONÁRIOS
            Console.WriteLine("\n1. CRIANDO DICIONÁRIOS:");
            
            // Dicionário vazio
            Dictionary<string, int> idades = new Dictionary<string, int>();
            
            // Dicionário com inicialização
            Dictionary<string, string> capitais = new Dictionary<string, string>
            {
                { "Brasil", "Brasília" },
                { "França", "Paris" },
                { "Japão", "Tóquio" },
                { "Reino Unido", "Londres" }
            };
            
            // Dicionário de produtos e preços
            Dictionary<int, string> produtos = new Dictionary<int, string>
            {
                [1001] = "Notebook",
                [1002] = "Mouse",
                [1003] = "Teclado",
                [1004] = "Monitor"
            };
            
            // ADICIONANDO ELEMENTOS
            Console.WriteLine("\n2. ADICIONANDO ELEMENTOS:");
            
            idades.Add("Ana", 25);
            idades.Add("Bruno", 30);
            idades.Add("Carlos", 28);
            idades["Diana"] = 22; // Forma alternativa de adicionar
            
            Console.WriteLine("Idades adicionadas:");
            foreach (var item in idades)
            {
                Console.WriteLine($"  {item.Key}: {item.Value} anos");
            }
            
            // ACESSANDO ELEMENTOS
            Console.WriteLine("\n3. ACESSANDO ELEMENTOS:");
            
            Console.WriteLine("Capitais dos países:");
            foreach (KeyValuePair<string, string> capital in capitais)
            {
                Console.WriteLine($"  {capital.Key}: {capital.Value}");
            }
            
            // Acessando valor específico
            if (capitais.ContainsKey("Brasil"))
            {
                Console.WriteLine($"\nCapital do Brasil: {capitais["Brasil"]}");
            }
            
            // Forma segura de acessar (TryGetValue)
            if (capitais.TryGetValue("França", out string capitalFranca))
            {
                Console.WriteLine($"Capital da França: {capitalFranca}");
            }
            
            // MODIFICANDO ELEMENTOS
            Console.WriteLine("\n4. MODIFICANDO ELEMENTOS:");
            
            idades["Ana"] = 26; // Modifica a idade da Ana
            Console.WriteLine($"Nova idade da Ana: {idades["Ana"]}");
            
            // VERIFICANDO EXISTÊNCIA
            Console.WriteLine("\n5. VERIFICANDO EXISTÊNCIA:");
            
            string nomeProcurado = "Bruno";
            if (idades.ContainsKey(nomeProcurado))
            {
                Console.WriteLine($"{nomeProcurado} está no dicionário com {idades[nomeProcurado]} anos");
            }
            
            int idadeProcurada = 30;
            if (idades.ContainsValue(idadeProcurada))
            {
                Console.WriteLine($"Alguém tem {idadeProcurada} anos");
            }
            
            // REMOVENDO ELEMENTOS
            Console.WriteLine("\n6. REMOVENDO ELEMENTOS:");
            
            Console.WriteLine($"Total antes da remoção: {idades.Count}");
            idades.Remove("Carlos");
            Console.WriteLine($"Total após remover Carlos: {idades.Count}");
            
            // ITERANDO DE DIFERENTES FORMAS
            Console.WriteLine("\n7. DIFERENTES FORMAS DE ITERAR:");
            
            Console.WriteLine("Apenas as chaves:");
            foreach (string nome in idades.Keys)
            {
                Console.WriteLine($"  - {nome}");
            }
            
            Console.WriteLine("\nApenas os valores:");
            foreach (int idade in idades.Values)
            {
                Console.WriteLine($"  - {idade}");
            }
            
            Console.WriteLine("\nChave e valor separadamente:");
            foreach (var item in idades)
            {
                Console.WriteLine($"  {item.Key} → {item.Value}");
            }
            
            // EXEMPLO PRÁTICO: CONTADOR DE PALAVRAS
            Console.WriteLine("\n8. EXEMPLO PRÁTICO - CONTADOR DE PALAVRAS:");
            
            string frase = "o gato subiu no telhado o gato desceu do telhado";
            string[] palavras = frase.Split(' ');
            
            Dictionary<string, int> contadorPalavras = new Dictionary<string, int>();
            
            foreach (string palavra in palavras)
            {
                if (contadorPalavras.ContainsKey(palavra))
                {
                    contadorPalavras[palavra]++;
                }
                else
                {
                    contadorPalavras[palavra] = 1;
                }
            }
            
            Console.WriteLine($"Frase: \"{frase}\"");
            Console.WriteLine("Contagem de palavras:");
            foreach (var item in contadorPalavras)
            {
                Console.WriteLine($"  '{item.Key}': {item.Value} vez(es)");
            }
            
            // DICIONÁRIO ANINHADO
            Console.WriteLine("\n9. DICIONÁRIO ANINHADO:");
            
            Dictionary<string, Dictionary<string, object>> funcionarios = 
                new Dictionary<string, Dictionary<string, object>>
                {
                    ["F001"] = new Dictionary<string, object>
                    {
                        ["Nome"] = "João Silva",
                        ["Idade"] = 30,
                        ["Salario"] = 5000.00,
                        ["Ativo"] = true
                    },
                    ["F002"] = new Dictionary<string, object>
                    {
                        ["Nome"] = "Maria Santos",
                        ["Idade"] = 28,
                        ["Salario"] = 5500.00,
                        ["Ativo"] = true
                    }
                };
            
            Console.WriteLine("Dados dos funcionários:");
            foreach (var funcionario in funcionarios)
            {
                Console.WriteLine($"\nID: {funcionario.Key}");
                foreach (var dadosFuncionario in funcionario.Value)
                {
                    Console.WriteLine($"  {dadosFuncionario.Key}: {dadosFuncionario.Value}");
                }
            }
            
            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }
    }
}