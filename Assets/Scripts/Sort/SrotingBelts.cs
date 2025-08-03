using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SrotingBelts : MonoBehaviour
{
    [SerializeField] private SortManager _manager;
    [SerializeField] private Vector3 _startPos;
    [SerializeField] private Vector3 _goalPos;

    private Transform[] _childTransforms;
    private float _moveSpeed;
    private int _currentIndex;

    // Start is called before the first frame update
    void Start()
    {
        _moveSpeed = 50;
        _childTransforms = new Transform[transform.childCount];

        for (int i = 0; i < _childTransforms.Length; i++)
        {
            _childTransforms[i] = transform.GetChild(i);
        }
    }

    // Update is called once per frame
    void Update()
    {
        for (int _currentIndex = 0; _currentIndex < _childTransforms.Length; _currentIndex++)
        {
            Vector3 direction = (_goalPos - _childTransforms[_currentIndex].localPosition).normalized;
            float step = _moveSpeed * Time.deltaTime;

            if (Vector3.Distance(_childTransforms[_currentIndex].localPosition, _goalPos) < 0.01f)
            {
                _childTransforms[_currentIndex].localPosition = _startPos;
            }

            _childTransforms[_currentIndex].localPosition = Vector3.MoveTowards(_childTransforms[_currentIndex].localPosition, _goalPos, step);
        }
    }
}
