using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class FlowManager : MonoBehaviour
{
    [SerializeField] private FlowBelt _belt;
    [SerializeField] private GameObject _parentObj;
    [SerializeField] private GameObject _canvas;
    [SerializeField] private GameObject _plus1Obj;
    [SerializeField] private GameObject _minus2Obj;
    [SerializeField] public float _moveSpeed;
    [SerializeField] public float _posY;
    [SerializeField] public float _startTime;
    [SerializeField] private TMP_Text _scoreTxt;
    [SerializeField] private TMP_Text _timeTxt;
    [SerializeField] private int _time;

    public static int _score;
    public List<Box> _buttonsList = new List<Box>();
    private float _spendTime;
    private int _oldTime;

    public static int GetScore()
    {
        return _score;
    }
    

    // Start is called before the first frame update
    void Start()
    {
        _score = 0;
        _oldTime = _time;
        _startTime = Time.time;

        float widthOfBelt = _belt.GetComponent<RectTransform>().sizeDelta.x;

        for (int i = 0; i < ((Screen.width + widthOfBelt)/widthOfBelt) + 4; i++)
        {
            FlowBelt beltObj = Instantiate(_belt, _parentObj.transform);
            beltObj.Initialize(this);

            beltObj.GetComponent<RectTransform>().localPosition = new Vector2((-480 + widthOfBelt/2) + (i*widthOfBelt), _posY);
        }
    }

    void Update() {
        CountDown();
    }

    public void ScoreUp()
    {   
        Instantiate(_plus1Obj, _canvas.transform);
        _score += 1;
        _scoreTxt.text = "Score :" + _score;
    }

    public void ScoreDown()
    {
        Instantiate(_minus2Obj, _canvas.transform);
        _score -= 2;
        _scoreTxt.text = "Score :" + _score;
    }

    private void CountDown()
    {
        _spendTime += Time.deltaTime;
        int remainTime = (int)(_time - _spendTime);
        if (_oldTime != remainTime)
        {
            _oldTime = remainTime;
            _timeTxt.text = "Time:" + remainTime;
        }
        if (remainTime <= 0)
        {
            GameEnd();
        }
    }

    private void GameEnd()
    {
        GameManager.Instance.Score = _score;
        GameManager.Instance.MoveSpeed = _moveSpeed;
        GameManager.Instance.CopyButtonList(_buttonsList);
        SceneManager.LoadScene("Sort");
    }
}
