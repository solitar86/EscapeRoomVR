using UnityEngine;

public class PlayAudioOnTrigger : MonoBehaviour
{
    [SerializeField] AudioClip _splashClip;
    private void OnTriggerEnter(Collider other)
    {
        AudioSource.PlayClipAtPoint(_splashClip, transform.position, 0.3f);
    }

}
