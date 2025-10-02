using UnityEngine;
using System.Collections;

public class ChestLidController : MonoBehaviour
{

    public Transform chestLidTransform;
    public Vector3 targetEulerRotation = new Vector3(0, 90, 0);
    public float duration = 2f;
    public AnimationCurve animationCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    private Coroutine rotateCoroutine;

    public void OpenChestLid()
    {
        if (rotateCoroutine != null)
            StopCoroutine(rotateCoroutine);
        rotateCoroutine = StartCoroutine(RotateChestLid());
    }

    private IEnumerator RotateChestLid()
    {
        Quaternion startRotation = chestLidTransform.rotation;
        Quaternion endRotation = Quaternion.Euler(targetEulerRotation);

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float curveT = animationCurve.Evaluate(t);

            chestLidTransform.rotation = Quaternion.Slerp(startRotation, endRotation, curveT);
            yield return null;
        }

        chestLidTransform.rotation = endRotation;
        rotateCoroutine = null;
    }
}
