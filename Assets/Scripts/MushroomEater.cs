using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class MushroomEater : MonoBehaviour
{
    [SerializeField] AudioClip biteSound;
    private void OnTriggerEnter(Collider other)
    {
        if(other.TryGetComponent<Mushroom>(out _))
        {
            AudioSource.PlayClipAtPoint(biteSound, transform.position, 0.3f);
            SetPostProcessing();
            Destroy(other.gameObject);
        }
    }

    private void SetPostProcessing()
    {
        var volume = FindFirstObjectByType<Volume>();
        //ColorAdjustments coloradjustement;
        //volume.profile.TryGet<ColorAdjustments>(out coloradjustement);
        //coloradjustement.active = true;
        StartCoroutine(FadeInVolume(volume));

    }

    private IEnumerator FadeInVolume(Volume volume)
    {
        float elapsed = 0f;
        float duration = 2f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            volume.weight = t;

            yield return null;
        }
        Destroy(gameObject);
    }
}
