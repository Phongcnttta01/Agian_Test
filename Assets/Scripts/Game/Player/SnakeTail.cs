using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SnakeTail : MonoBehaviour
{

    private void Update()
    {
        if (gameObject.transform.position == PlayerController.Instance.GetSnakeHeadPosition())
        {
            PlayerController.Instance.RotateSnakeTail();
        }
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("BorderUp"))
        {
            
            var pos = gameObject.transform.position;
            int dirX = PlayerController.Instance.GetDirection().Item1;
            int dirY = PlayerController.Instance.GetDirection().Item2;

            pos.y -= 12f;
            gameObject.transform.position = pos;
        }
        
        if (collision.CompareTag("BorderBottom"))
        {
            
            var pos = gameObject.transform.position;
            int dirX = PlayerController.Instance.GetDirection().Item1;
            int dirY = PlayerController.Instance.GetDirection().Item2;

            pos.y += 12f;
            gameObject.transform.position = pos;
        }
        
        if (collision.CompareTag("BorderLeft"))
        {
            
            var pos = gameObject.transform.position;
            int dirX = PlayerController.Instance.GetDirection().Item1;
            int dirY = PlayerController.Instance.GetDirection().Item2;

            pos.x += 19f;
            gameObject.transform.position = pos;
        }
        
        if (collision.CompareTag("BorderLeft"))
        {
            
            var pos = gameObject.transform.position;
            int dirX = PlayerController.Instance.GetDirection().Item1;
            int dirY = PlayerController.Instance.GetDirection().Item2;

            pos.x -= 19f;
            gameObject.transform.position = pos;
        }

        
    }
}
