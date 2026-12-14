namespace PapaiNoel;

internal static class Aviso
{
    // Mensagem so no chat local (ninguem mais ve)
    public static void Msg(string texto)
    {
        Rastro.Escrever("Aviso.Msg: inicio");
        var chat = HudManager.Instance != null ? HudManager.Instance.Chat : null;
        if (chat == null || PlayerControl.LocalPlayer == null)
        {
            Rastro.Escrever("Aviso.Msg: sem chat ou sem jogador local");
            return;
        }
        chat.AddChat(PlayerControl.LocalPlayer, texto, false);
        Rastro.Escrever("Aviso.Msg: AddChat ok");
    }
}
