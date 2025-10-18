# 🎓 Aprendizado de C# - Workspace Completo

Este workspace foi criado para ensinar C# de forma prática e estruturada, desde conceitos básicos até projetos completos.

## 📁 Estrutura do Projeto

```
📦 c sharp/
├── 📁 01-Fundamentos/           # Conceitos básicos da linguagem
│   ├── 01-HelloWorld.cs         # Primeiro programa
│   ├── 02-Variaveis.cs          # Tipos de dados e variáveis
│   ├── 03-Operadores.cs         # Operadores aritméticos, lógicos, etc.
│   ├── 04-EstruturasCondicionais.cs  # if, else, switch
│   └── 05-EstruturasRepeticao.cs     # for, while, foreach
│
├── 📁 02-OrientacaoObjetos/     # Programação orientada a objetos
│   ├── 01-ClassesObjetos.cs     # Classes, objetos, propriedades
│   └── 02-Heranca.cs            # Herança e polimorfismo
│
├── 📁 03-Colecoes/              # Estruturas de dados
│   ├── 01-ArraysListas.cs       # Arrays e List<T>
│   └── 02-Dicionarios.cs        # Dictionary<TKey, TValue>
│
├── 📁 04-LINQ/                  # Consultas em coleções
│   └── 01-ConsultasLINQ.cs      # Where, Select, OrderBy, GroupBy
│
├── 📁 05-AsyncAwait/            # Programação assíncrona
│   └── 01-ProgramacaoAssincrona.cs  # async, await, Task
│
└── 📁 06-ProjetosPraticos/      # Aplicações completas
    ├── 01-SistemaBiblioteca.cs  # Sistema de gerenciamento
    └── 02-ProgramaBiblioteca.cs # Interface do usuário
```

## 🚀 Como Começar

### 1. **Fundamentos** (Comece aqui!)
- Execute `01-HelloWorld.cs` para seu primeiro programa
- Aprenda sobre variáveis em `02-Variaveis.cs`
- Pratique operadores em `03-Operadores.cs`
- Domine estruturas condicionais e loops

### 2. **Orientação a Objetos**
- Crie suas primeiras classes
- Entenda herança e polimorfismo
- Aplique conceitos de encapsulamento

### 3. **Coleções de Dados**
- Trabalhe com arrays e listas
- Use dicionários para dados estruturados
- Aprenda métodos úteis de manipulação

### 4. **LINQ**
- Faça consultas poderosas em coleções
- Use filtros, ordenação e agrupamento
- Domine agregações (Count, Sum, Average)

### 5. **Programação Assíncrona**
- Entenda async/await
- Gerencie múltiplas tarefas
- Implemente cancelamento e timeouts

### 6. **Projeto Prático**
- Sistema completo de biblioteca
- Interface de usuário no console
- Aplicação de todos os conceitos

## 🛠️ Configuração Inicial

### 1. **Instalar Dependências**
```bash
# Instalar ferramentas de desenvolvimento (se necessário)
xcode-select --install

# Instalar .NET SDK
./setup.sh
```

### 2. **Configurar Git e GitHub**
```bash
# Configurar Git e fazer primeiro commit
./git-setup.sh
```

## 🎮 Como Executar os Exemplos

### Opção 1: Executar arquivo individual
```bash
# No terminal do VS Code
dotnet run --project "caminho/para/arquivo.cs"
```

### Opção 2: Usar o projeto principal
```bash
# Copiar código para Program.cs e executar
dotnet run
```

### Opção 3: Usar extensão C# do VS Code
1. Abra o arquivo `.cs`
2. Pressione `Ctrl+F5` ou `Cmd+F5`
3. Escolha "C#" se solicitado

## 🎯 Objetivos de Aprendizado

### ✅ **Fundamentos**
- [x] Sintaxe básica do C#
- [x] Tipos de dados primitivos
- [x] Estruturas de controle
- [x] Operadores e expressões

### ✅ **Orientação a Objetos**
- [x] Classes e objetos
- [x] Herança e polimorfismo
- [x] Encapsulamento
- [x] Construtores e métodos

### ✅ **Estruturas de Dados**
- [x] Arrays e coleções
- [x] Listas dinâmicas
- [x] Dicionários e mapas
- [x] Iteração e manipulação

### ✅ **Consultas LINQ**
- [x] Filtros e projeções
- [x] Ordenação e agrupamento
- [x] Agregações
- [x] Métodos de consulta

### ✅ **Programação Assíncrona**
- [x] Tasks e async/await
- [x] Paralelismo
- [x] Tratamento de exceções
- [x] Cancelamento

### ✅ **Projeto Prático**
- [x] Arquitetura de software
- [x] Modelos de dados
- [x] Lógica de negócio
- [x] Interface de usuário

## 📚 Recursos Adicionais

### **Documentação Oficial**
- [Microsoft C# Documentation](https://docs.microsoft.com/pt-br/dotnet/csharp/)
- [.NET API Reference](https://docs.microsoft.com/pt-br/dotnet/api/)

### **Ferramentas Recomendadas**
- **VS Code** com extensão C#
- **.NET SDK** (versão 6.0 ou superior)
- **Git** para controle de versão

### **Próximos Passos**
1. **ASP.NET Core** - Desenvolvimento web
2. **Entity Framework** - Acesso a dados
3. **Blazor** - Aplicações web com C#
4. **MAUI** - Aplicações multiplataforma
5. **Azure** - Cloud computing

## 🐛 Troubleshooting

### **Erro: 'dotnet' não reconhecido**
- Instale o [.NET SDK](https://dotnet.microsoft.com/download)
- Reinicie o terminal

### **Erro: Extensão C# não funciona**
- Instale a extensão "C#" oficial da Microsoft
- Certifique-se de que o .NET SDK está instalado

### **Problemas de encoding**
- Certifique-se de que os arquivos estão em UTF-8
- Configure o VS Code para UTF-8

## 💡 Dicas de Estudo

1. **Pratique Diariamente** - 30 minutos por dia
2. **Faça Experimentos** - Modifique os exemplos
3. **Leia Código** - Analise cada linha
4. **Crie Projetos** - Aplique o conhecimento
5. **Participe da Comunidade** - Fóruns e grupos

## 📞 Suporte

Se encontrar problemas ou tiver dúvidas:
1. Verifique a documentação oficial
2. Use o debugger do VS Code
3. Consulte Stack Overflow
4. Pratique com exemplos menores

## 🔄 Controle de Versão

### **Configurar Git**
```bash
# Executar script de configuração automática
./git-setup.sh
```

### **Comandos Git Úteis**
```bash
# Ver status dos arquivos
git status

# Adicionar alterações
git add .

# Fazer commit
git commit -m "Descrição das alterações"

# Enviar para GitHub
git push

# Ver histórico
git log --oneline
```

### **Contribuir para o Projeto**
1. Fork o repositório
2. Crie uma branch: `git checkout -b minha-feature`
3. Faça commit: `git commit -m "Nova feature"`
4. Push: `git push origin minha-feature`
5. Abra um Pull Request

---

**Boa sorte em sua jornada de aprendizado em C#! 🚀**

*Este workspace contém tudo que você precisa para ir do básico ao avançado em C#.*