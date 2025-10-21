using UnityEngine;

public class AntiCheatSystem : MonoBehaviour
{
    private GameController gameController;
    private int consecutiveWins = 0;
    private const int MAX_CONSECUTIVE_WINS = 10; // Anti-cheat threshold
    
    private void Start()
    {
        gameController = FindObjectOfType<GameController>();
        if (gameController == null)
        {
            Debug.LogWarning("AntiCheatSystem: GameController not found.");
        }
    }
    
    public bool ValidateGameState(Choice playerChoice, Choice computerChoice, string result)
    {
        // Check for impossible win streaks
        if (result == "You Win!")
        {
            consecutiveWins++;
            if (consecutiveWins > MAX_CONSECUTIVE_WINS)
            {
                Debug.LogWarning($"AntiCheat: Suspicious win streak detected! {consecutiveWins} consecutive wins.");
                // You could implement penalties or investigations here
                return false;
            }
        }
        else
        {
            consecutiveWins = 0; // Reset streak on loss or tie
        }
        
        // Validate choices are within expected range
        if (playerChoice < Choice.None || playerChoice > Choice.Scissors)
        {
            Debug.LogWarning($"AntiCheat: Invalid player choice detected: {playerChoice}");
            return false;
        }
        
        return true;
    }
    
    public void ResetCheatDetection()
    {
        consecutiveWins = 0;
    }
}