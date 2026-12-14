using Hazel;

namespace PapaiNoel;

internal static class Rpc
{
    // IDs fora da faixa usada pelo jogo
    public const byte Atribuir = 201; // host -> noel: "voce e o noel"
    public const byte Comando = 202;  // noel -> host: texto do /trocarfuncao
    public const byte Retorno = 203;  // host -> noel: resposta em texto

    public static void Enviar(int clientId, byte callId, string texto)
    {
        var w = AmongUsClient.Instance.StartRpcImmediately(
            PlayerControl.LocalPlayer.NetId, callId, SendOption.Reliable, clientId);
        if (texto != null) w.Write(texto);
        AmongUsClient.Instance.FinishRpcImmediately(w);
    }
}
