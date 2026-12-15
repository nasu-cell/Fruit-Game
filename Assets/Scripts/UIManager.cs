using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField]
    private GameManager gameManager;

    [SerializeField]
    private TMP_Text scoreText;
    [SerializeField]
    private Image nextSprite;

    [SerializeField]
    private GameObject resultPanel;

    [SerializeField]
    private TMP_Text resultText;

    [SerializeField]
    private List<Sprite> fruitSprites = new List<Sprite>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        nextSprite.enabled = false;
    }

    private void OnEnable()
    {
        gameManager.OnRestart += Restart;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void ScoreDisplay(int score)
    {
        scoreText.text = score.ToString();
    }
    public void NextFruitDisplay(int NexrSizeNumber)
    {
        nextSprite.sprite = fruitSprites[NexrSizeNumber];
        nextSprite.enabled = true;
    }
    public async UniTask GameStartDisplay()
    {
        await UniTask.Delay(TimeSpan.FromSeconds(2f));
    }
    public void GameOverDisplay(int score)
    {
        resultText.text = score.ToString();
        resultPanel.SetActive(true);

    }
    private void Restart()
    {
        ScoreDisplay(0);
        resultPanel.SetActive(false);
    }
}
