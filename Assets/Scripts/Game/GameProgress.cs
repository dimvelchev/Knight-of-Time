using UnityEngine;

// Помни неща между сцените (докато играта е пусната).
//
// От пъзела в ниво 1 извикай:
//   GameProgress.PuzzleAttempt(true);   // когато играчът го реши
//   GameProgress.PuzzleAttempt(false);  // когато сгреши
// Брои се само ПЪРВИЯТ опит.
public static class GameProgress
{
    public static bool PuzzleAttempted { get; private set; }
    public static bool PuzzleFailedFirstTry { get; private set; }
    public static bool EvilPharaohDone { get; set; }

    public static void PuzzleAttempt(bool solved)
    {
        if (PuzzleAttempted) return;            // само първият опит има значение
        PuzzleAttempted = true;
        PuzzleFailedFirstTry = !solved;
        Debug.Log(solved ? "Пъзелът е решен от първия път." : "Пъзелът НЕ е решен от първия път - злият фараон ще дойде.");
    }

    // за тестове или при "Нова игра"
    public static void ResetAll()
    {
        PuzzleAttempted = false;
        PuzzleFailedFirstTry = false;
        EvilPharaohDone = false;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void OnGameStart() => ResetAll();
}
