using System;
using AmongUs.GameOptions;

namespace PapaiNoel;

internal static class Comandos
{
    /// <summary>
    /// Roda SO NO HOST. Valida o pedido do Papai Noel e poe na fila.
    /// Devolve o texto de resposta pro Noel.
    /// </summary>
    public static string Processar(PlayerControl remetente, string texto)
    {
        if (!Estado.Ativo || remetente == null || remetente.PlayerId != Estado.NoelId)
            return "Voce nao e o Papai Noel.";

        if (MeetingHud.Instance == null)
            return "So da pra usar durante a reuniao.";

        int max = Plugin.UsosPorPartida.Value;
        if (Estado.Usos >= max)
            return $"Voce ja usou todas as {max} trocas.";

        // "/trocarfuncao (nome) (funcao)" -> ultima palavra = funcao, resto = nome
        string corpo = texto.Trim();
        int espaco = corpo.IndexOf(' ');
        if (espaco < 0) return "Use: /trocarfuncao (nome) (funcao)";
        string[] partes = corpo.Substring(espaco + 1)
            .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        if (partes.Length < 2) return "Use: /trocarfuncao (nome) (funcao)";

        string funcaoTxt = partes[partes.Length - 1];
        string nomeTxt = string.Join(" ", partes, 0, partes.Length - 1);

        if (!Funcoes.TentarLer(funcaoTxt, out RoleTypes nova))
            return "Funcao invalida. Opcoes: " + Funcoes.Lista;

        PlayerControl alvo = Funcoes.PorNome(nomeTxt);
        if (alvo == null) return "Jogador nao encontrado (ou nome ambiguo).";
        if (alvo.PlayerId == remetente.PlayerId) return "Voce nao pode trocar a si mesmo.";
        if (alvo.Data.IsDead) return "Esse jogador esta morto.";

        RoleTypes atual = alvo.Data.RoleType;
        if (atual == nova) return "Ele ja tem essa funcao.";

        if (!Plugin.PermitirTrocaEntreTimes.Value &&
            Funcoes.EhTimeImpostor(atual) != Funcoes.EhTimeImpostor(nova))
            return "So e permitido trocar dentro do mesmo time.";

        Estado.Fila[alvo.PlayerId] = nova;
        Estado.Usos++;
        return $"Troca agendada: {alvo.Data.PlayerName} vira {Funcoes.Nome(nova)} depois da reuniao. " +
               $"Usos restantes: {max - Estado.Usos}.";
    }

    /// <summary>Roda SO NO HOST depois da reuniao.</summary>
    public static void AplicarFila()
    {
        foreach (var par in Estado.Fila)
        {
            var p = Funcoes.PorId(par.Key);
            if (p == null || p.Data == null || p.Data.IsDead || p.Data.Disconnected) continue;
            p.RpcSetRole(par.Value, true);
            Plugin.Logger.LogInfo($"{p.Data.PlayerName} -> {par.Value}");
        }
        Estado.Fila.Clear();
    }
}
