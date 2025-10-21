using UnityEngine;

public class GameController : MonoBehaviour
{
    private Choice playerChoice = Choice.None;
    private Choice computerChoice = Choice.None;
    private bool choiceMade = false;
    
    // Score tracking
    private int playerScore = 0;
    private int computerScore = 0;
    
    public void SetPlayerChoice(Choice choice)
    {
        playerChoice = choice;
        choiceMade = false; // Reset choiceMade when player changes choice
        Debug.Log($"Player selected: {choice}");
    }
    
    public GameResult PlayRound()
    {
        if (playerChoice == Choice.None)
        {
            Debug.LogWarning("Cannot play round: Player choice not set.");
            return GetCurrentGameState();
        }
        
        if (!choiceMade)
        {
            choiceMade = true;
            computerChoice = GetComputerChoice();
            Debug.Log($"Computer selected: {computerChoice}");
            string result = DetermineWinner(playerChoice, computerChoice);
            
            // Update scores based on result
            UpdateScores(result);
            
            Debug.Log($"Round Result: {result}");
            
            return new GameResult
            {
                PlayerChoice = playerChoice,
                ComputerChoice = computerChoice,
                Result = result,
                PlayerScore = playerScore,
                ComputerScore = computerScore
            };
        }
        
        // If round was already played, return current state
        return GetCurrentGameState();
    }
    
    public void ResetRound()
    {
        choiceMade = false;
        playerChoice = Choice.None;
        computerChoice = Choice.None;
    }
    
    public void ResetGame()
    {
        ResetRound();
        playerScore = 0;
        computerScore = 0;
    }
    
    private Choice GetComputerChoice()
    {
        int random = Random.Range(0, 3);
        return random switch
        {
            0 => Choice.Rock,
            1 => Choice.Paper,
            2 => Choice.Scissors,
            _ => Choice.Rock
        };
    }
    
    private string DetermineWinner(Choice player, Choice computer)
    {
        if (player == computer) return "It's a Tie!";
        
        return (player, computer) switch
        {
            (Choice.Rock, Choice.Scissors) => "You Win!",
            (Choice.Paper, Choice.Rock) => "You Win!",
            (Choice.Scissors, Choice.Paper) => "You Win!",
            _ => "Computer Wins!"
        };
    }
    
    private void UpdateScores(string result)
    {
        if (result == "You Win!")
            playerScore++;
        else if (result == "Computer Wins!")
            computerScore++;
        // Tie doesn't change scores
    }

    public Choice GetPlayerChoice()
    {
        return playerChoice;
    }
    
    // Public methods to get current scores
    public int GetPlayerScore() => playerScore;
    public int GetComputerScore() => computerScore;
    
    // Method to get current game state without playing a round
    public GameResult GetCurrentGameState()
    {
        return new GameResult
        {
            PlayerChoice = playerChoice,
            ComputerChoice = computerChoice,
            Result = choiceMade ? DetermineWinner(playerChoice, computerChoice) : "Make your choice!",
            PlayerScore = playerScore,
            ComputerScore = computerScore
        };
    }
    
    public bool IsChoiceMade() => choiceMade;
}

public enum Choice
{
    None,
    Rock,
    Paper,
    Scissors
}

public struct GameResult
{
    public Choice PlayerChoice;
    public Choice ComputerChoice;
    public string Result;
    public int PlayerScore;
    public int ComputerScore;
}