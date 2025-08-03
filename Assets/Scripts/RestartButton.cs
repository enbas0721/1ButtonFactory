using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class RestartButton : MonoBehaviour
{
    [SerializeField] private GameObject _default;
    [SerializeField] private GameObject _pressed;
    [SerializeField] private AudioClip _pressedSE;

    private AudioSource _audioSource;

    private void Start() {
        _default.SetActive(true);
        _pressed.SetActive(false);

        _audioSource = GetComponent<AudioSource>();
    }

    public void OnPressed(InputAction.CallbackContext context)
    {
        if(!context.performed) return;

        _audioSource.PlayOneShot(_pressedSE);
        _default.SetActive(false);
        _pressed.SetActive(true);
    }

    public void OnReleased(InputAction.CallbackContext context)
    {
        if(!context.performed) return;
        
        _default.SetActive(true);
        _pressed.SetActive(false);

        GameManager.Instance.Init();

        SceneManager.LoadScene("Start");
    }
}
