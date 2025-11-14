using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class NumberObject : MonoBehaviour
{
    public TextMeshPro numberText;

    private bool isCorrectNumber;
    private GameManager gameManager;
    private bool wasCaught = false;
  

    void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
    }

    public void Initialize(int numberValue, bool isItCorrect)
    {
        if (numberText != null)
            numberText.text = numberValue.ToString();

        isCorrectNumber = isItCorrect;
        this.gameObject.tag = isCorrectNumber ? "CorrectNumber" : "WrongNumber";
    }

    public void MarkAsCaught()
    {
        wasCaught = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
       
        if (other.CompareTag("Floor"))
        {
            if (isCorrectNumber && !wasCaught)
            {
                if (gameManager != null)
                {
                    gameManager.GameOver();
                }
            }
            Destroy(this.gameObject);
        }
    }
}