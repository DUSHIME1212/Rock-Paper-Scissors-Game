using UnityEngine;

public class ChoiceManager : MonoBehaviour
{
    public static string ChoiceToString(Choice choice)
    {
        return choice switch
        {
            Choice.Rock => "Rock",
            Choice.Paper => "Paper",
            Choice.Scissors => "Scissors",
            _ => "None"
        };
    }
    
    public static Choice StringToChoice(string choiceString)
    {
        return choiceString.ToLower() switch
        {
            "rock" => Choice.Rock,
            "paper" => Choice.Paper,
            "scissors" => Choice.Scissors,
            _ => Choice.None
        };
    }
    
    public static bool IsValidChoice(Choice choice)
    {
        return choice != Choice.None;
    }
}