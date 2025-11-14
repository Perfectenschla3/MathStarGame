using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
   
    public GameManager gameManager;
    public float moveSpeed = 10f; 
    public GameObject correct_answer_particalPrefab;
    public AudioClip correctSoundEffect;


    private float fixedYPosition;
    private Camera mainCamera;
    private Rigidbody2D rb;

    void Start()
    {
        mainCamera = Camera.main;
        fixedYPosition = transform.position.y;

  
        rb = GetComponent<Rigidbody2D>();

        
        GetComponent<SpriteRenderer>().sortingLayerName = "FallingNumbers";
        GetComponent<SpriteRenderer>().sortingOrder = 10;
    }

    
    void FixedUpdate()
    {
        if (Time.timeScale == 0f || gameManager == null || mainCamera == null) return;


        Vector3 screenPosition = Input.mousePosition;
        screenPosition.z = mainCamera.transform.position.z * -1;
        Vector3 worldPosition = mainCamera.ScreenToWorldPoint(screenPosition);

        float targetX = worldPosition.x;
        Vector3 targetPosition = new Vector3(targetX, fixedYPosition, transform.position.z);

        Vector3 newPos = Vector3.MoveTowards(rb.position, targetPosition, moveSpeed * Time.fixedDeltaTime);
        rb.MovePosition(newPos);
    }

  
    void OnTriggerEnter2D(Collider2D other)
    {
        if (gameManager == null) return;

        
        if (other.gameObject.CompareTag("CorrectNumber"))
        {
         

        
            if (correct_answer_particalPrefab != null)
            {
                Instantiate(correct_answer_particalPrefab, transform.position, Quaternion.identity);
            }

           
            if (correctSoundEffect != null)
            {
                AudioSource.PlayClipAtPoint(correctSoundEffect, transform.position);
            }

            other.GetComponent<NumberObject>().MarkAsCaught();

            gameManager.CorrectAnswerCaught();
            Destroy(other.gameObject);
        }
        
        else if (other.gameObject.CompareTag("WrongNumber"))
        {

            gameManager.GameOver();
            Destroy(other.gameObject);
        }
    }

}