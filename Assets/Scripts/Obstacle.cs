using System.Collections.Generic;
using UnityEngine;

public class Obstacle : MonoBehaviour
{
    [SerializeField]
    private List<Transform> transBlades;
    

    [SerializeField] private float _minSpeed = 1f, _maxSpeed = 3f;
    [SerializeField] private float _minMoveTime = 0.5f, _maxMoveTime = 2f;

    private float currentSpeed;
    private float moveTime;
    private float currentMoveTime;
    private int moveDirection; // 1 for right, -1 for left

    private void Awake()
    {
        SetRandomMove();
        currentMoveTime = 0f;
    }

    private void Update()
    {
        currentMoveTime += Time.deltaTime;
        if (currentMoveTime > moveTime)
        {
            SetRandomMove();
            currentMoveTime = 0f;
        }


        // Check if any blade is out of screen bounds
        if (transBlades != null && transBlades.Count > 0)
        {
            Camera cam = Camera.main;
            if (cam != null)
            {
                float leftEdge = cam.ViewportToWorldPoint(new Vector3(0, 0.5f, 0)).x;
                float rightEdge = cam.ViewportToWorldPoint(new Vector3(1, 0.5f, 0)).x;
                foreach (var blade in transBlades)
                {
                    if (blade == null) continue;
                    float bladeX = blade.position.x;
                    if ((moveDirection == 1 && bladeX >= rightEdge) || (moveDirection == -1 && bladeX <= leftEdge))
                    {
                        moveDirection *= -1;
                        break;
                    }
                }
            }
        }
    }

    private void FixedUpdate()
    {
        if (GameManager.Instance.IsInitialized == false)
        {
            return;
        }
        
        transform.position += Vector3.right * currentSpeed * moveDirection * Time.fixedDeltaTime;
    }

    private void SetRandomMove()
    {
        currentSpeed = _minSpeed + (_maxSpeed - _minSpeed) * 0.1f * Random.Range(0, 11);
        moveTime = _minMoveTime + (_maxMoveTime - _minMoveTime) * 0.1f * Random.Range(0, 11);
        moveDirection = Random.Range(0, 2) == 0 ? 1 : -1;
    }
}
