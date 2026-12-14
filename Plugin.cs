using System;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;

namespace PapaiNoel;

[BepInPlugin("papai.noel", "PapaiNoel", "0.1.3")]
[BepInProcess("Among Us.exe")]
public class Plugin : BasePlugin
{
    public static ManualLogSource Logger;
    public static ConfigEntry<int> UsosPorPartida;
    public static ConfigEntry<bool> PermitirTrocaEntreTimes;

    private ConfigEntry<int> _modoChat;
    private ConfigEntry<bool> _patchRpc;
    private ConfigEntry<bool> _patchReuniao;
    private ConfigEntry<bool> _patchFim;

    public Harmony Harmony { get; } = new("papai.noel");

    public override void Load()
    {
        Logger = Log;
        Rastro.Escrever("---- PapaiNoel 0.1.3 carregando ----");

        UsosPorPartida = Config.Bind("PapaiNoel", "UsosPorPartida", 3,
            "Quantas trocas o Papai Noel pode agendar por partida.");
        PermitirTrocaEntreTimes = Config.Bind("PapaiNoel", "PermitirTrocaEntreTimes", false,
            "Se true, permite tripulante <-> impostor. Pode bugar a contagem de vitoria.");

        // Chaves de teste
        _modoChat = Config.Bind("Patches", "ModoChat", 2,
            "0 = comandos desligados. 1 = intercepta o envio (esconde o comando). " +
            "2 = le a mensagem depois que aparece no chat (comando fica visivel).");
        _patchRpc = Config.Bind("Patches", "Rpc", false, "Mensagens entre jogadores (roda em todo RPC).");
        _patchReuniao = Config.Bind("Patches", "Reuniao", true, "Sorteio do Noel ao iniciar reuniao.");
        _patchFim = Config.Bind("Patches", "Fim", true, "Aplicar trocas apos reuniao e limpar no fim do jogo.");

        Aplicar("Chat modo 1", _modoChat.Value == 1, typeof(ChatEnvioPatch));
        Aplicar("Chat modo 2", _modoChat.Value == 2, typeof(ChatLeituraPatch));
        Aplicar("Rpc", _patchRpc.Value, typeof(HandleRpcPatch));
        Aplicar("Reuniao", _patchReuniao.Value, typeof(ReuniaoPatch));
        Aplicar("Fim", _patchFim.Value, typeof(AposReuniaoPatch), typeof(FimPatch));

        Log.LogInfo("PapaiNoel carregado!");
    }

    private void Aplicar(string nome, bool ligado, params Type[] tipos)
    {
        if (!ligado)
        {
            Log.LogWarning($"Patch {nome}: DESLIGADO.");
            Rastro.Escrever($"Patch {nome}: desligado");
            return;
        }

        try
        {
            foreach (var tipo in tipos)
                Harmony.CreateClassProcessor(tipo).Patch();
            Log.LogInfo($"Patch {nome}: aplicado.");
            Rastro.Escrever($"Patch {nome}: aplicado");
        }
        catch (Exception e)
        {
            Log.LogError($"Patch {nome}: FALHOU: {e}");
            Rastro.Escrever($"Patch {nome}: FALHOU {e.Message}");
        }
    }
}
