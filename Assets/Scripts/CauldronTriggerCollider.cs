using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class CauldronTriggerCollider : MonoBehaviour
{
    [SerializeField] Transform _itemToSpawn;
    [SerializeField] Transform _mushroom;
    [SerializeField] Transform _spawnPoint;
    [SerializeField] UnityEvent _onTriggerEvent;
    private AnimationCurve animationCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    private bool _hasBeenUsed;
    private void OnCollisionEnter(Collision collision)
    {
        if(collision.transform.TryGetComponent<Potion>(out _) && _hasBeenUsed == false)
        {
            var jewel = Instantiate(_itemToSpawn, _spawnPoint.position, Quaternion.identity);
            StartCoroutine(AnimatoToSpawnPositionFromBelow(jewel));
            _hasBeenUsed = true;
            _onTriggerEvent?.Invoke();  
            Destroy(collision.gameObject);
        }
        else
        {
            var wrongObject = Instantiate(_mushroom, _spawnPoint.position, Quaternion.identity);
            StartCoroutine(AnimatoToSpawnPositionFromBelow(wrongObject));
        }

    }

    private IEnumerator AnimatoToSpawnPositionFromBelow(Transform jewel)
    {
        var endPos = jewel.position;
        var startPos = endPos + Vector3.down * 0.5f;

        float elapsed = 0f;
        float duration = 2f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float curveT = animationCurve.Evaluate(t);

            jewel.position = Vector3.Lerp(startPos, endPos, curveT);
            yield return null;
        }
    }
}
