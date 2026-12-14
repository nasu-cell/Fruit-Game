using UnityEngine;

public class Border : MonoBehaviour
{
    [SerializeField]
    private GameManager gameManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        FruitBehavior fruit = collision.GetComponent<FruitBehavior>();
        if (fruit.IsDropping)
        {
            gameManager.GameOver();
        }
    }
}
