using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Arm : MonoBehaviour
{
    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _minY;
    [SerializeField] public BoxColor _targetColor;

    public bool _isMoving;
    private float _initY;
    private bool _movingUp;

    void Start()
    {
        _isMoving = false;

        _initY = this.transform.localPosition.y;
        _movingUp = false;
    }

    void Update()
    {
        if(_isMoving)
        {
            float direction = _movingUp ? 1.0f : -1.0f;
            this.transform.localPosition = new Vector2(transform.localPosition.x, transform.localPosition.y + (direction*_moveSpeed*Time.deltaTime));

            if (_movingUp && transform.localPosition.y >= _initY)
            {
                transform.localPosition = new Vector3(transform.localPosition.x, _initY, transform.localPosition.z);
                _movingUp = false;
                _isMoving = false;
            }
            
            else if (!_movingUp && transform.localPosition.y <= _minY)
            {
                _movingUp = true;
            }       
        }
    }
}
