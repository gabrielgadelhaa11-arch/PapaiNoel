using System.Collections.Generic;
using AmongUs.GameOptions;

namespace PapaiNoel;

internal static class Estado
{
    // Host: modo ligado com /ativar papaiNoel
    public static bool Ativo;

    // Host: PlayerId do Papai Noel (255 = ninguem)
    public static byte NoelId = 255;

    // Todos: este cliente e o Papai Noel?
    public static bool SouNoel;

    // Host: usos gastos e trocas esperando o fim da reuniao
    public static int Usos;
    public static readonly Dictionary<byte, RoleTypes> Fila = new();

    public static void ResetarPartida()
    {
        NoelId = 255;
        SouNoel = false;
        Usos = 0;
        Fila.Clear();
    }
}
