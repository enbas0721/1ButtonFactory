using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class SortManager : MonoBehaviour
{
    [SerializeField] private SortBelt _belt;
    [SerializeField] private SortBox _buttonsPrefab;
    [SerializeField] private GameObject _parentObj;
    [SerializeField] public GameObject _canvas; 
    [SerializeField] public float _posY;
    [SerializeField] private TMP_Text _scoreTxt;

    public static int _score;
    public float _moveSpeed;
    private int _buttonIndex;
    public List<Box> _buttonsList = new List<Box>();
    private int _numOfButtons;
    private float _startTime;
    private float _latestGeneratedTime;
    

    // Start is called before the first frame update
    void Start()
    {
        _score = GameManager.Instance.Score;
        _moveSpeed = GameManager.Instance.MoveSpeed;
        _scoreTxt.text = "Score :" + _score;

        _buttonIndex = 0;
        _buttonsList = new List<Box>(GameManager.Instance._buttonsListG);
        _numOfButtons = _buttonsList.Count;

        _startTime = Time.time;

        float widthOfBelt = _belt.GetComponent<RectTransform>().sizeDelta.x;

        for (int i = 0; i < ((Screen.width + widthOfBelt)/widthOfBelt) + 4; i++)
        {
            SortBelt beltObj = Instantiate(_belt, _parentObj.transform);
            beltObj.Initialize(this);

            beltObj.GetComponent<RectTransform>().localPosition = new Vector2((-480 + widthOfBelt/2) + (i*widthOfBelt), _posY);
        }
    }

    void Update() {
        if (_buttonIndex < _numOfButtons)
        {
            _latestGeneratedTime = _buttonsList[_buttonIndex]._generatedTime + _startTime;
            if(Time.time >= _latestGeneratedTime)
            {
                FlowButton(_buttonsList[_buttonIndex]);
                _buttonIndex += 1;
            }
        }
        else
        {
            if ((Time.time - _latestGeneratedTime) > 6)
            {
                GameEnd();
            }
        }
    }

    private void FlowButton(Box b)
    {
        Vector3 initPos = b._generatedPos + new Vector3 (17,0,0);
        SortBox button = Instantiate(_buttonsPrefab, initPos, Quaternion.identity, _parentObj.transform);
        button.Initialize(this, (int)b._boxColor);
    }

    public void ScoreUp()
    {   
        _score += 1;
        _scoreTxt.text = "Score :" + _score;
    }

    private void GameEnd()
    {
        GameManager.Instance.Score = _score;
        SceneManager.LoadScene("Result");
    }
}
