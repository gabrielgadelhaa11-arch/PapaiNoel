using System;
using System.Reflection;
using HarmonyLib;

namespace PapaiNoel;

// Acha a caixa de texto do chat sem depender do nome do campo (muda entre versoes)
internal static class CaixaChat
{
    private const BindingFlags Flags =
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    private static Type TipoDe(MemberInfo m)
    {
        if (m is PropertyInfo p && p.GetIndexParameters().Length == 0 && p.CanRead) return p.PropertyType;
        if (m is FieldInfo f) return f.FieldType;
        return null;
    }

    private static object Valor(object dono, MemberInfo m)
    {
        try
        {
            if (m is PropertyInfo p) return p.GetValue(dono);
            if (m is FieldInfo f) return f.GetValue(dono);
        }
        catch (Exception) { }
        return null;
    }

    public static TextBoxTMP Achar(ChatController chat)
    {
        foreach (var m in typeof(ChatController).GetMembers(Flags))
        {
            Type tipo = TipoDe(m);
            if (tipo == null) continue;

            if (tipo == typeof(TextBoxTMP))
            {
                Rastro.Escrever("Achar: membro direto " + m.Name);
                var t = Valor(chat, m) as TextBoxTMP;
                if (t != null) return t;
            }
            else if (tipo.Name.Contains("FreeChat"))
            {
                Rastro.Escrever("Achar: campo " + m.Name + " (" + tipo.Name + ")");
                object campo = Valor(chat, m);
                if (campo == null) continue;
                foreach (var m2 in campo.GetType().GetMembers(Flags))
                {
                    if (TipoDe(m2) != typeof(TextBoxTMP)) continue;
                    Rastro.Escrever("Achar: sub-membro " + m2.Name);
                    var t = Valor(campo, m2) as TextBoxTMP;
                    if (t != null) return t;
                }
            }
        }
        return null;
    }
}

// ---------- Chat: /ativar papaiNoel  e  /trocarfuncao ----------
[HarmonyPatch(typeof(ChatController), nameof(ChatController.SendChat))]
internal static class ChatPatch
{
    public static bool Prefix(ChatController __instance)
    {
        try
        {
            var caixa = CaixaChat.Achar(__instance);
            if (caixa == null)
            {
                Rastro.Escrever("Prefix: caixa NAO encontrada");
                return true;
            }

            string texto = caixa.text;
            if (string.IsNullOrWhiteSpace(texto)) return true;
            texto = texto.Trim();
            if (texto[0] != '/') return true;
            Rastro.Escrever("Prefix: texto lido = " + texto);

            string[] p = texto.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            string cmd = p[0].ToLowerInvariant();

            if (cmd == "/ativar" && p.Length >= 2 && Funcoes.Normalizar(p[1]) == "papainoel")
            {
                Rastro.Escrever("Prefix: comando /ativar, vou limpar a caixa");
                caixa.Clear();
                Rastro.Escrever("Prefix: caixa limpa");
                if (!AmongUsClient.Instance.AmHost)
                {
                    Aviso.Msg("Só o host pode ativar o Papai Noel.");
                    return false;
                }
                Estado.Ativo = !Estado.Ativo;
                Rastro.Escrever("Prefix: Ativo = " + Estado.Ativo);
                Aviso.Msg(Estado.Ativo
                    ? "Papai Noel ATIVADO. Vale a partir da próxima partida."
                    : "Papai Noel DESATIVADO.");
                Rastro.Escrever("Prefix: /ativar terminou");
                return false;
            }

            if (cmd == "/trocarfuncao")
            {
                Rastro.Escrever("Prefix: comando /trocarfuncao, vou limpar a caixa");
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

                Rastro.Escrever("Prefix: /trocarfuncao terminou");
                return false; // nunca vai pro chat publico
            }

            return true;
        }
        catch (Exception e)
        {
            Rastro.Escrever("Prefix: EXCECAO " + e);
            return true;
        }
    }
}
