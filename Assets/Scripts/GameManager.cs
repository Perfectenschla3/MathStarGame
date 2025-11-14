using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    
    public TMP_Text scoreText;
    public TMP_Text questionText;
    public TMP_Text countdownText;
    public GameObject gameOverPanel;
    public TMP_Text finalScoreText;
    public TMP_Text bestScoreText;
   

    public GameObject fallingNumberPrefab;

    public int correctAnswer;
    private int score = 0;
    private string starSpriteTag = "<sprite=0>";
    private bool isGameOver = false;

    private Coroutine currentWaveCoroutine;

    [Header("Spawn Ayarlarý")]
    public List<float> spawnLanes = new List<float> { -2.0f, -1.0f, 0f, 1.0f, 2.0f };
    public float spawnYPosition = 12.0f;
    public int numberOfWrongAnswers = 4;
    public float spawnHeightVariation = 3.0f;

    [Header("Akýþ Ayarlarý")]
    public float initialWaveDelay = 1.0f;
    public float timeBetweenWaves = 3.5f;
    public float spawnDelayMin = 0.05f;
    public float spawnDelayMax = 0.2f;


    void Start()
    {
        isGameOver = false;
        score = 0;
        Time.timeScale = 1f;

        UpdateScoreText();
        gameOverPanel.SetActive(false);

        StopAllCoroutines();
        StartCoroutine(StartGameSequence());
    }

    void UpdateScoreText()
    {
        scoreText.text = "Score:" + score;
    }


    void GenerateNewQuestion()
    {
        if (isGameOver) return;
        int numA, numB, resultC, questionType;

        numA = Random.Range(0, 101);
        numB = Random.Range(0, 101);
        resultC = numA + numB;

        questionType = Random.Range(0, 3);

        if (questionType == 0) { questionText.text = numA + " + " + numB + " = " + starSpriteTag; correctAnswer = resultC; }
        else if (questionType == 1) { questionText.text = numA + " + " + starSpriteTag + " = " + resultC; correctAnswer = numB; }
        else { questionText.text = starSpriteTag + " + " + numB + " = " + resultC; correctAnswer = numA; }
    }


    public void CorrectAnswerCaught()
    {
        if (isGameOver) return;

        score += 10;
        UpdateScoreText();

        if (currentWaveCoroutine != null)
        {
            StopCoroutine(currentWaveCoroutine);
            currentWaveCoroutine = null;
        }

        ClearTheBoard();
        StartCoroutine(StartNextWaveSequence());
    }


    public void GameOver()
    {
        if (isGameOver) return;
        isGameOver = true;

        if (currentWaveCoroutine != null)
        {
            StopCoroutine(currentWaveCoroutine);
            currentWaveCoroutine = null;
        }

        ClearTheBoard();
        Time.timeScale = 0f;

        int bestScore = PlayerPrefs.GetInt("Best Score", 0);
        if (score > bestScore)
        {
            bestScore = score;
            PlayerPrefs.SetInt("Best Score", bestScore);
        }
        finalScoreText.text = "SCORE: " + score;
        bestScoreText.text = "BEST: " + bestScore;
        gameOverPanel.SetActive(true);
    }


    public void RetryGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }


    IEnumerator StartGameSequence()
    {
        GenerateNewQuestion();
        questionText.gameObject.SetActive(true);
        countdownText.gameObject.SetActive(true);
        countdownText.text = "3"; yield return new WaitForSeconds(1.0f);
        countdownText.text = "2"; yield return new WaitForSeconds(1.0f);
        countdownText.text = "1"; yield return new WaitForSeconds(1.0f);
        countdownText.gameObject.SetActive(false);
        questionText.gameObject.SetActive(false);

        yield return new WaitForSeconds(initialWaveDelay);
        StartNewWave();
    }

    IEnumerator StartNextWaveSequence()
    {
        yield return new WaitForSeconds(timeBetweenWaves);
        GenerateNewQuestion();
        questionText.gameObject.SetActive(true);
        yield return new WaitForSeconds(1.5f); 
        questionText.gameObject.SetActive(false);

        StartNewWave();
    }


    void StartNewWave()
    {
        if (isGameOver) return;

     

        currentWaveCoroutine = StartCoroutine(SpawnSingleWave());
    }


    IEnumerator SpawnSingleWave()
    {
        if (isGameOver) yield break;

        int answerForThisWave = correctAnswer;
        List<float> availableLanes = new List<float>(spawnLanes);
        ShuffleList(availableLanes);

        List<int> numbersToSpawn = new List<int>();
        numbersToSpawn.Add(answerForThisWave);

        List<int> wrongAnswers = new List<int>();
        for (int i = 0; i < numberOfWrongAnswers; i++)
        {
            wrongAnswers.Add(GenerateWrongAnswer(answerForThisWave, wrongAnswers));
        }

        numbersToSpawn.AddRange(wrongAnswers);
        ShuffleList(numbersToSpawn);

        int numbersToCreate = Mathf.Min(numbersToSpawn.Count, availableLanes.Count);

        for (int i = 0; i < numbersToCreate; i++)
        {
            if (isGameOver) yield break;

            int numberValue = numbersToSpawn[i];
            float spawnX = availableLanes[i];
            float randomY = spawnYPosition + Random.Range(-spawnHeightVariation, spawnHeightVariation);
            Vector3 spawnPos = new Vector3(spawnX, randomY, -5); 
            GameObject numberObj = Instantiate(fallingNumberPrefab, spawnPos, Quaternion.identity);

            bool isCorrect = (numberValue == answerForThisWave);
            numberObj.GetComponent<NumberObject>().Initialize(numberValue, isCorrect);

            yield return new WaitForSeconds(Random.Range(spawnDelayMin, spawnDelayMax));
        }
        currentWaveCoroutine = null;
    }


    void ClearTheBoard()
    {
        GameObject[] wrongNumbers = GameObject.FindGameObjectsWithTag("WrongNumber");
        foreach (GameObject number in wrongNumbers) { Destroy(number); }

        GameObject[] correctNumbers = GameObject.FindGameObjectsWithTag("CorrectNumber");
        foreach (GameObject number in correctNumbers) { Destroy(number); }
    }

    int GenerateWrongAnswer(int currentCorrectAnswer, List<int> currentWrongAnswers)
    {
        int wrongNum;
        do
        {
            wrongNum = Random.Range(0, 101);
        }
        while (wrongNum == currentCorrectAnswer || currentWrongAnswers.Contains(wrongNum));
        return wrongNum;
    }

    void ShuffleList<T>(List<T> list)
    {
        System.Random rng = new System.Random();
        int n = list.Count;
        while (n > 1)
        {
            n--;
            int k = rng.Next(n + 1);
            T value = list[k];
            list[k] = list[n];
            list[n] = value;
        }
    }
}