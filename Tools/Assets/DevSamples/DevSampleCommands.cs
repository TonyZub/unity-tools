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

    [ClearSavesHandler]
    private static void ClearSampleSaves() => Debug.Log("DevSampleCommands: ClearSavesHandler called");
}
