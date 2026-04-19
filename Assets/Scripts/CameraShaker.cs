using UnityEngine;
using Unity.Cinemachine;

public class CameraShaker : MonoBehaviour
{
    private CinemachineImpulseSource _impulseSource;

    void Awake()
    {
        _impulseSource = GetComponent<CinemachineImpulseSource>();

        if (_impulseSource == null)
            Debug.LogError("CinemachineCamera objesine CinemachineImpulseSource ekle!");
    }

    public void Shake(float duration, float magnitude)
    {
        if (_impulseSource != null)
            _impulseSource.GenerateImpulse(magnitude);
    }
}