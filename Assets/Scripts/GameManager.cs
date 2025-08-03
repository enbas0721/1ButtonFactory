using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    private int _score;
    private int _highScore;
    private float _moveSpeed;
    public List<Box> _buttonsListG;

    private AudioSource _audioSource;

    public int Score
    {
        get { return _score; }
        set { _score = value; }
    }

    public int HighScore
    {
        get { return _highScore; }
        set { _highScore = value; }
    }

    public float MoveSpeed
    {
        get { return _moveSpeed; }
        set { _moveSpeed = value; }
    }

    private void Awake()
    {
        _score = 0;
        _highScore = 0;
        _moveSpeed = 250f;
        _audioSource = GetComponent<AudioSource>();

        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void Init()
    {
        _score = 0;
        _moveSpeed = 250f;
        _buttonsListG.Clear();
        _audioSource.time = 0f;
        _audioSource.Play();
    }

    public void CopyButtonList(List<Box> buttonList)
    {
        _buttonsListG = new List<Box>(buttonList);
    }
}