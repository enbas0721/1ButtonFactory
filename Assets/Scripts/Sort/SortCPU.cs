using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class SortCPU : MonoBehaviour
{
    [SerializeField] private SortManager _manager;
    [SerializeField] private Arm _arm;
    [SerializeField] private Animator _animCPU;
    [SerializeField] private Animator _animButton;
    [SerializeField] private BoxColor _targetColor;
    [SerializeField] private float _targetX;
    [SerializeField] private AudioClip _pressed;

    private List<float> _takeTimeList = new List<float>();
    private int _takeTimeIndex;
    private float _startTime;
    private AudioSource _audioSource;

    void Start()
    {
        _startTime = Time.time;
        for (int i = 0; i < _manager._buttonsList.Count; i++)
        {
            Box b = _manager._buttonsList[i];
            if (b._boxColor == _targetColor)
            {
                float distance = b._generatedPos.x - _targetX;
                _takeTimeList.Add(b._generatedTime + (distance/_manager._moveSpeed));
            }
        }
        _takeTimeIndex = 0;
        _audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {   
        if (_takeTimeIndex < _takeTimeList.Count)
        {
            if ((Time.time - _startTime) > _takeTimeList[_takeTimeIndex])
            {
                _animCPU.SetTrigger("putTrigger");
                _animButton.SetTrigger("pressTrigger");
                _audioSource.PlayOneShot(_pressed);
                if (!_arm._isMoving)
                {
                    _arm._isMoving = true;
                }
                _takeTimeIndex += 1;
            }
        }
    }
}
