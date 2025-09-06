using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class PlayerController : Singleton<PlayerController>
{
    public float moveSpeed;
   
    public GameObject snakeTail;
    public GameObject snakeBody;
    public GameObject snakeHead;
    public GameObject body;
    public bool _isRotating = false;

    private Rigidbody2D rb;
    public List<GameObject> snakeBodys = new List<GameObject>();
    private bool _canRotate = true;
    [SerializeField] private int dirX; 
    [SerializeField] private int dirY;
    private Vector3 snakeHeadPosition;
    public Vector3 spawnBodyPosition;

    public (int, int) GetDirection()
    {
        return (dirX, dirY);
    }

    public Vector3 GetSnakeHeadPosition()
    {
        return snakeHeadPosition;
    }
    
    private void OnEnable()
    {
        GameEvents.AddBody += AddBody;
    }

    private void OnDisable()
    {
        GameEvents.AddBody -= AddBody;
    }

    private void AddBody()
    {
        if(snakeBodys.Count == 0)
            spawnBodyPosition = snakeHead.transform.position;
        else
        {
            spawnBodyPosition = snakeBodys[snakeBodys.Count - 1].transform.position;
        }
        
        
       
        GameObject _snakeBody = Instantiate(snakeBody, spawnBodyPosition, Quaternion.identity);
        _snakeBody.GetComponent<SnakeBody>();
        _snakeBody.transform.SetParent(body.transform);
        spawnBodyPosition = _snakeBody.transform.position;
        snakeBodys.Add(_snakeBody);
        
        
    }
    
    private void Start()
    {
        snakeHeadPosition = gameObject.transform.position;
        spawnBodyPosition = gameObject.transform.position;
        rb = GetComponent<Rigidbody2D>();
        dirX = 0;
        dirY = -1;
    }

    private void FixedUpdate()
    {
        Move();     
        MoveHandler();
       
    }

    public void Move()
    {
        if (dirX == 0)
        {
            gameObject.transform.Translate(Vector2.up * dirY * moveSpeed * Time.deltaTime);
        }

        if (dirY == 0)
        {
            gameObject.transform.Translate(Vector2.right * dirX * moveSpeed * Time.deltaTime);
        }
    }

    private void MoveHandler()
    {
        if (!_isRotating)
        {

            if (Input.GetKey(KeyCode.W) && dirY == 0 && _canRotate)
            {
                _canRotate = false;
                Vector3 _rotation = snakeHead.transform.eulerAngles;
                if (dirX == 1)
                {
                    _rotation.z += 90f;
                }

                if (dirX == -1)
                {
                    _rotation.z -= 90f;
                }


                snakeHead.transform.DOLocalRotate(_rotation, 0.2f);

                
                
                snakeHeadPosition = snakeHead.transform.position;
                dirY = 1;
                dirX = 0;
                DOVirtual.DelayedCall(0.2f, () => { _canRotate = true; });

            }

            if (Input.GetKey(KeyCode.S) && dirY == 0 && _canRotate)
            {
                _canRotate = false;

                Vector3 _rotation = snakeHead.transform.eulerAngles;

                if (dirX == 1)
                {
                    _rotation.z -= 90f;
                }

                if (dirX == -1)
                {
                    _rotation.z += 90f;
                }

                snakeHead.transform.DOLocalRotate(_rotation, 0.2f);

                
                
                snakeHeadPosition = snakeHead.transform.position;
                dirY = -1;
                dirX = 0;
                DOVirtual.DelayedCall(0.2f, () => { _canRotate = true; });
            }

            if (Input.GetKey(KeyCode.A) && dirX == 0 && _canRotate)
            {
                _canRotate = false;

                Vector3 _rotation = snakeHead.transform.eulerAngles;
                if (dirY == 1)
                {
                    _rotation.z += 90f;
                }

                if (dirY == -1)
                {
                    _rotation.z -= 90f;
                }

                snakeHead.transform.DOLocalRotate(_rotation, 0.2f);

                
                
                snakeHeadPosition = snakeHead.transform.position;
                dirY = 0;
                dirX = -1;
                DOVirtual.DelayedCall(0.2f, () => { _canRotate = true; });
            }

            if (Input.GetKey(KeyCode.D) && dirX == 0 && _canRotate)
            {
                _canRotate = false;

                Vector3 _rotation = snakeHead.transform.eulerAngles;
                if (dirY == 1)
                {
                    _rotation.z -= 90f;
                }

                if (dirY == -1)
                {
                    _rotation.z += 90f;
                }

                snakeHead.transform.DOLocalRotate(_rotation, 0.2f);

                
                snakeHeadPosition = snakeHead.transform.position;
                dirY = 0;
                dirX = 1;
                DOVirtual.DelayedCall(0.2f, () => { _canRotate = true; });
            }
        }
    }

    public void RotateSnakeTail()
    {
        Vector3 _rotation = snakeTail.transform.eulerAngles;
        _rotation = Quaternion.Euler(_rotation) * gameObject.transform.eulerAngles;
        snakeTail.transform.DOLocalRotate(_rotation, 0.2f);
    }

}
