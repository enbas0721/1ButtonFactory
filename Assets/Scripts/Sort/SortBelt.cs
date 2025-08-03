using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SortBelt : MonoBehaviour
{
    private SortManager _manager;
    private float _moveSpeed;
    private RectTransform _rect;
    private float _widthOfBelt;
    private float _halfOfScreenX;
    private float _halfOfBeltX;

    public void Initialize(SortManager manager)
    {
        _manager = manager;
        _moveSpeed = _manager._moveSpeed;

        _rect = this.GetComponent<RectTransform>();
        _widthOfBelt = _rect.sizeDelta.x;
        _halfOfScreenX = 480f;
        _halfOfBeltX = _widthOfBelt / 2f;
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 beltPos = _rect.localPosition;
        _rect.localPosition = new Vector2(beltPos.x - (_moveSpeed * Time.deltaTime), beltPos.y);

        if (_rect.localPosition.x < (((-1) * _halfOfScreenX) - _halfOfBeltX))
        {
            _rect.localPosition = new Vector2(_halfOfScreenX + _halfOfBeltX, beltPos.y);
        }
    }
}
