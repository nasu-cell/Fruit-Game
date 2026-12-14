using Cysharp.Threading.Tasks;
using System;
using UnityEngine;
public class GameManager : MonoBehaviour
{ 
    [SerializeField]
    private PlayerInput playerInput;
    [SerializeField]
    private FruitSpawner fruitSpawner;
    [SerializeField]
    private CloudController cloudController;
    [SerializeField]
    private UIManager uiManager;
    [SerializeField]
    float delayTime;
    private Vector3 spawnPoint;
    private int nextSizeNumber;
    public int NextSizeNumber => nextSizeNumber;
    private int score;
    private bool isPlaying;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int n = UnityEngine.Random.Range(0, 5);
        nextSizeNumber = UnityEngine.Random.Range(0, 5);
        SpawnNext(n);
    }
    private void OnEnable()
    {
        cloudController.OnFruitDropped += OnDrop;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnDrop()
    {
        SpawnDelay().Forget();
    }
    private async UniTask SpawnDelay()
    {
        await UniTask.Delay(TimeSpan.FromSeconds(delayTime));
        SpawnNext(nextSizeNumber);
    }
    private void SpawnNext(int sizeNumber)
    {
        spawnPoint = cloudController.gameObject.transform.position + cloudController.Offset;
        fruitSpawner.SpawnFruit(spawnPoint, sizeNumber, false);
        nextSizeNumber =  UnityEngine.Random.Range(0, 5);
        uiManager.NextFruitDisplay(nextSizeNumber);
    }
    public void ScoreUpdate(int point)
    {
        score += point;
        uiManager.ScoreDisplay(score);

    }
}
