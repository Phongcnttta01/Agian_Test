using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Apple : MonoBehaviour
{
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("SnakeHead"))
        {
            gameObject.SetActive(false);
            GameEvents.EatApple();
            GameEvents.AddBody();
        }
    }
}
