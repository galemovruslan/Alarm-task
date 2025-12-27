using UnityEngine;

public class LightSignal : MonoBehaviour
{
    [SerializeField] private Light _light;
    [SerializeField] private float _maxIntensity = 1;
    [SerializeField] private float _flashSpeed = 1;

    private void Update()
    {
        _light.intensity = _maxIntensity / 2 * Mathf.Sin(Time.time * _flashSpeed) + _maxIntensity / 2;
    }

    public void SetOn()
    {
        _light.enabled = true;
    }

    public void SetOff()
    {
        _light.enabled = false;
    }
}
