using UnityEngine;
using UnityEngine.UI;

public class HitMeter : MonoBehaviour
{
    [SerializeField] private Image fill;
    [SerializeField] private float decaySpeed = 2f;
    
    private const float MaxMidiVelocity = 127f;

    float _value;

    public void RegisterHit(int velocity)
    {
        _value = Mathf.Clamp01(_value + velocity / MaxMidiVelocity);
        UpdateUI();
    }

    void Update()
    {
        _value = Mathf.MoveTowards(_value, 0, decaySpeed * Time.deltaTime);
        UpdateUI();
    }

    void UpdateUI()
    {
        fill.fillAmount = _value;
    }
}