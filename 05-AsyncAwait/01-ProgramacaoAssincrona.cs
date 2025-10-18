using System;
using System.Threading;
using System.Threading.Tasks;
using System.Net.Http;
using System.Collections.Generic;

namespace AprendizadoCSharp.AsyncAwait
{
    class ExemploAsyncAwait
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("=== PROGRAMAÇÃO ASSÍNCRONA (ASYNC/AWAIT) ===");
            
            // 1. EXEMPLO BÁSICO
            Console.WriteLine("\n1. EXEMPLO BÁSICO:");
            
            Console.WriteLine("Iniciando operação assíncrona...");
            await ExemploBasico();
            Console.WriteLine("Operação assíncrona concluída!");
            
            // 2. MÚLTIPLAS TAREFAS EM PARALELO
            Console.WriteLine("\n2. MÚLTIPLAS TAREFAS EM PARALELO:");
            await ExemploTarefasParalelas();
            
            // 3. TRATAMENTO DE EXCEÇÕES
            Console.WriteLine("\n3. TRATAMENTO DE EXCEÇÕES:");
            await ExemploTratamentoExcecoes();
            
            // 4. TIMEOUT E CANCELAMENTO
            Console.WriteLine("\n4. TIMEOUT E CANCELAMENTO:");
            await ExemploCancelamento();
            
            // 5. EXEMPLO PRÁTICO - DOWNLOAD DE DADOS
            Console.WriteLine("\n5. EXEMPLO PRÁTICO - SIMULAÇÃO DE DOWNLOADS:");
            await ExemploDownloads();
            
            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }
        
        // Método assíncrono básico
        static async Task ExemploBasico()
        {
            Console.WriteLine("  Fazendo algo que demora...");
            
            // Simula uma operação que demora 2 segundos
            await Task.Delay(2000);
            
            Console.WriteLine("  Operação concluída após 2 segundos!");
        }
        
        // Método que retorna valor
        static async Task<string> BuscarDadosAsync(string fonte, int tempoMs)
        {
            Console.WriteLine($"  Iniciando busca em: {fonte}");
            
            // Simula tempo de busca
            await Task.Delay(tempoMs);
            
            Console.WriteLine($"  Dados de {fonte} obtidos!");
            return $"Dados de {fonte}";
        }
        
        // Múltiplas tarefas em paralelo
        static async Task ExemploTarefasParalelas()
        {
            var inicioTempo = DateTime.Now;
            
            // Executa tarefas em paralelo
            Task<string> tarefa1 = BuscarDadosAsync("Banco de Dados", 1000);
            Task<string> tarefa2 = BuscarDadosAsync("API Externa", 1500);
            Task<string> tarefa3 = BuscarDadosAsync("Cache", 500);
            
            // Aguarda todas as tarefas terminarem
            string[] resultados = await Task.WhenAll(tarefa1, tarefa2, tarefa3);
            
            var tempoTotal = DateTime.Now - inicioTempo;
            
            Console.WriteLine($"  Resultados obtidos em {tempoTotal.TotalMilliseconds:F0}ms:");
            foreach (string resultado in resultados)
            {
                Console.WriteLine($"    - {resultado}");
            }
        }
        
        // Método que pode gerar exceção
        static async Task<int> OperacaoComRiscoAsync(bool deveGerar)
        {
            await Task.Delay(1000);
            
            if (deveGerar)
            {
                throw new InvalidOperationException("Erro simulado!");
            }
            
            return 42;
        }
        
        // Tratamento de exceções
        static async Task ExemploTratamentoExcecoes()
        {
            // Operação bem-sucedida
            try
            {
                int resultado = await OperacaoComRiscoAsync(false);
                Console.WriteLine($"  Operação bem-sucedida: {resultado}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  Erro capturado: {ex.Message}");
            }
            
            // Operação com erro
            try
            {
                int resultado = await OperacaoComRiscoAsync(true);
                Console.WriteLine($"  Resultado: {resultado}");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"  Erro capturado: {ex.Message}");
            }
        }
        
        // Operação longa que pode ser cancelada
        static async Task OperacaoLongaAsync(CancellationToken token)
        {
            for (int i = 1; i <= 10; i++)
            {
                // Verifica se foi solicitado cancelamento
                token.ThrowIfCancellationRequested();
                
                Console.WriteLine($"    Processando item {i}/10...");
                await Task.Delay(300, token);
            }
        }
        
        // Exemplo de cancelamento
        static async Task ExemploCancelamento()
        {
            using (var cts = new CancellationTokenSource())
            {
                // Cancela automaticamente após 2 segundos
                cts.CancelAfter(TimeSpan.FromSeconds(2));
                
                try
                {
                    Console.WriteLine("  Iniciando operação longa...");
                    await OperacaoLongaAsync(cts.Token);
                    Console.WriteLine("  Operação concluída!");
                }
                catch (OperationCanceledException)
                {
                    Console.WriteLine("  Operação foi cancelada!");
                }
            }
        }
        
        // Simula download de arquivo
        static async Task<string> DownloadArquivoAsync(string nomeArquivo, int tamanhoMB)
        {
            Console.WriteLine($"    Iniciando download: {nomeArquivo} ({tamanhoMB}MB)");
            
            // Simula download com progresso
            for (int progresso = 0; progresso <= 100; progresso += 20)
            {
                await Task.Delay(tamanhoMB * 100); // Mais tempo para arquivos maiores
                
                if (progresso < 100)
                {
                    Console.WriteLine($"      {nomeArquivo}: {progresso}%");
                }
            }
            
            Console.WriteLine($"    ✓ Download concluído: {nomeArquivo}");
            return $"Conteúdo de {nomeArquivo}";
        }
        
        // Exemplo prático com downloads
        static async Task ExemploDownloads()
        {
            var inicioTempo = DateTime.Now;
            
            // Lista de downloads para fazer
            var downloads = new List<Task<string>>
            {
                DownloadArquivoAsync("documento.pdf", 2),
                DownloadArquivoAsync("imagem.jpg", 1),
                DownloadArquivoAsync("video.mp4", 5),
                DownloadArquivoAsync("arquivo.zip", 3)
            };
            
            Console.WriteLine("  Iniciando downloads simultâneos...");
            
            // Processa downloads conforme são concluídos
            while (downloads.Count > 0)
            {
                Task<string> downloadConcluido = await Task.WhenAny(downloads);
                downloads.Remove(downloadConcluido);
                
                string resultado = await downloadConcluido;
                Console.WriteLine($"  📁 Arquivo salvo: {resultado}");
            }
            
            var tempoTotal = DateTime.Now - inicioTempo;
            Console.WriteLine($"  Todos os downloads concluídos em {tempoTotal.TotalSeconds:F1} segundos!");
        }
        
        // Exemplo de Task.Run para operações CPU-intensivas
        static async Task<long> CalculoIntensivo(int numero)
        {
            return await Task.Run(() =>
            {
                Console.WriteLine($"    Calculando fatorial de {numero}...");
                
                long resultado = 1;
                for (int i = 1; i <= numero; i++)
                {
                    resultado *= i;
                    Thread.Sleep(10); // Simula trabalho intensivo
                }
                
                return resultado;
            });
        }
    }
}