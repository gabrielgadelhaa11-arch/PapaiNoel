using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;

namespace PapaiNoel;

[BepInPlugin("papai.noel", "PapaiNoel", "0.1.0")]
[BepInProcess("Among Us.exe")]
public class Plugin : BasePlugin
{
    public static ManualLogSource Logger;
    public static ConfigEntry<int> UsosPorPartida;
    public static ConfigEntry<bool> PermitirTrocaEntreTimes;

    public Harmony Harmony { get; } = new("papai.noel");

    public override void Load()
    {
        Logger = Log;

        UsosPorPartida = Config.Bind("PapaiNoel", "UsosPorPartida", 3,
            "Quantas trocas o Papai Noel pode agendar por partida.");
        PermitirTrocaEntreTimes = Config.Bind("PapaiNoel", "PermitirTrocaEntreTimes", false,
            "Se true, permite tripulante <-> impostor. Pode bugar a contagem de vitoria.");

        Harmony.PatchAll();
        Log.LogInfo("PapaiNoel carregado!");
    }
}
