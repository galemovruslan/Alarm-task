using UnityEngine;

public class Alarm : MonoBehaviour
{
    [SerializeField] private LightSignal _light;
    [SerializeField] private Siren _siren;

    private void Start()
    {
        SetOff(0f);
    }

    public void SetOn(float fadeOnSeconds)
    {
        _light.SetOn();
        _siren.SetOn(fadeOnSeconds);
    }

    public void SetOff(float fadeOffSeconds)
    {
        _light.SetOff();
        _siren.SetOff(fadeOffSeconds);
    }
}
