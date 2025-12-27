using System.Collections.Generic;
using UnityEngine;

public class AlarmSystem : MonoBehaviour
{
    [SerializeField] private List<SensorVolume> _sensors;
    [SerializeField] private List<Alarm> _alarms;
    [SerializeField] private float _fadeOffSeconds = 3f;
    [SerializeField] private float _fadeOnSeconds = 2f;

    private int _intrudersCount = 0;

    private void OnEnable()
    {
        foreach (SensorVolume sensor in _sensors)
        {
            sensor.Triggered += TriggerAlarm;
        }
    }

    private void OnDisable()
    {
        foreach(SensorVolume sensor in _sensors)
        {
            sensor.Triggered -= TriggerAlarm;
        }
    }

    private void TriggerAlarm(bool isEnabled)
    {
        if (isEnabled)
        {
            if (_intrudersCount == 0)
            {
                SetOn();
            }

            _intrudersCount++;
        }
        else
        {
            _intrudersCount--;

            if (_intrudersCount == 0)
            {
                SetOff();
            }
        }
    }

    private void SetOn()
    {
        _alarms.ForEach(alarm => alarm.SetOn(_fadeOnSeconds));
    }

    private void SetOff()
    {
        _alarms.ForEach(alarm => alarm.SetOff(_fadeOffSeconds));
    }
}
