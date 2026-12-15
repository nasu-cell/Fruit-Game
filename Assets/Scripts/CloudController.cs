using UnityEngine;
using System;

public class CloudController : MonoBehaviour
{
    [SerializeField]
    private PlayerInput playerInput;

    [SerializeField]
    private GameManager gameManager;

    [SerializeField]
    private float speed;
    [SerializeField]
    private FruitBehavior targetFruit;
    [SerializeField]
    private Vector3 offSet;
    public Vector3 Offset => offSet;
    [SerializeField]
    private float minX;
    [SerializeField]
    private float maxX;
    public event Action OnFruitDropped;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    private void OnEnable()
    {
        playerInput.OnDrop += DropFruit;
        gameManager.OnGameOver += GameOver;
    }
    private void OnDisable()
    {
        playerInput.OnDrop -= DropFruit;
        gameManager.OnGameOver -= GameOver;
    }
    // Update is called once per frame
    void Update()
    {
        if (gameManager.IsPlaying)
        { 
            transform.position += new Vector3(playerInput.Move, 0, 0) * speed * Time.deltaTime;

            Vector3 pos = transform.position;
            pos.x = Mathf.Clamp(pos.x, minX, maxX);
            transform.position = pos;
        }
    }
    public void SetFruit(FruitBehavior fruit)
    {
        targetFruit = fruit;
    }
    public void DropFruit()
    {
        if(targetFruit == null)
        {
            return;
        }
        targetFruit.Drop();
        targetFruit = null;
        OnFruitDropped?.Invoke();
    }
    private void GameOver()
    {
        if (targetFruit == null)
        {
            return;
        }
        Destroy(targetFruit.gameObject); 
        targetFruit = null;
    }
}
