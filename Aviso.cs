namespace PapaiNoel;

internal static class Aviso
{
    // Mensagem so no chat local (ninguem mais ve)
    public static void Msg(string texto)
    {
        var chat = HudManager.Instance != null ? HudManager.Instance.Chat : null;
        if (chat == null || PlayerControl.LocalPlayer == null) return;
        chat.AddChat(PlayerControl.LocalPlayer, texto, false);
    }
}
