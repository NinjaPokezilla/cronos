# Cronos - RPG Timeline Manager

Aplicativo desktop para mestres de RPG gerenciarem linhas do tempo cronológicas, NPCs com sistema de relacionamento, e escolhas ramificadas com requisitos e múltiplos finais.

## Funcionalidades

- **📅 Timeline Cronológica**: Visualização horizontal de eventos com conexões
- **🌳 Árvore de Decisões**: Sistema de escolhas ramificadas com requisitos
- **👥 NPCs**: Gerenciamento de personagens com pontos de relacionamento
- **🎲 Modo Sessão**: Notas e tracker para uso durante o jogo

## Tecnologias

- WPF (.NET 8)
- SQLite (Entity Framework Core)
- MVVM (CommunityToolkit.Mvvm)

## Como Executar

```bash
dotnet run --project Cronos/Cronos.csproj
```

## Build

```bash
dotnet build Cronos/Cronos.csproj -c Release
```
