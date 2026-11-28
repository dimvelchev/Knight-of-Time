using UnityEngine;

// Помощник без код: сложи го на обекта на пъзела в ниво 1
// и вържи Solved() / Failed() към събитията (или бутоните) на пъзела в Inspector.
public class PuzzleReporter : MonoBehaviour
{
    public void Solved() => GameProgress.PuzzleAttempt(true);
    public void Failed() => GameProgress.PuzzleAttempt(false);
}
