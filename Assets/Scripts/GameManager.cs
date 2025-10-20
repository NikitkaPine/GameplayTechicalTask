using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting;
using System;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Time")]
    [SerializeField] private float startTime = 30f;
    [SerializeField] private float timeAdd = 5f;
    [SerializeField] private float timeSubtract = 10f;

    [Header("UI")]
    [SerializeField]private TextMeshProUGUI timerText;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TextMeshProUGUI newRecordScoreText;

    private float crntTime;
    private int score;
    private int newRecordScore;
    public bool isGameActive;
    [HideInInspector]public bool isWarningTime = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private void Start()
    {
        StartGame();
    }

    private void Update()
    {
        if (!isGameActive) return;

        crntTime -= Time.deltaTime;
        UpdateTimerUI();

        if (crntTime <= 0)
        {
            GameOver();
        }
    }

    private void StartGame()
    {
        crntTime = startTime;
        score = 0;
        scoreText.text = $"Score: {score.ToString()}";
        isGameActive = true;

        if(gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        UpdateTimerUI();
        AudioManager.Instance?.SetupAudio();
    }

    private void UpdateTimerUI()
    {
        if(timerText != null)
        {
            int minutes = (int)(crntTime / 60f);
            int seconds = (int)(crntTime % 60f);
            timerText.text = $"{minutes:00}:{seconds:00}";

            if (crntTime<= 10f)
            {
                if (!isWarningTime)
                {
                    isWarningTime = true;
                    AudioManager.Instance?.PlayLessTimeSound();
                }
                    
                timerText.color = Color.red;
              
            }
            else
            {
                isWarningTime = false;
                AudioManager.Instance?.StopLessTimeSound();
                timerText.color = Color.black;
            }
        }
    }
    
    private void GameOver()
    {
        bool isRecord = false;
        isGameActive = false;
        if(score > newRecordScore)
        {
            newRecordScore = score;
            isRecord = true;
        }
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            if (isRecord)
            {
                newRecordScoreText.text = $"NEW RECORD\n{newRecordScore}";
                AudioManager.Instance?.PlayNewScoreSound();
            }
            else
            {
                newRecordScoreText.text = $"YOUR SCORE\n{score}";
                AudioManager.Instance?.PlayGameOverSound();
            }
                
        }
    }

    public void RestartGame()
    {
        StartGame();

        Holes[] holes = FindObjectsOfType<Holes>();
        foreach (var hole in holes)
        {
            hole.RandomPosition();
        }

      
        BallController ball = FindObjectOfType<BallController>();
        if (ball != null)
            ball.ResetBall();
    }

    public void InGoodHole()
    {
        AddTime(timeAdd);
        AddScore(1);
        AudioManager.Instance?.PlayGoodSound();
    }

    private void AddTime(float timeAdd)
    {
        crntTime += timeAdd;
    }

    public void InBadHole()
    {
        SubtractTime(timeSubtract);
        AudioManager.Instance?.PlayBadSound();
    }

    public void AddScore(int point)
    {
        score += 1;
        scoreText.text = $"Score: {score.ToString()}";
    }

    private void SubtractTime(float timeSubtract)
    {
        crntTime -= timeSubtract;
        if (crntTime <= 0) crntTime = 0;
    }

    
}
