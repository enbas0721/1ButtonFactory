using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum BoxType {Player, CPU}
public enum BoxColor {Red = 0,Blue = 1,Green = 2};
public class Box : MonoBehaviour
{
    [SerializeField] public GameObject[] _buttons;
    [SerializeField] private AudioClip _missedSE;

    public BoxType _boxType;
    public BoxColor _boxColor;
    private FlowManager _manager;

    private float _moveSpeed;
    private float _posY;
    private bool _isCounted;

    public float _generatedTime;
    private float _startTime;
    public Vector3 _generatedPos;

    private bool _isShocked;

    private AudioSource _audioSource;

    public void Initialize(FlowManager manager, BoxType boxType, Vector3 initPos)
    {
        _manager = manager;
        
        _moveSpeed = _manager._moveSpeed;
        _posY = _manager._posY;
        _startTime = _manager._startTime;

        _boxType = boxType;

        _generatedTime = Time.time - _startTime;
        _generatedPos = initPos;
        _isCounted = false;

        BoxColor boxColor = (BoxColor)Random.Range(0,3);
        _buttons[(int)boxColor].SetActive(true);
        _boxColor = boxColor;

        _manager._buttonsList.Add(this);   

        _isShocked = false;
        _audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (_boxType == BoxType.Player)
        {
            if (((Time.time - _generatedTime) > 0.15f) && !_isCounted)
            {
                _manager.ScoreUp();
                _isCounted = true;
            }
        }
        if (!_isShocked)
        {
            Move();   
        }
        else
        {
            Shocked();
        }
    }

    private void OnTriggerEnter2D(Collider2D other) {
        if (other.tag == "Box")
        {
            GameObject otherObj = other.gameObject;
            if (otherObj.GetComponent<Box>()._generatedTime < _generatedTime)
            {
                if (_boxType == BoxType.Player)
                {
                    _audioSource.PlayOneShot(_missedSE);
                    _manager.ScoreDown();
                    otherObj.GetComponent<Box>()._isShocked = true;
                }
                else
                {
                    _manager._buttonsList.Remove(gameObject.GetComponent<Box>());
                    Destroy(gameObject);    
                }
            }
        }
    }

    private void Move(){
        Vector2 currentPos = this.transform.localPosition;
        this.transform.localPosition = new Vector2(currentPos.x - (_moveSpeed * Time.deltaTime), _posY);
    }

    private void Shocked()
    {
        Vector2 currentPos = this.transform.localPosition;
        this.transform.localPosition = new Vector2(currentPos.x - (_moveSpeed * Time.deltaTime), currentPos.y - (_moveSpeed * Time.deltaTime * 2));
        if (currentPos.y < -1000f )
        {
            _manager._buttonsList.Remove(gameObject.GetComponent<Box>());
            Destroy(gameObject);   
        }
    }
}
