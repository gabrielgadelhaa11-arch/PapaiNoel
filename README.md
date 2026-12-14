# PapaiNoel

Mod de Among Us (BepInEx IL2CPP) que adiciona o papel neutro **Papai Noel**,
que troca a função de outros jogadores durante a reunião. A troca só vale
**depois da reunião**. Sem API (sem Reactor).

Testado para: Among Us **2026.12.1** (Steam/PC).

## Como usar
1. **Todos** os jogadores instalam o `PapaiNoel.dll` em `BepInEx/plugins/`.
2. O host digita no chat do lobby: `/ativar papaiNoel` (digite de novo para desligar).
3. Na próxima partida, um tripulante aleatório vira o Papai Noel (só ele recebe o aviso).
4. Na reunião, o Papai Noel digita: `/trocarfuncao (nome) (funcao)`
   - o comando **não aparece** no chat para os outros
   - exemplo: `/trocarfuncao Storm engenheiro`
5. Depois da reunião a troca é aplicada.

Funções: tripulante, cientista, engenheiro, rastreador, detetive, barulhento,
impostor, metamorfo, espectro, vibora.

## Config (`BepInEx/config/papai.noel.cfg`)
- `UsosPorPartida` (padrão 3)
- `PermitirTrocaEntreTimes` (padrão false — só troca dentro do mesmo time)

## Build
O GitHub Actions compila sozinho a cada push (aba **Actions** → baixe o artefato).
Para lançar: crie uma tag `v0.1.0` e a DLL vai pra aba **Releases**.

Local: `dotnet build -c Release` (precisa do .NET SDK 6+).
Se o jogo atualizar: `dotnet build -p:GameVersion=<nova versão>`.

## Limitações conhecidas (v0.1)
- Por dentro o Noel é tripulante (conta como time da tripulação); condição de vitória própria ainda não existe.
- Trocas entre times ficam desligadas por padrão.
