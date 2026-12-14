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
    float delayTime;
    private Vector3 spawnPoint;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int n = UnityEngine.Random.Range(0, 5);
        SpawnNext(n);
    }
    private void OnEnable()
    {
        playerInput.OnDrop += OnDrop;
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
        int n = UnityEngine.Random.Range(0, 5);
        SpawnNext(n);
    }
    private void SpawnNext(int sizeNumber)
    {
        spawnPoint = cloudController.gameObject.transform.position + cloudController.Offset;
        fruitSpawner.SpawnFruit(spawnPoint, sizeNumber, false);
    }
}
