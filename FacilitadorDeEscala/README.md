# Facilitador de Escala

Aplicação **Blazor Server** (C#/.NET 8) que **sugere uma montagem de escala** para equipes de enfermagem,
respeitando:
- Máximo de **6 dias consecutivos** de trabalho
- **Pelo menos 1 folga a cada 7 dias**
- Preferências de folga (quando possível)
- **Última folga anterior** (para não ultrapassar 7 dias)

> **Observação:** este projeto **não usa banco de dados**. Ele foi feito para **sugerir** uma escala rapidamente
e exportar em **CSV** (compatível com Excel).

---

## 🚀 Como rodar **direto no navegador** (GitHub Codespaces)

1. Crie um repositório no GitHub e **envie todo o conteúdo deste `.zip`**.
2. No repositório, clique em **Code → Codespaces → Create codespace on main**.
3. Quando abrir o VS Code Web, abra um terminal (aba *Terminal*).
4. Rode:
   ```
   dotnet restore
   dotnet run
   ```
5. Clique no link de porta que o Codespaces mostrar (ex.: `https://*.github.dev`).

Pronto! A aplicação abrirá no navegador ✅

---

## 💻 Como rodar **localmente** (Windows/Mac/Linux)

1. Instale o **.NET 8 SDK**: https://dotnet.microsoft.com/download
2. Instale o **VS Code**: https://code.visualstudio.com/
3. Abra a pasta do projeto no VS Code.
4. No terminal, rode:
   ```
   dotnet restore
   dotnet run
   ```
5. Abra o link que aparecer (ex.: `https://localhost:5001`).

---

## 🧑‍💼 Como usar

1. Escolha se o mês tem **30 ou 31 dias** (a escala vai de **16 a 15**).
2. Adicione cada **funcionário** com:
   - Nome
   - **Número de folgas** desejado (1..10)
   - **Última folga anterior** (dia 1..31, opcional mas recomendado)
   - **Preferências** (dias separados por vírgula, ex.: `16, 20, 3`)
3. Clique **Gerar Escala**.
4. Veja a tabela com **F** (folga).
5. Clique **Exportar CSV** para baixar a planilha.

---

## 🧠 Regras que o sistema usa

- Tenta aplicar **preferências** primeiro (se não desbalancear demais).
- Distribui o restante das folgas priorizando **dias com menos folgas** (equilíbrio).
- Garante que **nenhuma janela de 7 dias** fique **sem folga** para cada funcionário.
- Considera a **última folga anterior** para **evitar > 6 dias seguidos** de trabalho logo no começo.

> Este é um **protótipo funcional** de sugestão de escala.  
> Para casos extremos, a heurística pode não encontrar arranjo perfeito — ajuste as preferências ou o número de folgas e gere novamente.

---

## 📦 Estrutura

```
FacilitadorDeEscala/
  FacilitadorDeEscala.csproj
  Program.cs
  App.razor
  _Imports.razor
  Pages/
    _Host.cshtml
    Index.razor
    Error.cshtml
  Shared/
    MainLayout.razor
    NavMenu.razor
  Models/
    Funcionario.cs
  Services/
    EscalaService.cs
  .devcontainer/
    devcontainer.json
```

---

## ✨ Próximos passos (opcionais)

- Exportar **.xlsx** (EPPlus/ClosedXML)
- UI de **checkbox** por dia (16..15) para preferências
- Relatório **PDF** por funcionário
- Persistência de dados (SQLite/SQL Server)
- Calendário visual e gráficos de cobertura

---
