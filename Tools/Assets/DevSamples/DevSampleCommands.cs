using EditorTools;
using UnityEngine;

// Dev-project only: exercises Debug Commands and Clear Saves during manual testing. Not part of the package.
public static class DevSampleCommands
{
    private const string CoinsKey = "DevSample.Coins";

    [DebugCommand("Coins/Add 100")]
    private static void AddCoins()
    {
        PlayerPrefs.SetInt(CoinsKey, PlayerPrefs.GetInt(CoinsKey) + 100);
        Debug.Log($"Coins: {PlayerPrefs.GetInt(CoinsKey)}");
    }

    [DebugCommand("Coins/Log")]
    private static void LogCoins() => Debug.Log($"Coins: {PlayerPrefs.GetInt(CoinsKey)}");

    [DebugCommand("Time/Set 0.5 from game code")]
    private static void SetHalfTimeScale() => Time.timeScale = 0.5f;

    [DebugCommand("Throw Exception")]
    private static void Throw() => throw new System.InvalidOperationException("Test exception from a debug command");

    private enum Rarity { Common, Rare, Epic }

    [System.Flags]
    private enum Buffs { None = 0, Speed = 1, Shield = 2, Regen = 4 }

    [DebugCommand("Coins/Add")]
    private static void AddCoinsAmount(int amount = 250)
    {
        PlayerPrefs.SetInt(CoinsKey, PlayerPrefs.GetInt(CoinsKey) + amount);
        Debug.Log($"Coins: {PlayerPrefs.GetInt(CoinsKey)}");
    }

    [DebugCommand("Items/Give")]
    private static void GiveItem([DebugOptions(nameof(ItemIds))] string id, int count = 1, Rarity rarity = Rarity.Rare) =>
        Debug.Log($"Give {count} x {id} ({rarity})");

    [DebugCommand("Flags/Set")]
    private static void SetFlag([DebugOptions(nameof(FlagNames))] string flag, bool value = true) => Debug.Log($"Flag {flag} = {value}");

    [DebugCommand("Buffs/Apply")]
    private static void ApplyBuffs(Buffs buffs = Buffs.Speed, float duration = 2.5f, double multiplier = 1.5, long seed = 42) =>
        Debug.Log($"Buffs {buffs} for {duration}s x{multiplier} seed {seed}");

    [DebugCommand("Throw With Parameter")]
    private static void ThrowWithParameter(string message = "fix me") => throw new System.InvalidOperationException(message);

    [DebugCommand("Unsupported/Teleport")]
    private static void Teleport(Vector3 position) => Debug.Log(position);

    private static System.Collections.Generic.IEnumerable<string> ItemIds()
    {
        for (var i = 1; i <= 40; i++)
            yield return $"item_{i:00}";
    }

    private static string[] FlagNames() => new[] { "tutorial_done", "met_merchant", "boss_defeated", "secret_found" };

    [ClearSavesHandler]
    private static void ClearSampleSaves() => Debug.Log("DevSampleCommands: ClearSavesHandler called");
}
