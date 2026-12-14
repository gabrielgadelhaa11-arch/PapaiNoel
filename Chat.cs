using System;
using System.Runtime.CompilerServices;
using HarmonyLib;

namespace PapaiNoel;

// Logica dos comandos. Fica separada dos ganchos pra o gancho ser o mais simples possivel.
internal static class ChatLogica
{
    // Devolve true se o texto era um comando nosso e foi tratado.
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static bool Tratar(PlayerControl remetente, string texto)
    {
        try
        {
            if (remetente == null || !remetente.AmOwner) return false;

            string t = texto == null ? "" : texto.Trim();
            if (t.Length == 0 || t[0] != '/') return false;
            Rastro.Escrever("Tratar: texto = " + t);

            string[] p = t.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            string cmd = p[0].ToLowerInvariant();

            if (cmd == "/ativar" && p.Length >= 2 && Funcoes.Normalizar(p[1]) == "papainoel")
            {
                if (!AmongUsClient.Instance.AmHost)
                {
                    Aviso.Msg("Só o host pode ativar o Papai Noel.");
                }
                else
                {
                    Estado.Ativo = !Estado.Ativo;
                    Rastro.Escrever("Tratar: Ativo = " + Estado.Ativo);
                    Aviso.Msg(Estado.Ativo
                        ? "Papai Noel ATIVADO. Vale a partir da próxima partida."
                        : "Papai Noel DESATIVADO.");
                }
                Rastro.Escrever("Tratar: /ativar terminou");
                return true;
            }

            if (cmd == "/trocarfuncao")
            {
                if (!Estado.SouNoel)
                    Aviso.Msg("Você não é o Papai Noel.");
                else if (AmongUsClient.Instance.AmHost)
                    Aviso.Msg(Comandos.Processar(PlayerControl.LocalPlayer, t));
                else
                    Rpc.Enviar(AmongUsClient.Instance.HostId, Rpc.Comando, t);

                Rastro.Escrever("Tratar: /trocarfuncao terminou");
                return true;
            }

            return false;
        }
        catch (Exception e)
        {
            Rastro.Escrever("Tratar: EXCECAO " + e);
            return false;
        }
    }
}

// ---------- MODO 1: intercepta o envio (esconde o comando do chat) ----------
[HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.RpcSendChat))]
internal static class ChatEnvioPatch
{
    public static bool Prefix(PlayerControl __instance, string __0, ref bool __result)
    {
        Rastro.Escrever("RpcSendChat: gancho disparou");
        if (ChatLogica.Tratar(__instance, __0))
        {
            __result = true;
            return false;
        }
        return true;
    }
}

// ---------- MODO 2: le a mensagem depois que aparece no chat (comando fica visivel) ----------
[HarmonyPatch(typeof(ChatController), nameof(ChatController.AddChat),
    new[] { typeof(PlayerControl), typeof(string), typeof(bool) })]
internal static class ChatLeituraPatch
{
    public static void Postfix(PlayerControl __0, string __1)
    {
        Rastro.Escrever("AddChat: gancho disparou");
        ChatLogica.Tratar(__0, __1);
    }
}
