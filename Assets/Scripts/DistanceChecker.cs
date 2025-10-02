using UnityEngine;
using UnityEngine.Events;

public class DistanceChecker : MonoBehaviour
{
    [SerializeField] Transform _objectToCheck;
    [SerializeField] float _distanceToTrigger = 1f;
    private bool _isActive = false;

    [SerializeField] UnityEvent _onTriggerEvent;

    public void Init(Transform objectToCheck)
    {
        _objectToCheck = objectToCheck;
        _isActive = true;
    }

    private void Update()
    {
        if (!_isActive) return;
        if(_objectToCheck == null) return;
        float distance = Vector3.Distance(transform.position, _objectToCheck.position);
        if ((distance < _distanceToTrigger))
        {
            TriggerDistanceChecker();
        }
    }

    public void TriggerDistanceChecker()
    {
        _isActive = false;
        _onTriggerEvent?.Invoke();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(transform.position, _distanceToTrigger);
    }
}
