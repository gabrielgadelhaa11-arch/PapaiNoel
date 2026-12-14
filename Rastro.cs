using System;
using System.IO;
using BepInEx;

namespace PapaiNoel;

// Escreve cada passo direto no arquivo (abre e fecha), pra nao perder nada se o jogo cair.
internal static class Rastro
{
    public static void Escrever(string msg)
    {
        try
        {
            string arquivo = Path.Combine(Paths.BepInExRootPath, "PapaiNoel-rastro.txt");
            File.AppendAllText(arquivo, DateTime.Now.ToString("HH:mm:ss") + " " + msg + "\n");
        }
        catch (Exception) { }
    }
}
