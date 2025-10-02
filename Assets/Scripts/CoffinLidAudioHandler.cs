using UnityEngine;

public class CoffinLidAudioHandler : MonoBehaviour
{
    [SerializeField] float _minVelocity = 0f, _maxVelocity = 1.5f;
    [SerializeField] float _minVolume = 0f, _maxVolume = 0.3f;
    [SerializeField] AudioSource _source;
    Rigidbody _rigidbody;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }
    void Update()
    {
        float currentVelocity = _rigidbody.linearVelocity.magnitude;
        float lerpValue = Mathf.InverseLerp(_minVelocity, _maxVelocity, currentVelocity);
        _source.volume = Mathf.Lerp(_minVolume, _maxVolume, lerpValue);


        if (currentVelocity > _minVelocity)
        {
            if (_source.isPlaying == false)
            {
                _source.Play();
            }

        }
        else
        {
            _source.Pause();
        }

    }
}
