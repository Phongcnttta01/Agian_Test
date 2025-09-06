using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class BodyManager : MonoBehaviour
{
    public GameObject snakeHead;
    public List<GameObject> bodyParts = new List<GameObject>();

    private void Start()
    {
        bodyParts.Add(snakeHead);
        bodyParts = PlayerController.Instance.snakeBodys;
    }
    
    private void FixedUpdate()
    {
        if (bodyParts.Count >= 2)
        {
            
                for(int i = 1; i<bodyParts.Count; i++)
                {
                    bodyParts[i].transform.DOMove(bodyParts[i-1].transform.position, 1f);
                    bodyParts[i].transform.DORotate(bodyParts[i-1].transform.eulerAngles, 0.5f);
                }
            
        }
    }
}
