using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class AppleSpawner : MonoBehaviour
{
    public GameObject ApplePrefab;
    public int height;
    public int width;
    
    private Vector3 spawnPosition;
    
    private void OnEnable()
    {
        GameEvents.EatApple += EatApple;
    }

    private void OnDisable()
    {
        GameEvents.EatApple -= EatApple;
    }

    private void Start()
    {
        CreateApple();
    }

    private void EatApple()
    {
        // Can be spawn more
        DOVirtual.DelayedCall(1f, () =>
        {
            CreateApple();
            
        });
        
        // Can be add more body snake
        
        
        Debug.Log("Apple");
    }

    private void CreateApple()
    {
        float x = Random.Range(-width, width);
        float y = Random.Range(-height, height);
        
        spawnPosition = new Vector3(x, y, 0);
        Instantiate(ApplePrefab, spawnPosition, Quaternion.identity);
    }
}
