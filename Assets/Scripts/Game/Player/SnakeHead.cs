using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class SnakeHead : MonoBehaviour
{


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("BorderUp"))
        {
            PlayerController.Instance._isRotating = true;
            var pos = gameObject.transform.position;
            int dirX = PlayerController.Instance.GetDirection().Item1;
            int dirY = PlayerController.Instance.GetDirection().Item2;

            pos.y -= 12f;
            gameObject.transform.position = pos;
        }

        if (collision.CompareTag("BorderBottom"))
        {
            PlayerController.Instance._isRotating = true;
            var pos = gameObject.transform.position;
            int dirX = PlayerController.Instance.GetDirection().Item1;
            int dirY = PlayerController.Instance.GetDirection().Item2;

            pos.y += 12f;
            gameObject.transform.position = pos;
        }

        if (collision.CompareTag("BorderLeft"))
        {
            PlayerController.Instance._isRotating = true;
            var pos = gameObject.transform.position;
            int dirX = PlayerController.Instance.GetDirection().Item1;
            int dirY = PlayerController.Instance.GetDirection().Item2;

            pos.x += 19f;
            gameObject.transform.position = pos;
        }

        if (collision.CompareTag("BorderLeft"))
        {
            PlayerController.Instance._isRotating = true;
            var pos = gameObject.transform.position;
            int dirX = PlayerController.Instance.GetDirection().Item1;
            int dirY = PlayerController.Instance.GetDirection().Item2;

            pos.x -= 19f;
            gameObject.transform.position = pos;
        }

        PlayerController.Instance._isRotating = false;
    }
}

