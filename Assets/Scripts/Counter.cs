using System;
using System.Collections;
using UnityEngine;

public class Counter : MonoBehaviour
{
    [SerializeField] private float _delay = 0.5f;
    [SerializeField] private int _startCount = 0;

    public int StartCount => _startCount;
    public event Action<int> Changed;

    private int _currentCount;
    private bool _isRun = false;
    private Coroutine _coroutine;

    private void Start()
    {
        _currentCount = _startCount;
    }

    public void TurnOnCounter(int amount)
    {
        if (_isRun)
            StopCounter();
        else
            StartCounter(amount);
    }

    private void StartCounter(int amount)
    {
        _isRun = true;
        _coroutine = StartCoroutine(Count(amount));
    }

    private void StopCounter()
    {
        _isRun = false;

        if (_coroutine != null)
            StopCoroutine(_coroutine);
    }

    private IEnumerator Count(int amount)
    {
        WaitForSecondsRealtime wait = new WaitForSecondsRealtime(_delay);

        while (true)
        {
            _currentCount += amount;
            Changed?.Invoke(_currentCount);

            yield return wait;
        }

    }
}