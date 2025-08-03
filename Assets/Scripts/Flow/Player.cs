using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField] private Box _buttonObj;
    [SerializeField] private GameObject _parentObj;
    [SerializeField] private GameObject _square;
    [SerializeField] private GameObject _canvas;
    [SerializeField] private FlowManager _manager;
    [SerializeField] private AudioClip _pressed;
    
    private float _posY;
    private Vector3 _initPos;
    private Animator _anim;

    private AudioSource _audioSource;

    void Start()
    {
        _posY = _manager._posY;
        _initPos = new Vector3(this.transform.position.x + 0.3f , _posY, 0);

        Vector3 squarePos = new Vector3(this.transform.localPosition.x , _posY, 0);
        GameObject square = Instantiate(_square, squarePos, Quaternion.identity, _canvas.transform);
        square.transform.localPosition = squarePos;

        _anim = GetComponent<Animator>();
        _audioSource = GetComponent<AudioSource>();
    }

    public void Put(InputAction.CallbackContext context)
    {
        if(!context.performed) return;

        _anim.SetTrigger("putTrigger");
        _audioSource.PlayOneShot(_pressed);
        Box button = Instantiate(_buttonObj, _initPos, Quaternion.identity, _parentObj.transform);
        button.Initialize(_manager, BoxType.Player, _initPos);
    }
}
