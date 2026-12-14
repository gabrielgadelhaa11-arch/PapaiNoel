using System.Collections.Generic;
using AmongUs.GameOptions;

namespace PapaiNoel;

internal static class Funcoes
{
    private static readonly Dictionary<string, RoleTypes> Mapa = new()
    {
        ["tripulante"] = RoleTypes.Crewmate,
        ["cientista"] = RoleTypes.Scientist,
        ["engenheiro"] = RoleTypes.Engineer,
        ["rastreador"] = RoleTypes.Tracker,
        ["detetive"] = RoleTypes.Detective,
        ["barulhento"] = RoleTypes.Noisemaker,
        ["impostor"] = RoleTypes.Impostor,
        ["metamorfo"] = RoleTypes.Shapeshifter,
        ["espectro"] = RoleTypes.Phantom,
        ["vibora"] = RoleTypes.Viper,
    };

    public static string Lista => string.Join(", ", Mapa.Keys);

    public static string Normalizar(string s)
    {
        if (string.IsNullOrEmpty(s)) return "";
        s = s.Trim().Trim('(', ')').Trim().ToLowerInvariant();
        return s.Replace('á', 'a').Replace('à', 'a').Replace('ã', 'a').Replace('â', 'a')
                .Replace('é', 'e').Replace('ê', 'e')
                .Replace('í', 'i')
                .Replace('ó', 'o').Replace('õ', 'o').Replace('ô', 'o')
                .Replace('ú', 'u')
                .Replace('ç', 'c');
    }

    public static bool TentarLer(string texto, out RoleTypes role)
        => Mapa.TryGetValue(Normalizar(texto), out role);

    public static string Nome(RoleTypes role)
    {
        foreach (var par in Mapa)
            if (par.Value == role) return par.Key;
        return role.ToString();
    }

    public static bool EhTimeImpostor(RoleTypes r)
        => r == RoleTypes.Impostor || r == RoleTypes.Shapeshifter
        || r == RoleTypes.Phantom || r == RoleTypes.Viper
        || r == RoleTypes.ImpostorGhost;

    public static PlayerControl PorId(byte id)
    {
        foreach (var p in PlayerControl.AllPlayerControls)
            if (p != null && p.PlayerId == id) return p;
        return null;
    }

    public static PlayerControl PorNome(string nome)
    {
        string alvo = Normalizar(nome);
        if (alvo.Length == 0) return null;

        PlayerControl parcial = null;
        int parciais = 0;
        foreach (var p in PlayerControl.AllPlayerControls)
        {
            if (p == null || p.Data == null || p.Data.Disconnected) continue;
            string n = Normalizar(p.Data.PlayerName);
            if (n == alvo) return p;
            if (n.Contains(alvo)) { parcial = p; parciais++; }
        }
        return parciais == 1 ? parcial : null;
    }
}
