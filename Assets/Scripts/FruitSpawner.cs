using UnityEngine;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;

public class FruitSpawner : MonoBehaviour
{
    [SerializeField]
    private List<GameObject> Fruits = new List<GameObject>();

    [SerializeField]
    GameManager gameManager; 

    [SerializeField]
    private CloudController cloud;
    public int MaxSizeNumber =>  Fruits.Count - 1;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void SpawnFruit(Vector3 spawnPoint,int sizeNumber, bool isMerging)
    {
        FruitBehavior newFruit = Instantiate(Fruits[sizeNumber], spawnPoint, Fruits[sizeNumber].transform.rotation).GetComponent<FruitBehavior>();
        newFruit.Spawner = this;
        newFruit.GameManager = gameManager;
        if (isMerging)
        {
            newFruit.Drop();
            return;
        }
        newFruit.Cloud = cloud;
        cloud.SetFruit(newFruit);
    }
   
}
