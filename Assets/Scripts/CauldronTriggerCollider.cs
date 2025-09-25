using UnityEngine;

public class CauldronTriggerCollider : MonoBehaviour
{
    [SerializeField] Transform _itemToSpawn;
    [SerializeField] Transform _spawnPoint;

    private bool _hasBeenUsed;
    private void OnCollisionEnter(Collision collision)
    {
        if(collision.transform.TryGetComponent<Potion>(out _) && _hasBeenUsed == false)
        {
            Instantiate(_itemToSpawn, _spawnPoint.position, Quaternion.identity);
            _hasBeenUsed = true;
            Destroy(collision.gameObject);
        }

    }
}
