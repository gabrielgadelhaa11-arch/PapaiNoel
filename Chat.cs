using System;
using HarmonyLib;
using Il2CppInterop.Runtime;

namespace PapaiNoel;

// ---------- Chat: /ativar papaiNoel  e  /trocarfuncao ----------
[HarmonyPatch(typeof(ChatController), nameof(ChatController.SendChat))]
internal static class ChatPatch
{
    public static bool Prefix(ChatController __instance)
    {
        var comp = __instance.GetComponentInChildren(Il2CppType.Of<TextBoxTMP>(), true);
        if (comp == null) return true;
        var caixa = comp.TryCast<TextBoxTMP>();
        if (caixa == null) return true;

        string texto = caixa.text;
        if (string.IsNullOrWhiteSpace(texto)) return true;
        texto = texto.Trim();
        if (texto[0] != '/') return true;

        string[] p = texto.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        string cmd = p[0].ToLowerInvariant();

        if (cmd == "/ativar" && p.Length >= 2 && Funcoes.Normalizar(p[1]) == "papainoel")
        {
            caixa.Clear();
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
            caixa.Clear();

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
