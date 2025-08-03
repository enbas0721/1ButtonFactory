using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class SortPlayer : MonoBehaviour
{
    [SerializeField] private SortManager _manager;
    [SerializeField] private Arm _arm;
    [SerializeField] private Animator _animPlayer;
    [SerializeField] private Animator _animButton;
    [SerializeField] private AudioClip _pressed;

    private AudioSource _audioSource;
    
    void Start()
    {
        _audioSource = GetComponent<AudioSource>();
    }

    public void Take(InputAction.CallbackContext context)
    {
        if(!context.performed) return;

        _animPlayer.SetTrigger("putTrigger");
        _animButton.SetTrigger("pressTrigger");
        _audioSource.PlayOneShot(_pressed);
        if (!_arm._isMoving)
        {
            _arm._isMoving = true;
        }
    }
}
