using UnityEngine;
using Cysharp.Threading.Tasks;

public class FruitBehavior : MonoBehaviour
{
    [SerializeField]
    private int sizeNumber;
    public int SizeNumber => sizeNumber;
    public FruitSpawner Spawner;
    private bool isMerging = false;
    private Rigidbody2D rb;
    private bool isDropping = false;
    public CloudController Cloud;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.simulated = false;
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
        }
    }
   

}
