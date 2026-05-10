using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CounterView : MonoBehaviour
{
    [SerializeField] private Counter _counter;
    [SerializeField] private TextMeshProUGUI _countText;


    private void Start()
    {
        _countText.text = _counter.StartCount.ToString();
    }

    private void OnEnable()
    {
        _counter.Changed += UpdateViewCount;
    }

    private void OnDisable()
    {
        _counter.Changed -= UpdateViewCount;
    }

    private void UpdateViewCount(int currentCount)
    {
        _countText.text = currentCount.ToString();
    }
}