# 🤝 Contribuindo para o Projeto de Aprendizado C#

Obrigado por seu interesse em contribuir! Este guia ajudará você a contribuir efetivamente.

## 🎯 Como Contribuir

### **📚 Melhorias nos Exemplos**
- Adicionar comentários explicativos
- Corrigir erros ou bugs
- Melhorar a clareza do código
- Adicionar novos exemplos práticos

### **📖 Documentação**
- Melhorar explicações no README
- Adicionar tutoriais específicos
- Traduzir conteúdo
- Criar guias de troubleshooting

### **🔧 Funcionalidades**
- Novos projetos práticos
- Exemplos de tecnologias específicas
- Ferramentas de automação
- Scripts de configuração

## 🚀 Processo de Contribuição

### 1. **Preparar Ambiente**
```bash
# Fork o repositório no GitHub
# Clone sua fork
git clone https://github.com/SEU_USUARIO/aprendizado-csharp.git
cd aprendizado-csharp

# Configurar remote upstream
git remote add upstream https://github.com/USUARIO_ORIGINAL/aprendizado-csharp.git

# Instalar dependências
./setup.sh
```

### 2. **Criar Branch**
```bash
# Atualizar main
git checkout main
git pull upstream main

# Criar nova branch
git checkout -b feature/nome-da-sua-feature
```

### 3. **Fazer Alterações**
- Siga as convenções de código existentes
- Adicione comentários explicativos
- Teste suas alterações
- Mantenha commits organizados

### 4. **Testar**
```bash
# Compilar projeto
dotnet build

# Executar exemplos modificados
dotnet run

# Verificar se não há erros
```

### 5. **Commit e Push**
```bash
# Adicionar alterações
git add .

# Commit com mensagem descritiva
git commit -m "✨ Adiciona exemplo de [funcionalidade]"

# Push para sua fork
git push origin feature/nome-da-sua-feature
```

### 6. **Pull Request**
1. Abra um Pull Request no GitHub
2. Descreva claramente as mudanças
3. Referencie issues relacionadas
4. Aguarde revisão

## 📋 Diretrizes

### **Código**
- Use nomes descritivos para variáveis e métodos
- Adicione comentários explicativos
- Siga as convenções C# padrão
- Mantenha exemplos simples e educativos

### **Commits**
Use emojis e seja descritivo:
- ✨ `:sparkles:` - Nova funcionalidade
- 🐛 `:bug:` - Correção de bug
- 📚 `:books:` - Documentação
- 🎨 `:art:` - Melhoria de código
- ⚡ `:zap:` - Performance
- 🔧 `:wrench:` - Configuração

### **Estrutura**
```
📁 NovaPasta/
├── 01-ExemploBasico.cs      # Conceito fundamental
├── 02-ExemploIntermediario.cs # Aplicação prática
├── 03-ExemploAvancado.cs    # Conceitos complexos
└── README.md                # Explicação da pasta
```

## 🎓 Tipos de Contribuição

### **Iniciante**
- Corrigir typos
- Melhorar comentários
- Adicionar exemplos simples
- Traduzir conteúdo

### **Intermediário**
- Novos exemplos de POO
- Exemplos de LINQ complexos
- Projetos práticos pequenos
- Melhorias na documentação

### **Avançado**
- Projetos práticos completos
- Integração com APIs
- Exemplos de performance
- Patterns e arquitetura

## 🔍 Revisão

### **Critérios**
- Código compila sem erros
- Exemplos são educativos
- Documentação está clara
- Segue convenções do projeto

### **Processo**
1. Revisão automática (se configurada)
2. Revisão manual por mantenedores
3. Feedback e sugestões
4. Aprovação e merge

## 🏆 Reconhecimento

Contribuidores serão:
- Listados no README
- Mencionados nos commits
- Reconhecidos na comunidade
- Convidados como mantenedores (contribuições significativas)

## 🤔 Dúvidas?

- Abra uma issue para discussão
- Entre em contato com mantenedores
- Participe das discussões existentes
- Consulte a documentação

## 📜 Código de Conduta

- Seja respeitoso com todos
- Mantenha discussões construtivas
- Ajude outros a aprender
- Celebrate o progresso de todos

---

**Obrigado por contribuir! Juntos tornamos o aprendizado de C# mais acessível! 🎉**