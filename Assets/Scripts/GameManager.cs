using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.SceneManagement;
public class GameManager : MonoBehaviour
{
    [SerializeField]
    private FruitSpawner fruitSpawner;
    [SerializeField]
    private CloudController cloudController;
    [SerializeField]
    private UIManager uiManager;

    [SerializeField]
    private AudioManager audioManager;

    [SerializeField]
    float delayTime;
    private Vector3 spawnPoint;
    private int nextSizeNumber;
    public int NextSizeNumber => nextSizeNumber;
    private int score;
    private bool isPlaying = false;
    public bool IsPlaying => isPlaying;
    public event Action OnRestart;
    public event Action OnGameOver;
    private CancellationTokenSource spawnCts;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameStart().Forget();
    }
    private void OnEnable()
    {
        cloudController.OnFruitDropped += OnDrop;
    }
    private void OnDisable()
    {
        cloudController.OnFruitDropped -= OnDrop;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private async UniTask GameStart()
    {
        ResetSpawnCts();
        audioManager.PlayBGM();
        int startSizeNumber = UnityEngine.Random.Range(0, 5);
        nextSizeNumber = UnityEngine.Random.Range(0, 5);
        await uiManager.GameStartDisplay();
        isPlaying = true;
        SpawnNext(startSizeNumber);

    }
    private void OnDrop()
    {
        SpawnDelay(spawnCts.Token).Forget();
    }
    private async UniTask SpawnDelay(CancellationToken token)
    {
        bool canceled = await UniTask.Delay(TimeSpan.FromSeconds(delayTime), cancellationToken: token).SuppressCancellationThrow();
        if (canceled || !isPlaying)
        {
            return;
        }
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
    public void PlaySE()
    {
        audioManager.PlayMergeSE();
    }
    private void ResetSpawnCts()
    {
        spawnCts?.Cancel();
        spawnCts?.Dispose();
        spawnCts = CancellationTokenSource.CreateLinkedTokenSource(destroyCancellationToken);
    }

    public void Restart()
    {
        score = 0;
        OnRestart?.Invoke();
        GameStart().Forget();
    }
    public void GameOver()
    {
        audioManager.StopBGM();
        isPlaying = false;
        spawnCts.Cancel();
        OnGameOver?.Invoke();
        uiManager.GameOverDisplay(score);
    }
    public void ToTitle()
    {
        SceneManager.LoadScene("TitleScene");
    }
}
