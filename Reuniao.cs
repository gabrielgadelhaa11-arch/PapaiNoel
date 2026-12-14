using System;
using System.Collections.Generic;
using HarmonyLib;

namespace PapaiNoel;

// ---------- Reuniao: sorteia o Noel na 1a reuniao (host) e lembra o Noel ----------
[HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.StartMeeting))]
internal static class ReuniaoPatch
{
    public static void Postfix()
    {
        if (AmongUsClient.Instance.AmHost && Estado.Ativo && Estado.NoelId == 255)
            Sortear();

        if (Estado.SouNoel)
            Aviso.Msg("Papai Noel: /trocarfuncao (nome) (funcao). Funções: " + Funcoes.Lista);
    }

    private static void Sortear()
    {
        var candidatos = new List<PlayerControl>();
        foreach (var p in PlayerControl.AllPlayerControls)
        {
            if (p == null || p.Data == null || p.Data.Disconnected || p.Data.IsDead) continue;
            if (Funcoes.EhTimeImpostor(p.Data.RoleType)) continue;
            candidatos.Add(p);
        }
        if (candidatos.Count == 0) return;

        var noel = candidatos[new Random().Next(candidatos.Count)];
        Estado.NoelId = noel.PlayerId;
        Estado.Usos = 0;
        Estado.Fila.Clear();
        Plugin.Logger.LogInfo("Papai Noel: " + noel.Data.PlayerName);

        if (noel.AmOwner) Estado.SouNoel = true;
        else Rpc.Enviar(noel.OwnerId, Rpc.Atribuir, null);
    }
}

// ---------- Troca vale depois da reuniao (host) ----------
[HarmonyPatch(typeof(ExileController), "WrapUp")]
internal static class AposReuniaoPatch
{
    public static void Postfix()
    {
        if (AmongUsClient.Instance.AmHost && Estado.Fila.Count > 0)
            Comandos.AplicarFila();
    }
}

// ---------- Fim de jogo: limpa tudo ----------
[HarmonyPatch(typeof(AmongUsClient), "OnGameEnd")]
internal static class FimPatch
{
    public static void Postfix() => Estado.ResetarPartida();
}
