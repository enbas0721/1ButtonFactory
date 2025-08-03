using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using unityroom.Api;

public class ShowScore : MonoBehaviour
{
    [SerializeField] private float showTime;
    [SerializeField] private GameObject _scoreObj;
    [SerializeField] private TMP_Text _scoreNTxt;
    [SerializeField] private GameObject _highScoreObj;
    [SerializeField] private TMP_Text _highScoreNTxt;

    private int _score;
    private int _highScore;

    void Start()
    {
        _score = GameManager.Instance.Score;
        _highScore = GameManager.Instance.HighScore;

        if (_highScore < _score)
        {
            GameManager.Instance.HighScore = _score;
            _highScore = _score;
        }
        UnityroomApiClient.Instance.SendScore(1, (float)_highScore, ScoreboardWriteMode.Always);
    }

    void Update()
    {
        if (Time.time > showTime)
        {
            _scoreObj.SetActive(true);
            _scoreNTxt.text = _score.ToString();
            _highScoreObj.SetActive(true);
            _highScoreNTxt.text = _highScore.ToString();
        }
    }
}
