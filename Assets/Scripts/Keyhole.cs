using UnityEngine;
using UnityEngine.Events;

public class Keyhole : MonoBehaviour
{
    [SerializeField] UnityEvent _OnKeyInsertedEvent;
    private void OnTriggerEnter(Collider other)
    {
        if(other.TryGetComponent<key>(out _))
        {
            _OnKeyInsertedEvent?.Invoke();
            Destroy(other.gameObject);
            Destroy(gameObject);
        }
    }
}
