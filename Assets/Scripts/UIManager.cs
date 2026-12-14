using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class UIManager : MonoBehaviour
{
    [SerializeField]
    private TMP_Text scoreText;
    [SerializeField]
    private Image nextSprite;

    [SerializeField]
    private List<Sprite> fruitSprites = new List<Sprite>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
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
    }
}
