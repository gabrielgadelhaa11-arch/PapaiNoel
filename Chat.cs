using System;
using HarmonyLib;

namespace PapaiNoel;

// ---------- Chat: /ativar papaiNoel  e  /trocarfuncao ----------
// Em vez de ler a caixa de texto, intercepta o envio da mensagem (recebe o texto pronto).
[HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.RpcSendChat))]
internal static class ChatPatch
{
    // __0 = 1o parametro (o texto). __result = retorno do metodo original.
    public static bool Prefix(PlayerControl __instance, string __0, ref bool __result)
    {
        try
        {
            if (!__instance.AmOwner) return true;

            string texto = __0 == null ? "" : __0.Trim();
            if (texto.Length == 0 || texto[0] != '/') return true;
            Rastro.Escrever("Chat: texto = " + texto);

            string[] p = texto.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            string cmd = p[0].ToLowerInvariant();

            if (cmd == "/ativar" && p.Length >= 2 && Funcoes.Normalizar(p[1]) == "papainoel")
            {
                Rastro.Escrever("Chat: /ativar");
                if (!AmongUsClient.Instance.AmHost)
                {
                    Aviso.Msg("Só o host pode ativar o Papai Noel.");
                }
                else
                {
                    Estado.Ativo = !Estado.Ativo;
                    Rastro.Escrever("Chat: Ativo = " + Estado.Ativo);
                    Aviso.Msg(Estado.Ativo
                        ? "Papai Noel ATIVADO. Vale a partir da próxima partida."
                        : "Papai Noel DESATIVADO.");
                }
                __result = true;   // o jogo entende como "enviado" e limpa a caixa sozinho
                return false;      // mas nao manda pro chat de ninguem
            }

            if (cmd == "/trocarfuncao")
            {
                Rastro.Escrever("Chat: /trocarfuncao");
                if (!Estado.SouNoel)
                    Aviso.Msg("Você não é o Papai Noel.");
                else if (AmongUsClient.Instance.AmHost)
                    Aviso.Msg(Comandos.Processar(PlayerControl.LocalPlayer, texto));
                else
                    Rpc.Enviar(AmongUsClient.Instance.HostId, Rpc.Comando, texto);

                __result = true;
                return false;      // nunca vai pro chat publico
            }

            return true;
        }
        catch (Exception e)
        {
            Rastro.Escrever("Chat: EXCECAO " + e);
            return true;
        }
    }
}
