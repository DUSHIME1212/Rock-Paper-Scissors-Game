using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class GameUIController : MonoBehaviour
{
    [Header("Choice Buttons")]
    [SerializeField] public Button rockButton;
    [SerializeField] public Button paperButton;
    [SerializeField] public Button scissorsButton;
    [SerializeField] public Button shootButton;
    [SerializeField] public Button replayButton;
    
    [Header("Display Areas")]
    [SerializeField] public TextMeshProUGUI playerChoiceText;
    [SerializeField] public TextMeshProUGUI computerChoiceText;
    [SerializeField] public TextMeshProUGUI resultText;
    [SerializeField] public TextMeshProUGUI scoreText;
    
    [Header("Sprites")]
    [SerializeField] public Sprite rockSprite;
    [SerializeField] public Sprite paperSprite;
    [SerializeField] public Sprite scissorsSprite;
    
    private GameController _gameController;

    public void Start()
    {
        // Try to find an existing GameController in the scene
        _gameController = FindObjectOfType<GameController>();
        if (_gameController == null)
        {
            Debug.LogError("GameController not found in scene. UI will be partially disabled until a GameController is present.");
            // Disable interactive UI to avoid further nullref calls
            SetChoiceButtonsInteractable(false);
            if (shootButton != null) shootButton.interactable = false;
            if (replayButton != null) replayButton.interactable = false;
            // Proceed to initialize UI visuals (scores default to 0)
            InitializeUI();
            return;
        }
        
        // Set up button listeners only if buttons are assigned
        if (rockButton != null) rockButton.onClick.AddListener(() => OnChoiceSelected(Choice.Rock));
        else Debug.LogWarning("rockButton not assigned on GameUIController.");
        if (paperButton != null) paperButton.onClick.AddListener(() => OnChoiceSelected(Choice.Paper));
        else Debug.LogWarning("paperButton not assigned on GameUIController.");
        if (scissorsButton != null) scissorsButton.onClick.AddListener(() => OnChoiceSelected(Choice.Scissors));
        else Debug.LogWarning("scissorsButton not assigned on GameUIController.");
        if (shootButton != null) shootButton.onClick.AddListener(OnShoot);
        else Debug.LogWarning("shootButton not assigned on GameUIController.");
        if (replayButton != null) replayButton.onClick.AddListener(OnReplay);
        else Debug.LogWarning("replayButton not assigned on GameUIController.");
        
        InitializeUI();
    }
    
    public void InitializeUI()
    {
        // Initial state
        if (shootButton != null) shootButton.interactable = false;
        if (replayButton != null) replayButton.interactable = false;
        SetChoiceButtonsInteractable(true);
        
        ResetUI();
        UpdateScoreDisplay();
    }
    
    public void OnChoiceSelected(Choice choice)
    {
        Debug.Log($"Player selected: {choice}");
        if (_gameController == null)
        {
            Debug.LogError("Cannot set player choice: GameController reference is missing.");
            return;
        }
        _gameController.SetPlayerChoice(choice);
        if (shootButton != null) shootButton.interactable = true;
        
        // Update player choice display
        if (playerChoiceText != null) playerChoiceText.text = $"Your Choice: {choice}";
    }
    
    public void OnShoot()
    {
        if (_gameController == null)
        {
            Debug.LogError("Cannot play round: GameController reference is missing.");
            return;
        }
        // Use GameController to play the round and get results
        GameResult result = _gameController.PlayRound();
        
        // Update UI with results from GameController
        if (computerChoiceText != null) computerChoiceText.text = $"Computer: {result.ComputerChoice}";
        if (resultText != null) resultText.text = $"Result: {result.Result}";
        
        UpdateScoreDisplay();
        
        // Disable choice buttons and shoot button
        SetChoiceButtonsInteractable(false);
        if (shootButton != null) shootButton.interactable = false;
        if (replayButton != null) replayButton.interactable = true;
    }
    
    public void OnReplay()
    {
        ResetUI();
        // set buttons for new round
        SetChoiceButtonsInteractable(true);
        //shootButton.setacti
        if (shootButton != null) shootButton.interactable = false;
        if (replayButton != null) replayButton.interactable = false;
        if (_gameController != null) _gameController.ResetRound();
        else Debug.LogWarning("Replay requested but GameController reference is missing.");
    }
    
    public void   SetChoiceButtonsInteractable(bool interactable)
    {
        if (rockButton != null) rockButton.interactable = interactable;
        if (paperButton != null) paperButton.interactable = interactable;
        if (scissorsButton != null) scissorsButton.interactable = interactable;
    }
    
    public void ResetUI()
    {
        if (playerChoiceText != null) playerChoiceText.text = "Your Choice: None";
        if (computerChoiceText != null) computerChoiceText.text = "Computer: None";
        if (resultText != null) resultText.text = "Result: Make your choice!";
    }
    
    public void UpdateScoreDisplay()
    {
        if (scoreText == null) return;
        
        // Ensure we have a valid GameController reference; try to find it if missing
        if (_gameController == null)
        {
            _gameController = FindObjectOfType<GameController>();
            if (_gameController == null)
            {
                scoreText.text = "Score - Player: 0 | Computer: 0";
                return;
            }
        }
        
        int playerScore = _gameController.GetPlayerScore();
        int computerScore = _gameController.GetComputerScore();
        scoreText.text = $"Score - Player: {playerScore} | Computer: {computerScore}";
    }
    
    public Sprite GetSpriteForChoice(Choice choice)
    {
        return choice switch
        {
            Choice.Rock => rockSprite,
            Choice.Paper => paperSprite,
            Choice.Scissors => scissorsSprite,
            _ => null
        };
    }
}