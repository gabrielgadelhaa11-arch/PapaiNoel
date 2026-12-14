using System;
using System.Collections.Generic;
using AmongUs.GameOptions;
using HarmonyLib;
using Hazel;

namespace PapaiNoel;

// ---------- Chat: /ativar papaiNoel  e  /trocarfuncao ----------
[HarmonyPatch(typeof(ChatController), nameof(ChatController.SendChat))]
internal static class ChatPatch
{
    public static bool Prefix(ChatController __instance)
    {
        string texto = __instance.freeChatField.textArea.text;
        if (string.IsNullOrWhiteSpace(texto)) return true;
        texto = texto.Trim();
        if (texto[0] != '/') return true;

        string[] p = texto.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        string cmd = p[0].ToLowerInvariant();

        if (cmd == "/ativar" && p.Length >= 2 && Funcoes.Normalizar(p[1]) == "papainoel")
        {
            __instance.freeChatField.textArea.Clear();
            if (!AmongUsClient.Instance.AmHost)
            {
                Aviso.Msg("Só o host pode ativar o Papai Noel.");
                return false;
            }
            Estado.Ativo = !Estado.Ativo;
            Aviso.Msg(Estado.Ativo
                ? "Papai Noel ATIVADO. Vale a partir da próxima partida."
                : "Papai Noel DESATIVADO.");
            return false;
        }

        if (cmd == "/trocarfuncao")
        {
            __instance.freeChatField.textArea.Clear();

            if (!Estado.SouNoel)
            {
                Aviso.Msg("Você não é o Papai Noel.");
                return false;
            }

            if (AmongUsClient.Instance.AmHost)
                Aviso.Msg(Comandos.Processar(PlayerControl.LocalPlayer, texto));
            else
                Rpc.Enviar(AmongUsClient.Instance.HostId, Rpc.Comando, texto);

            return false; // nunca vai pro chat publico
        }

        return true;
    }
}

// ---------- RPCs customizados ----------
[HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.HandleRpc))]
internal static class HandleRpcPatch
{
    public static bool Prefix(PlayerControl __instance, byte callId, MessageReader reader)
    {
        switch (callId)
        {
            case Rpc.Atribuir:
                if (__instance.OwnerId != AmongUsClient.Instance.HostId) return false;
                Estado.SouNoel = true;
                Aviso.Msg("Você é o PAPAI NOEL! Na reunião use: /trocarfuncao (nome) (funcao)");
                return false;

            case Rpc.Comando:
            {
                string texto = reader.ReadString();
                if (!AmongUsClient.Instance.AmHost) return false;
                string resposta = Comandos.Processar(__instance, texto);
                if (__instance.AmOwner) Aviso.Msg(resposta);
                else Rpc.Enviar(__instance.OwnerId, Rpc.Retorno, resposta);
                return false;
            }

            case Rpc.Retorno:
            {
                string texto = reader.ReadString();
                if (__instance.OwnerId == AmongUsClient.Instance.HostId) Aviso.Msg(texto);
                return false;
            }
        }
        return true;
    }
}

// ---------- Sorteio do Noel (host), depois que todos viram suas funcoes ----------
[HarmonyPatch(typeof(IntroCutscene), nameof(IntroCutscene.OnDestroy))]
internal static class SorteioPatch
{
    public static void Postfix()
    {
        if (!AmongUsClient.Instance.AmHost || !Estado.Ativo || Estado.NoelId != 255) return;

        var candidatos = new List<PlayerControl>();
        foreach (var p in PlayerControl.AllPlayerControls)
        {
            if (p == null || p.Data == null || p.Data.Disconnected || p.Data.IsDead) continue;
            if (Funcoes.EhTimeImpostor(p.Data.RoleType)) continue; // por enquanto: so tripulacao
            candidatos.Add(p);
        }
        if (candidatos.Count == 0) return;

        var noel = candidatos[new Random().Next(candidatos.Count)];
        Estado.NoelId = noel.PlayerId;
        Estado.Usos = 0;
        Estado.Fila.Clear();
        Plugin.Logger.LogInfo("Papai Noel: " + noel.Data.PlayerName);

        if (noel.AmOwner)
        {
            Estado.SouNoel = true;
            Aviso.Msg("Você é o PAPAI NOEL! Na reunião use: /trocarfuncao (nome) (funcao)");
        }
        else
        {
            Rpc.Enviar(noel.OwnerId, Rpc.Atribuir, null);
        }
    }
}

// ---------- Lembrete no inicio da reuniao (so pro Noel) ----------
[HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.StartMeeting))]
internal static class ReuniaoPatch
{
    public static void Postfix()
    {
        if (Estado.SouNoel)
            Aviso.Msg("Papai Noel: /trocarfuncao (nome) (funcao). Funções: " + Funcoes.Lista);
    }
}

// ---------- Troca vale depois da reuniao (host) ----------
[HarmonyPatch(typeof(ExileController), nameof(ExileController.WrapUp))]
internal static class AposReuniaoPatch
{
    public static void Postfix()
    {
        if (AmongUsClient.Instance.AmHost && Estado.Fila.Count > 0)
            Comandos.AplicarFila();
    }
}

// ---------- Fim de jogo: limpa tudo ----------
[HarmonyPatch(typeof(AmongUsClient), nameof(AmongUsClient.OnGameEnd))]
internal static class FimPatch
{
    public static void Postfix() => Estado.ResetarPartida();
}
