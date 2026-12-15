using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class FruitBehavior : MonoBehaviour
{ 

    [SerializeField]
    private int sizeNumber;
    public int SizeNumber => sizeNumber;

    [SerializeField]
    private List<int> scorePoints = new List<int>();
    public GameManager GameManager;

    public FruitSpawner Spawner;

    public CloudController Cloud;
    private bool isMerging = false;
    private Rigidbody2D rb;
    private bool isDropping = false;
    public bool IsDropping => isDropping;
   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.simulated = false;
    }
    public void Initialize(FruitSpawner spawner, GameManager gameManager)
    {
        Spawner = spawner;
        GameManager = gameManager;
        GameManager.OnRestart += Restart; 
    }
    private void OnDestroy()
    {
        GameManager.OnRestart -= Restart;
    }

    // Update is called once per frame
    void Update()
    {
        if (isDropping)
        {
            return;
        }

        gameObject.transform.position = Cloud.gameObject.transform.position + Cloud.Offset;

    }
    public void Drop()
    {
        rb.simulated = true;
        isDropping = true;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        FruitBehavior opponent = collision.gameObject.GetComponent<FruitBehavior>();
        if(opponent == null || opponent.isMerging)
        {
            return;
        }
        int oppentSizeNumber = opponent.SizeNumber;

        if(oppentSizeNumber != sizeNumber)
        {
            return;
        }

        isMerging = true;
        opponent.isMerging = true;

        Vector3 spawnPoint = (transform.position + collision.gameObject.transform.position) / 2;
        int newSizeNumber = sizeNumber + 1;

        Destroy(gameObject);
        Destroy(opponent.gameObject);

        if(newSizeNumber <= Spawner.MaxSizeNumber)
        {
            Spawner.SpawnFruit(spawnPoint, newSizeNumber, true);
            GameManager.ScoreUpdate(scorePoints[newSizeNumber]);
            GameManager.PlaySE();
            return;
        }
        GameManager.ScoreUpdate(scorePoints[newSizeNumber]);
        GameManager.PlaySE();
    }

    private void Restart()
    {
        Destroy(gameObject);
    }
   

}
