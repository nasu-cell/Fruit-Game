using UnityEngine;

public class CloudController : MonoBehaviour
{
    [SerializeField]
    private PlayerInput playerInput;
    [SerializeField]
    private float speed;
    [SerializeField]
    private FruitBehavior targetFruit;
    [SerializeField]
    private Vector3 offSet;
    public Vector3 Offset => offSet;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    private void OnEnable()
    {
        playerInput.OnDrop += DropFruit;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += new Vector3(playerInput.Move, 0, 0) * speed * Time.deltaTime;
    }
    public void SetFruit(FruitBehavior fruit)
    {
        targetFruit = fruit;
    }
    public void DropFruit()
    {
        targetFruit.Drop();
    }
}
