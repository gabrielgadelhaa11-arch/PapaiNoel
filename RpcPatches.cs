using HarmonyLib;
using Hazel;

namespace PapaiNoel;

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
