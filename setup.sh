#!/bin/bash

echo "🚀 Script de Configuração do Ambiente C#"
echo "========================================"

# Verificar se o Homebrew está instalado
if ! command -v brew &> /dev/null; then
    echo "📦 Instalando Homebrew..."
    /bin/bash -c "$(curl -fsSL https://raw.githubusercontent.com/Homebrew/install/HEAD/install.sh)"
    
    # Adicionar Homebrew ao PATH
    echo 'eval "$(/opt/homebrew/bin/brew shellenv)"' >> ~/.zprofile
    eval "$(/opt/homebrew/bin/brew shellenv)"
else
    echo "✅ Homebrew já está instalado"
fi

# Instalar .NET SDK
echo "🔧 Instalando .NET SDK..."
brew install --cask dotnet

# Verificar instalação
echo "✅ Verificando instalação..."
dotnet --version

echo ""
echo "🎉 Configuração concluída!"
echo "Agora você pode executar os exemplos C# com 'dotnet run'"