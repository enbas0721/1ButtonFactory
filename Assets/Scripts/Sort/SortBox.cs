using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SortBox : MonoBehaviour
{
    [SerializeField] public GameObject[] _buttons;
    [SerializeField] private GameObject _plus1Obj;
    private BoxColor _boxColor;
    private SortManager _manager;
    private GameObject _canvas;

    private GameObject _targetObj;
    private Arm _armObj;
    private float _moveSpeed;
    private float _posY;
    private bool _isCounted;
    private BoxCollider2D _col;

    public void Initialize(SortManager manager, int color)
    {
        _manager = manager;
        
        _targetObj = null;

        _moveSpeed = _manager._moveSpeed;
        _posY = _manager._posY;
        _canvas = _manager._canvas;

        int boxColor = color;
        _buttons[boxColor].SetActive(true);

        _boxColor = (BoxColor)boxColor;

        _col = this.GetComponent<BoxCollider2D>();

        _isCounted =false;
    }

    void Update()
    {
        if (_targetObj == null)
        {
            Move();
        }
        else
        {
            Follow();    
        }
    }

    private void OnTriggerEnter2D(Collider2D other) {
        if (other.tag == "Arm")
        {
            _targetObj = other.gameObject;
            _armObj = other.gameObject.GetComponent<Arm>();
            if (!_isCounted && (_boxColor == _armObj._targetColor))
            {
                GameObject obj = Instantiate(_plus1Obj, _canvas.transform);
                obj.transform.localPosition = new Vector3(this.transform.localPosition.x - 100f, this.transform.localPosition.y,0);
                _manager.ScoreUp();
                _isCounted = true; 
            }
        }
        if (other.tag == "SortBelt")
        {
            if (_armObj != null)
            {
                if (!_armObj._isMoving)
                {
                    _targetObj = other.gameObject;
                    _col.enabled = false;
                }   
            }
        }
    }

    private void Move(){
        Vector2 currentPos = this.transform.localPosition;
        this.transform.localPosition = new Vector2(currentPos.x - (_moveSpeed * Time.deltaTime), _posY);
    }

    private void Follow(){
        Vector2 targetPos = new Vector2(_targetObj.transform.localPosition.x,_targetObj.transform.localPosition.y);
        this.transform.localPosition = targetPos;
    }
}
