#!/bin/bash

echo "🚀 Script de Configuração Git para Projeto C#"
echo "============================================="

# Verificar se o Git está funcionando
if ! git --version > /dev/null 2>&1; then
    echo "❌ Git não está funcionando. Execute 'xcode-select --install' primeiro."
    exit 1
fi

echo "✅ Git está funcionando!"

# Inicializar repositório se não existir
if [ ! -d ".git" ]; then
    echo "📂 Inicializando repositório Git..."
    git init
else
    echo "✅ Repositório Git já existe"
fi

# Configurar informações do usuário (se necessário)
if [ -z "$(git config user.name)" ]; then
    echo "⚙️  Configurando informações do usuário..."
    echo "Digite seu nome para o Git:"
    read -r git_name
    git config user.name "$git_name"
    
    echo "Digite seu email para o Git:"
    read -r git_email
    git config user.email "$git_email"
else
    echo "✅ Informações do usuário já configuradas"
    echo "   Nome: $(git config user.name)"
    echo "   Email: $(git config user.email)"
fi

# Adicionar todos os arquivos
echo "📁 Adicionando arquivos ao Git..."
git add .

# Fazer commit inicial
echo "💾 Fazendo commit inicial..."
git commit -m "🎓 Inicial: Workspace completo de aprendizado C#

✨ Estrutura criada:
- 01-Fundamentos: Hello World, variáveis, operadores, estruturas
- 02-OrientacaoObjetos: Classes, herança, polimorfismo  
- 03-Colecoes: Arrays, listas, dicionários
- 04-LINQ: Consultas em coleções
- 05-AsyncAwait: Programação assíncrona
- 06-ProjetosPraticos: Sistema de biblioteca completo

🛠️ Configurações:
- Projeto C# configurado (.csproj)
- Extensões VS Code instaladas
- Tasks de build configuradas
- Documentação completa (README.md)
- Script de instalação .NET SDK (setup.sh)
- Configuração Git automatizada (git-setup.sh)
- .gitignore para projetos C#
- Guia de contribuição (CONTRIBUTING.md)

📚 Recursos de aprendizado:
- Exemplos progressivos do básico ao avançado
- Projeto prático completo (Sistema de Biblioteca)
- Documentação detalhada com instruções
- Scripts de configuração automatizada"

echo ""
echo "🎉 Repositório Git configurado com sucesso!"
echo ""
echo "📋 Próximos passos para GitHub:"
echo "1. Crie um repositório no GitHub (https://github.com/new)"
echo "2. Execute: git remote add origin https://github.com/SEU_USUARIO/SEU_REPOSITORIO.git"
echo "3. Execute: git branch -M main"
echo "4. Execute: git push -u origin main"
echo ""
echo "Ou execute este script novamente após criar o repositório no GitHub!"

# Perguntar se quer configurar remote para GitHub
echo ""
echo "Você já criou um repositório no GitHub? (y/n)"
read -r github_ready

if [ "$github_ready" = "y" ] || [ "$github_ready" = "Y" ]; then
    echo "Digite a URL do seu repositório GitHub:"
    echo "(Exemplo: https://github.com/seuusuario/aprendizado-csharp.git)"
    read -r github_url
    
    if [ -n "$github_url" ]; then
        echo "🔗 Configurando remote origin..."
        git remote add origin "$github_url"
        
        echo "🚀 Configurando branch main..."
        git branch -M main
        
        echo "📤 Fazendo push para GitHub..."
        git push -u origin main
        
        echo "🎉 Projeto publicado no GitHub com sucesso!"
        echo "🌐 Acesse: $github_url"
    else
        echo "❌ URL não fornecida. Configure manualmente depois."
    fi
else
    echo "💡 Crie um repositório no GitHub primeiro, depois execute este script novamente!"
fi