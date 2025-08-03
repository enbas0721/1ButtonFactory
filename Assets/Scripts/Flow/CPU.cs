using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CPU : MonoBehaviour
{
    [SerializeField] private FlowManager _manager;
    [SerializeField] private Box _buttonObj;
    [SerializeField] private GameObject _parentObj;
    [SerializeField] private float _putIntervalS;
    [SerializeField] private float _putIntervalE;
    [SerializeField] private AudioClip _pressed;
    
    
    private float _posY;
    private Vector3 _initPos;
    private float _nextPutTime;
    private Animator _anim;
    private AudioSource _audioSource;

    void Start()
    {
        _anim = GetComponent<Animator>();
        _audioSource = GetComponent<AudioSource>();
        _posY = _manager._posY;
        _initPos = new Vector3(this.transform.position.x + 0.3f, _posY, 0);
        _nextPutTime = _manager._startTime;
    }

    void Update() {
        if(Time.time > _nextPutTime)
        {
            Put();
            float putInterval = Random.Range(_putIntervalS*10,_putIntervalE*10)/10;
            _nextPutTime = Time.time + putInterval;
        }
    }

    void Put()
    {   
        _anim.SetTrigger("putTrigger");
        _audioSource.PlayOneShot(_pressed);
        Box button = Instantiate(_buttonObj, _initPos, Quaternion.identity, _parentObj.transform);
        button.Initialize(_manager, BoxType.CPU, _initPos);
    }
}
